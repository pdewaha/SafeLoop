using System;
using System.Collections.Generic;
using J = Newtonsoft.Json.JsonPropertyAttribute;
using N = Newtonsoft.Json.NullValueHandling;

namespace SafeLoop.BCL.Nightscout
{
    public partial class SGV
    {
        [J("mgdl", NullValueHandling = N.Ignore)] public long? Mgdl { get; set; }
        [J("mills", NullValueHandling = N.Ignore)] public long? Mills { get; set; }
        [J("device", NullValueHandling = N.Ignore)] public string Device { get; set; }
        [J("direction", NullValueHandling = N.Ignore)] public string Direction { get; set; }
        [J("sgv", NullValueHandling = N.Ignore)] public double? sgv { get; set; }
        [J("date", NullValueHandling = N.Ignore)] public long? date { get; set; }
        [J("scaled", NullValueHandling = N.Ignore)] public long? Scaled { get; set; }
        [J("NSCLIENT_ID", NullValueHandling = N.Ignore)] public long? NsclientId { get; set; }
    }
}

//[{"device":"AndroidAPS-xDrip$sensorType","date":1607551305417,"dateString":"2020-12-09T22:01:45Z","sgv":104.18113853070614,"direction":"9","type":"sgv","NSCLIENT_ID":"1607551305467"}]



namespace SafeLoop.BCL.Nightscout
{
    public partial class BgReading
    {
        [J("sgv", NullValueHandling = N.Ignore)] public double? sgv { get; set; }
        [J("date", NullValueHandling = N.Ignore)] public long? date { get; set; }
        [J("direction", NullValueHandling = N.Ignore)] public string Direction { get; set; }

    }
}


