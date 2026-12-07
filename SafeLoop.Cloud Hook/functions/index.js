const functions = require('firebase-functions/v1');
const admin = require('firebase-admin');
const https = require('https')
const crypto = require('crypto')

const log = functions.logger.log;
const IS_ACTUAL_PERIOD = 400;
const EVENT_FAIL_TIMEOUT = 60;

const NS_SERVER = process.env.NS_SERVER || "your-nightscout.example.com";
const NS_SECRET = process.env.NS_SECRET || "YOUR_NIGHTSCOUT_API_SECRET";

const MODE = {
    MASTER: 1,
    SLAVE: 2,
    CLOUD: 3
}

const DELIVERY = {
    MASTER: 1,
    LOCAL: 2
}

const STATE = {
    UNDEFINED: 0,
    SAVED: 1,
    PENDING: 2,
    EXECUTING: 3,
    SUCCESS: 4,
    FAILED: 5
}


function toDateTime(secs) {
    //log("Should make date with ", secs);
    var t = new Date(1970, 0, 1); // Epoch
    t.setSeconds(secs);
    return t;
}

admin.initializeApp();
admin.firestore.Timestamp.prototype.toJSON = function () {

    if (typeof this.seconds != 'undefined')
        return toDateTime(this.seconds).toJSON();

    return null;
};

exports.syncStatusWith = functions
    .region('europe-west1')
    .firestore
    .document('Status/{userid}/history/{statusid}')
    .onWrite(async (change, context) => {

        log("Received status for", context.params.userid, "with document", context.params.statusid);

        const message = change.after.data();

        if (typeof message.serverts == 'undefined') {
            log("Received error message, no serverts ", message);
            return false;
        }

        log("Received server ts with status ", message.serverts);

        saveStatusAsSGV(message, context.params.statusid, context.params.userid);

        const now = admin.firestore.Timestamp.now();
        if ((message.serverts.seconds + IS_ACTUAL_PERIOD) < now.seconds) {
            log("Received an non-actual status update, ignoring");
            return true;
        }

        var tokens = await getTokensForReceivers(MODE.SLAVE, null, context.params.userid);
        var priority = getStatusPriority(message);

        if (len(tokens) > 0) {

            log("Sending Status update to slave", len(tokens));

            var options = {
                priority: priority,
                timeToLive: 280,
                collapseKey: "Status",
//                fcmOptions: { "analyticsLabel": "Status" }
            };

            const payload = preparePayload(change.after.id, message, "Status");

            log("Sending status with content to slave", payload);

            sendPayload(tokens, payload, options, context.params.userid)
        }
        else
            log("No receivers found for status");

        admin.firestore().collection('Status').doc(context.params.userid).update({ current: message });

        return true;
    });

function saveStatusAsSGV(status, statusid, userid) {

    var docName = 'Metrics/' + userid + '/history/' + status.index;

    try {

        log("Saving metrics in history", docName, status);

        admin.firestore().doc(docName).set(status.metrics);

    } catch (e) {
        console.error("Had exception during saveStatusAsSGV", docName, e.message);
    }

}
function getNested(obj, ...args) {
    return args.reduce((obj, level) => obj && obj[level], obj)
}

function getStatusPriority(message) {

    if (("bg" in message) == false || ("delta" in message) == false)
        return "normal";

    var bg = message["bg"];
    var delta = message["delta"];
    var priority = "normal";

    var isUrgent = bg < 90;
    isUrgent = isUrgent || (bg < 110 && delta < -0);
    isUrgent = isUrgent || (bg < 130 && delta < -8);
    isUrgent = isUrgent || (("eventualBG" in message) && message["eventualBG"] < 50 && bg < 140 && delta < 0);

    if (isUrgent)
        priority = "high";

    log("Status priority set to", bg, delta, priority);

    return priority;
}
/*
exports.syncFoodsWithSlave = functions.firestore
    .document('Foods/current')
    .onWrite(async (change, context) => {

        const message = change.after.data();

        var tokens = await getTokensForReceivers(2);

        if (len(tokens) == 0) {
            console.log("No receivers found for group", "Xavier");
            return true;
        }

        console.log("Sending foods update to slave", len(tokens));

        var options = {
            priority: "high",
            timeToLive: 120 // 0
        };

        const payload = preparePayload(change.after.id, message, "Foods");

        return sendPayload(tokens, payload, options);
    });
*/
exports.syncSettings = functions
    .region('europe-west1')
    .firestore
    .document('CloudSettings/{userid}')
    .onWrite(async (change, context) => {

        const message = change.after.data();

        log("Received cloudsettings for", context.params.userid);

        var tokens = await getTokensForReceivers(null, message.device, context.params.userid);

        if (len(tokens) == 0) {
            log("No receivers found for group", "Xavier");
            return true;
        }

        log("Sending cloudsettings to receivers", len(tokens));

        var options = {
            priority: "high",
            timeToLive: 300 // 0
        };

        const payload = preparePayload(change.after.id, message, "CloudSettings");

        return sendPayload(tokens, payload, options, context.params.userid);
    });

