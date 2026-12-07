using Android.App;
using Android.Content;
using Android.OS;
using Android.Provider;
using Android.Runtime;
using Android.Telephony;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.Common;
using SafeLoop.Droid.Messages;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Result = SafeLoop.Common.Result;

namespace SafeLoop.Droid.Background
{
    class SMSHost : BackgroundHandler
    {
        public const string TAG = "SMSHost";

        string confirmationCode;
        Action job;
        public const int CHALLENGE_LENGTH = 3;

        public enum COMMANDS
        {
            STATUS,
            MODE,
            PING,
            DEBUG,
            MEAL,
            HELP
        };

        public SMSHost(BackgroundService pService) : base(pService)
        {
            confirmationCode = null;
            job = null;
        }


        public async override Task<bool> start()
        {
            if (await base.start()==false)
                return false;
  

            return true;
        }

        async public Task<bool> stop()
        {
            return true;
        }

        public override void receiveUpdate(Update pUpdate)
        {
            if (pUpdate is ComMessage == false)
                return;

            var update = pUpdate as ComMessage;

            if (this.service.inMasterMode() && update.getType() == ComMessage.TYPE.RECEIVED_SMS && update.getMessage()!=null && update.getMessage().Length>0)
            {
                runHost(pUpdate as ComMessage);
            }                
        }

        public void runHost(ComMessage pMessage)
        {
            Log.i(TAG, "Received sms ("+pMessage.getMessage()+") by (" + pMessage.getPhonenumber() + ")");

            var tokens = pMessage.getMessage().ToUpper().Trim().Split(' ');
            if (tokens.Length == 0)
                return;

            var key = tokens[0].StartsWith("SL:") ? tokens[0].Substring(3) : tokens[0];
            var parameters = tokens.Skip(1).ToArray();

            if (executeConfirmation(key, pMessage))
                return;

            if (this.getCommands().Contains(key) == false)
                return;
                        
            try
            {
                switch (Enum.Parse(typeof(COMMANDS), key))
                {
                    case COMMANDS.STATUS:
                        evalStatus(pMessage, parameters);
                        break;

                    case COMMANDS.PING:
                        evalPing(pMessage, parameters);
                        break;

                    case COMMANDS.MODE:
                        evalMode(pMessage, parameters);
                        break;

                    case COMMANDS.HELP:
                        evalHelp(pMessage, parameters);
                        break;

                    case COMMANDS.DEBUG:
                        evalDebug(pMessage, parameters);
                        break;

                    case COMMANDS.MEAL:
                        evalMeal(pMessage, parameters);
                        break;
                }
            } catch (Exception e)
            {
                Log.e(TAG, "Error during evaluating sms inquiry (" + key + ")");
            }
        }

        private bool executeConfirmation(string pKey, ComMessage pMessage)
        {
            if (pKey == null || confirmationCode==null || job==null || pKey.Length != CHALLENGE_LENGTH)
                return false;

            if (confirmationCode.ToUpper()==pKey.ToUpper())
            {
                try
                {
                    Log.i(TAG, "Valid confirmation received, executing job");
                    job();

                    return true;

                } catch (Exception e)
                {
                    Log.e(TAG, "Couldn't execute confirmation job (" + e.Message + ")", e);
                    pMessage.reply("Couldn't execute request");
                }
            }

            job = null;
            confirmationCode = null;

            this.send(pMessage.reply("Invalid, canceled request"));

            return true;
        }

        private bool evalMode(ComMessage pMessage, string[] pParameters)
        {

            Log.i(TAG, "Received sms mode inquiry");

            if (pParameters.Count() != 1)
                return send(pMessage.reply("Wrong Format"));

            var availableModes = Enum.GetValues(typeof(LoopStatus.STATUS));
            var parameter = pParameters[0].ToUpper();

            if (parameter == "HELP")
            {
                var result = "Available options:\n";

                foreach (var item in availableModes)
                    result += item.ToString() + "\n";

                return this.send(pMessage.reply(result));
            }

            foreach (var item in availableModes)
                if (item.ToString()==parameter)
                {
                    var job = new EventSetLoop().createNew(Event.SOURCE.HUMAN, (LoopStatus.STATUS)(int)item, null);
                    if (SL.eventMng.execute(job))
                        return send(pMessage.reply("Mode change initiated successfully"));

                }

            return send(pMessage.reply("Mode couldn't be changed"));
        }

