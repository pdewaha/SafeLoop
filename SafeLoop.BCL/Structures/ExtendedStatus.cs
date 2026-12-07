using System;
using System.Collections.Generic;
using J = Newtonsoft.Json.JsonPropertyAttribute;
using N = Newtonsoft.Json.NullValueHandling;


namespace SafeLoop.BCL.Nightscout
{

    public partial class ExtendedStatus
    {
        [J("_id", NullValueHandling = N.Ignore)] public string Id { get; set; }
        [J("device", NullValueHandling = N.Ignore)] public string Device { get; set; }
        [J("loop", NullValueHandling = N.Ignore)] public Loop loop { get; set; }
        [J("pump", NullValueHandling = N.Ignore)] public Pump Pump { get; set; }
        [J("openaps", NullValueHandling = N.Ignore)] public Openaps Openaps { get; set; }
        [J("uploader", NullValueHandling = N.Ignore)] public Uploader Uploader { get; set; }

        [J("uploaderBattery", NullValueHandling = N.Ignore)] public long? UploaderBattery { get; set; }

        [J("created_at", NullValueHandling = N.Ignore)] public DateTimeOffset? CreatedAt { get; set; }
        [J("NSCLIENT_ID", NullValueHandling = N.Ignore)] public long? NsclientId { get; set; }

        public string getAPSID()
        {
            if (Openaps?.Suggested?.Timestamp == null || this.Openaps.Suggested.Timestamp.HasValue == false)
                return null;

            return this.Openaps.Suggested.Timestamp.Value.UtcTicks.ToString();
        }
    }

    public partial class Uploader
    {
        [J("battery", NullValueHandling = N.Ignore)] public long? Battery { get; set; }
        [J("value", NullValueHandling = N.Ignore)] public long? Value { get; set; }
        [J("display", NullValueHandling = N.Ignore)] public string Display { get; set; }
        [J("level", NullValueHandling = N.Ignore)] public long? Level { get; set; }
    }

    public partial class Openaps
    {
        [J("suggested", NullValueHandling = N.Ignore)] public Suggested Suggested { get; set; }
        [J("iob", NullValueHandling = N.Ignore)] public Iob Iob { get; set; }
    }

    public partial class Iob
    {
        [J("iob", NullValueHandling = N.Ignore)] public double? IobIob { get; set; }
        [J("basaliob", NullValueHandling = N.Ignore)] public double? Basaliob { get; set; }
        [J("activity", NullValueHandling = N.Ignore)] public double? Activity { get; set; }
        [J("time", NullValueHandling = N.Ignore)] public DateTimeOffset? Time { get; set; }
    }

    public partial class Suggested
    {
        [J("temp", NullValueHandling = N.Ignore)] public string Temp { get; set; }
        [J("bg", NullValueHandling = N.Ignore)] public long? Bg { get; set; }
        [J("tick", NullValueHandling = N.Ignore)] public string Tick { get; set; }
        [J("eventualBG", NullValueHandling = N.Ignore)] public long? EventualBg { get; set; }
        [J("insulinReq", NullValueHandling = N.Ignore)] public long? InsulinReq { get; set; }
        [J("deliverAt", NullValueHandling = N.Ignore)] public DateTimeOffset? DeliverAt { get; set; }
        [J("sensitivityRatio", NullValueHandling = N.Ignore)] public double? SensitivityRatio { get; set; }
        [J("predBGs", NullValueHandling = N.Ignore)] public PredBGs PredBGs { get; set; }
        [J("COB", NullValueHandling = N.Ignore)] public long? Cob { get; set; }
        [J("IOB", NullValueHandling = N.Ignore)] public double? Iob { get; set; }
        [J("reason", NullValueHandling = N.Ignore)] public string Reason { get; set; }
        [J("duration", NullValueHandling = N.Ignore)] public long? Duration { get; set; }
        [J("rate", NullValueHandling = N.Ignore)] public double? Rate { get; set; }
        [J("timestamp", NullValueHandling = N.Ignore)] public DateTimeOffset? Timestamp { get; set; }
    }

    public partial class PredBGs
    {
        [J("IOB", NullValueHandling = N.Ignore)] public List<long> Iob { get; set; }
        [J("ZT", NullValueHandling = N.Ignore)] public List<long> Zt { get; set; }
        [J("COB", NullValueHandling = N.Ignore)] public List<long> Cob { get; set; }
    }

    public partial class Loop
    {
        [J("status", NullValueHandling = N.Ignore)] public string Status { get; set; }
        [J("duration", NullValueHandling = N.Ignore)] public long? Duration { get; set; }
    }

    public partial class Pump
    {
        [J("battery", NullValueHandling = N.Ignore)] public Battery Battery { get; set; }
        [J("status", NullValueHandling = N.Ignore)] public Status Status { get; set; }
        [J("extended", NullValueHandling = N.Ignore)] public Extended Extended { get; set; }
        [J("reservoir", NullValueHandling = N.Ignore)] public long? Reservoir { get; set; }
        [J("clock", NullValueHandling = N.Ignore)] public DateTimeOffset? Clock { get; set; }
    }

    public partial class Battery
    {
        [J("percent", NullValueHandling = N.Ignore)] public long? Percent { get; set; }
    }

    public partial class Extended
    {
        [J("Version", NullValueHandling = N.Ignore)] public string Version { get; set; }
        [J("PumpIOB", NullValueHandling = N.Ignore)] public double? PumpIob { get; set; }
        [J("LastBolus", NullValueHandling = N.Ignore)] public string LastBolus { get; set; }
        [J("LastBolusAmount", NullValueHandling = N.Ignore)] public double? LastBolusAmount { get; set; }
        [J("TempBasalAbsoluteRate", NullValueHandling = N.Ignore)] public double? TempBasalAbsoluteRate { get; set; }
        [J("TempBasalStart", NullValueHandling = N.Ignore)] public string TempBasalStart { get; set; }
        [J("TempBasalRemaining", NullValueHandling = N.Ignore)] public long? TempBasalRemaining { get; set; }
        [J("ExtendedBolusAbsoluteRate", NullValueHandling = N.Ignore)] public double? ExtendedBolusAbsoluteRate { get; set; }
        [J("ExtendedBolusStart", NullValueHandling = N.Ignore)] public string ExtendedBolusStart { get; set; }
        [J("ExtendedBolusRemaining", NullValueHandling = N.Ignore)] public long? ExtendedBolusRemaining { get; set; }
        [J("BaseBasalRate", NullValueHandling = N.Ignore)] public double? BaseBasalRate { get; set; }
        [J("ActiveProfile", NullValueHandling = N.Ignore)] public string ActiveProfile { get; set; }
    }

    public partial class Status
    {
        [J("status", NullValueHandling = N.Ignore)] public string StatusStatus { get; set; }
        [J("timestamp", NullValueHandling = N.Ignore)] public DateTimeOffset? Timestamp { get; set; }
    }
}