/*
exports.syncProfilesWithSlave = functions.firestore
    .document('Profiles/current')
    .onWrite(async (change, context) => {

        const message = change.after.data();

        var tokens = await getTokensForReceivers("slave");

        if (tokens.length == 0) {
            console.log("No receivers found for group", "Xavier");
            return true;
        }

        console.log("Sending Profiles update to slave", tokens.length);

        var options = {
            priority: "high",
            timeToLive: 0
        };

        const payload = preparePayload(change.after.id, message, "Profiles");

        return sendPayload(tokens, payload, options);
    });

*/
function toDate(value) {
    if (!value) return null;

    // Firestore Timestamp object (old SDK)
    if (value.toDate && typeof value.toDate === 'function') {
        return value.toDate();
    }

    // ISO string (HTTP adapter)
    if (typeof value === 'string') {
        return new Date(value);
    }

    // Already a Date
    if (value instanceof Date) {
        return value;
    }

    log("Unknown timestamp format", value);
    return null;
}


exports.syncEvent = functions
    .region('europe-west1')
    .firestore
    .document('Events/{userid}/history/{eventid}')
    .onWrite(async (change, context) => {

        const message = change.after.data();

        var hasTransaction = "transaction" in message && message["transaction"] != null;

        // maybe just propagate state changed, before after..

        log("Received event for", context.params.userid, "with document", context.params.eventid);


        // Check structure

        log("Message dump", message);

        if (message == null || ("state" in message) == false || ("updater" in message) == false || ("deliveryMethod" in message) == false || (hasTransaction && ("executionTimeout" in message) == false) || ("serverts" in message) == false) {
            eventFailed(change.after.id, message, "Incompatible command", context.params.userid);
            return;
        }

        var state = message.state;
        var creator = message.creator;
        var updater = message.updater;
        var deliveryMethod = message.deliveryMethod;

        // Deliver everything which has been created locally to master, for status recalc
        if (/*deliveryMethod == DELIVERY.LOCAL && */updater.mode == MODE.SLAVE && state == STATE.SUCCESS) {
            log("Delivering local success from slave to master for status update, with payload state", state);
            sendEvent(change.after.id, message, await getTokensForReceivers(MODE.MASTER, message.updater.id, context.params.userid), "high", context.params.userid);
            return;
        }

        // Deliver slave job to master
        if (deliveryMethod == DELIVERY.MASTER && updater.mode == MODE.SLAVE && state == STATE.PENDING) {

            // Checking for late delivery
            if (hasTransaction && toDate(message.serverts) > toDate(message.executionTimeout)) {
                eventFailed(change.after.id, message, "Timeout", context.params.userid);
                return;
            }

            log("Delivering slave job to master for execution, with payload state", state);
            sendEvent(change.after.id, message, await getTokensForReceivers(MODE.MASTER, message.updater.id, context.params.userid), "high", context.params.userid);
            //setTimeout(verifyEventTimeout, EVENT_FAIL_TIMEOUT * 1000, change.after.id, context.params.userid);

            return;
        }


        // Deliver master result to slaves
        if (hasTransaction && deliveryMethod == DELIVERY.MASTER && (updater.mode == MODE.MASTER || updater.mode == MODE.CLOUD) && (state == STATE.SUCCESS || state == STATE.FAILED || state == STATE.EXECUTING)) {
            log("Delivering finished job by master to slaves with payload state", state);

            var tokens = {};
            var users = (await getTokensForReceivers(MODE.SLAVE, message.updater.id, context.params.userid));

            log("Debug", users);

            Object.keys(users).forEach(e => {

                var user = users[e];

                if ((state != STATE.EXECUTING && user.receiveAllEvents) || e == creator.id)
                    tokens[e] = user;
            });


            sendEvent(change.after.id, message, tokens, "high", context.params.userid);

            return;
        }

        log("No delivery method found", state);
    });


async function verifyEventTimeout(id, sessionid) {

    var path = "Events/" + sessionid + "/history/" + id;
    log("Checking for event timeout on", path);

    var doc = await admin.firestore().doc(path).get();

    if (doc != null && doc.data != null) {

        var message = doc.data();

        if (message.state == STATE.PENDING) {
            eventFailed(id, message, "No response from AAPS", sessionid);
            log("Event had no response from master, flagging as failed", id)
        }
    }

}