        private bool evalStatus(ComMessage pMessage, string[] pParameters)
        {
            Log.i(TAG, "Received sms status inquiry");

            var status = this.service.getStatus();

            if (status == null)
                return this.send(pMessage.reply("No status available"));

            var bg = status.bg.HasValue ? status.bg.Value.ToString("##0") : "-";
            var delta = status.metrics.delta.HasValue ? status.metrics.delta.Value.Text() : "-";
            var age = CommonUtils.getPrettyDateDelta(status.datetime);
            var bolus = status.lastBolus != null ? status.lastBolus.absolute.ToString("##0.##")+"iu" : "-";
            var bolusAge = status.lastBolus != null ? CommonUtils.getPrettyDateDelta(status.lastBolus.datetime) : "";
            var prediction = status.metrics?.analysis?.probableBG !=null && status.metrics.analysis.probableBG.HasValue ? status.metrics.analysis.probableBG.Value.ToString("###0") : "-";
            var iob = status.metrics?.analysis?.probableBG != null && status.metrics.analysis.totalInsulinOnboard.HasValue ? status.metrics.analysis.totalInsulinOnboard.Value.Text()+"iu" : "-";
            var cob = status.metrics?.carb != null ? status.metrics.carb.onboard.Text() : "-";
            var errors = status.conclusion?.errors != null && status.conclusion.errors.Count > 0 ? String.Join(";", status.conclusion.errors.Values.ToList()) : "0";
            var mode = status.status != null ? status.status.getStatus().ToString() : "-";
            var modeDuration = status.status != null && status.status.getDuration()>0 ? " "+CommonUtils.TimeSpanToLiteral(new TimeSpan(0, (int)status.status.getDuration(), 0))  :  "";
            var result = string.Format("BG: {0} {1}, Delta: {2}, Prediction: {3}, Last Bolus: {4} {5}, IOB: {6}, COB: {7}, Mode: {8}{9}, Errors: {10}", bg, age, delta, prediction, bolus, bolusAge, iob, cob, mode, modeDuration, errors);

            return this.send(pMessage.reply(result));
        }
        private bool evalHelp(ComMessage pMessage, string[] pParameters)
        {
            Log.i(TAG, "Received sms help");

            return this.send(pMessage.reply("Available commands: "+String.Join(", ", getCommands().ToArray())));
        }


        private bool evalPing(ComMessage pMessage, string[] pParameters)
        {
            Log.i(TAG, "Received sms ping");

            this.send(pMessage.reply("pong"));

            return true;
        }

        private bool evalDebug(ComMessage pMessage, string[] pParameters)
        {
            Log.i(TAG, "Received debug request");

            if (pParameters.Count() != 1)
                return send(pMessage.reply("Wrong Format"));

            var parameter = pParameters[0].ToUpper();

            if (parameter == "HELP") 
                return this.send(pMessage.reply("uploadlogs"));
            

            if (parameter.ToUpper()=="UPLOADLOGS")
            {
                SL.bus.post<LogUploadRequest>(new LogUploadRequest());

                return this.send(pMessage.reply("Request initiated"));
            }

            return true;
        }

        private bool evalMeal(ComMessage pMessage, string[] pParameters)
        {
            // MEAL 12g 0.5

            Log.i(TAG, "Received meal request");

            if (pParameters.Count() == 1 && pParameters[0].ToUpper()=="HELP")
                return send(pMessage.reply("Example: MEAL 10g 0.5iu"));

            if (pParameters.Count() != 2 || pParameters[0].ToLower().Ending(1) != "g"  || pParameters[1].ToLower().Ending(2) != "iu")
                return send(pMessage.reply("Wrong Format, expected MEAL 10g 0.5iu"));

            var carbs = CommonUtils.parseDurationString(pParameters[0].SkipEnding(1));
            var iu = CommonUtils.parseIUString(pParameters[1].SkipEnding(2));

            this.job = async () =>
            {
                if (SL.eventMng.execute(new EventMeal().createNew(Event.SOURCE.HUMAN, carbs, Configuration.NORMAL_GLYX, iu)) == false)
                    this.send(pMessage.reply("Couldn't execute treatment"));

                this.send(pMessage.reply("Scheduled execution"));
            };

            confirmationCode = generateChallenge();

            this.send(pMessage.reply(String.Format("Please confirm by replying with {0}", confirmationCode)));

            return true;
        }

        private string generateChallenge(int pLength=CHALLENGE_LENGTH)
        {
            const string chars = "abcdefghjkmnpqrstuvwxyz123456789";

            var random = new Random();

            return new string(Enumerable.Repeat(chars, pLength).Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private bool send(ComMessage pMessage)
        {
            SL.bus.post<ComMessage>(pMessage);

            return true;
        }

        private List<string> getCommands()
        {
            var values = Enum.GetValues(typeof(COMMANDS));
            var result = new List<string>();

            foreach (var item in values)
                result.Add(item.ToString());

            return result;
        }
    }
}