async function eventFailed(id, message, errorMsg, sessionid) {

    log("Event failed due to ", errorMsg, message);

    if (('transaction' in message) == false || message['transaction'] == null) {
        log("Can't fail event, invalid structure");
        return;
    }

    message.state = STATE.FAILED;
    message.transaction.errorMessage = errorMsg;

    var path = "Events/" + sessionid + "/history/" + id;

    log("Marking event failed", path);

    admin.firestore().doc(path).update({ state: STATE.FAILED, 'transaction.errorMessage': errorMsg, 'updater.author': "CLOUD", 'updater.mode': MODE.CLOUD, 'updater.id': null });
    /*
    var tokens = {}

    var user = await admin.firestore().doc("Users/" + sessionid + "/list/" + message.creator.id).get();

    if (user != null && user.exists) {

        tokens[user.id] = user.data();

        sendEvent(id, message, tokens, "high", sessionid);

    } else
        console.log("Couldn't find user for token on eventFailed", message.creator);*/
}

function sendEvent(id, message, tokens, pPriority, sessionid) {

    if (len(tokens) == 0) {
        log("No receivers found for group", sessionid);
        return true;
    }

    log("V2024: Sending Event to receivers in session", sessionid);

    var options = {
        priority: pPriority,
        timeToLive: 0 //Math.floor(EVENT_FAIL_TIMEOUT * 0.8)
    };

    const payload = preparePayload(id, message, "Event");

    return sendPayload(tokens, payload, options, sessionid);
}

/*
exports.syncEventResultWithSlave = functions.firestore
    .document('Event/{event}')
    .onUpdate(async (change, context) => {

        const after = change.after.data();
        const before = change.before.data();


        if (("state" in before) == false || ("state" in after) == false || before.state == after.state || ("authorMode" in after)==false || after.authorMode == 2) {
            console.log("Had event which doesn't need to be distributed");
            return;
        }


        // distribute 
        var tokens = await getTokenForSlave(before.device);

        if (len(tokens) == 0) {
            console.log("No owner found for group", "Xavier");
            return true;
        }

        console.log("Sending event result to owner", tokens[0]);

        var options = {
            priority: "high",
            timeToLive: 0
        };
        /*
        var title = "TEST TITLE";
        var body = "TEST BODY";

        const payload = prepareNotification(change.after.id, title, body);*/
/*
        const payload = preparePayload(change.after.id, after, "Event");

        return sendPayload(tokens, payload, options);
    });
*/
/*
exports.updateSGVCount = functions.firestore
    .document('SGVS/{userid}')
    .onUpdate(async (change, context) => {

        console.log("Received sgv update for", context.params.userid);

        const after = change.after.data();
        const limit = (24 + 12);
        const gracesize = 12;
        var keys = Object.keys(after.items);

        console.log("Checking length", keys.length);

        if (keys.length < limit + gracesize)
            return;

        console.log("Exceeded sgv length, stripping", keys.length);

        keys.sort((a, b) => parseInt(b) - parseInt(a));

        //console.log("Structure", keys)

        for (var i = limit; i < keys.length; i++)
            delete after.items[keys[i]];

        console.log("Updading SGVs with count now", len(after.items));

        admin.firestore().collection('SGVS').doc(context.params.userid).set(after);
    });

*/
// /api/v1/entries
/*
function postPayloadToNightscout(url, payload) {

    const data = JSON.stringify(payload);
    const shasum = crypto.createHash('sha1');

    shasum.update(NS_SECRET);

    const options = {
        hostname: NS_SERVER,
        port: 443,
        path: url,
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Content-Length': data.length,
            'api-secret': shasum.digest('hex')
        }
    };

    const req = https.request(options, (res) => {

        console.log(`statusCode: ${res.statusCode}`)

        res.on('data', (d) => {
            process.stdout.write(d)
        })
    });

    req.on('error', (error) => {
        console.error(error)
    });

    console.log("Sending BG to nightscout", NS_SERVER, data)
    req.write(data);
    req.end();
}

function prepareNotification(pID, title, body) {

    const payload = {
        notification: {
            id: pID,
            title: title,
            body: body,
            sound: "default",
            android_channel_id: "successChannel"
        },
    };

    return payload;
}
*/
function preparePayload(id, message, type) {

    var payload = {

        data: {
            id: id,
            type: type
        },
    }
    var content = JSON.stringify(message);

    if (content.length < 3400)
        payload.data["data"] = content;

    return payload;
}


async function getTokensForReceivers(mode, exclusion, sessionid) {

    var tokens = {};

    try {

        var users = await admin.firestore().collection('Users/' + sessionid + "/list").get();

        if (users == null) {
            log("Error during receiving of users for tokens");
            return tokens;
        }

        users.forEach(doc => {

            var user = doc.data();

            //log("Checking on user for tokens", user);

            if (exclusion == null || doc.id != exclusion)
                if ((mode == null || "mode" in user && user['mode'] == mode) && "token" in user && user['token'] != null)
                    tokens[doc.id] = user
        });

        log("Found receivers with tokens", tokens)

        return tokens;

    } catch (e) {
        console.error("Had exception during getTokensForReceivers", e.message);
    }

    /*
    try {

        var doc = await admin.firestore().doc('Users/'+sessionid).get();

        var users = doc.data();
        var tokens = {};

        if (users == false) {
            console.log("Error during receiving of users for tokens");
            return tokens;
        }

        //console.log("Checkig user", users);



        Object.keys(users).forEach(e => {

            if (typeof users[e] === 'object') {

                const user = users[e];

                if (exclusion == null || e != exclusion)
                    if ("mode" in user && "token" in user && user['token'] != null && user['mode'] == mode)
                        tokens[e] = user
            }
            //return tokens;
        });

        console.log("Found receivers", tokens)

        return tokens;

    } catch (e) {
        console.error("Had exception during getTokensForReceivers", e.message);
    }
    */
    return [];
}
/*
async function getTokenForSlave(owner, sessionid) {

    try {

        var doc = await admin.firestore().doc('Users/'+sessionid).get();

        var users = doc.data();

        var tokens = {};

        for (var e in users) {

            const user = users[e];

            if ("mode" in user == false || user["mode"] == 1)
                continue;

            if ("device" in user && "token" in user && user['token'] != null && user['device'] == owner) {
                tokens[e] = user
                continue;
            }

            if ("receiveAllEvents" in user && "token" in user && user['token'] != null && user['receiveAllEvents'] == true) {
                tokens[e] = user
                continue;
            }
        };

        return tokens;

    } catch (e) {
        console.error("Had exception during getTokens", e.message);
    }

    return [];
}
*/


/*

async function sendPayload(users, payload, options, sessionid) {

    try {

        var tokens = select(users, "token")
        var messager = admin.messaging();
        // var response = await messager.sendToDevice(tokens, payload, options);


        //--- 
        for (let i = 0; i < tokens.length; i++) {


            payload.token = tokens[i];

            console.log("Sending new payload v2 ", payload);

            var response = await messager.send(payload);

            console.log("Result from send ", response);
        }
        /*
        
                //---
                response.results.forEach((result, index) => {
        
                    const error = result.error
        
                    if (error) {
        
                        const failedRegistrationToken = tokens[index]
        
                        console.error('Error during send', failedRegistrationToken, error)
        
                        if (error.code === 'messaging/invalid-registration-token' || error.code === 'messaging/registration-token-not-registered') {
        
                            for (let [key, value] of Object.entries(users))
                                if (value.token == failedRegistrationToken) {
                                    log("Canceling token which is not active anymore", key);
                                    admin.firestore().doc("Users/" + sessionid + "/list/" + key).update({token:null});
                                }
        
                        }
                    }
        
                });*/
/*



    } catch (e) {

        console.error("Had exception during sendPayload", e.message);
        return false;
    }
}
*/

async function sendPayload(users, payload, options, sessionid) {
    const tokens = select(users, "token");
    const messager = admin.messaging();

    for (const token of tokens) {
        // CLONE payload to avoid mutation
        const msg = {
            token,
            data: { ...payload.data },  // shallow clone
            android: {
                priority: options.priority || 'normal',
                ttl: options.timeToLive || 0,
                collapseKey: options.collapseKey,
            },
        };

        console.log("Sending payload to", token, msg);

        try {
            const res = await messager.send(msg);
            console.log("FCM result", res);
        } catch (e) {
            
            console.error("FCM error for token", token, e.code, e.message);

            if (e.code === 'messaging/invalid-registration-token' || e.code === 'messaging/registration-token-not-registered') {
                for (let [key, value] of Object.entries(users)) {
                    if (value.token === token) {
                        log("Canceling invalid token for user", key);
                        admin.firestore().doc(`Users/${sessionid}/list/${key}`).update({ token: null });
                        break;  // Stop after finding the match
                    }
                }
            }
        }
    }
}
/*

function update(userid, data, sessionid) {
    return admin.firestore().doc("Users/"+sessionid).update({ userid: data })
}*/



function select(x, p) {

    var r = []

    for (let [key, value] of Object.entries(x)) {
        r.push(value[p])
    }

    return r;
}

function len(o) {
    return Object.keys(o).length;
}