using System;
using System.Collections.Generic;
using J = Newtonsoft.Json.JsonPropertyAttribute;
using N = Newtonsoft.Json.NullValueHandling;


namespace SafeLoop.BCL.Nightscout
{

    public partial class Profiles
    {
        [J("_id", NullValueHandling = N.Ignore)] public string Id { get; set; }
        [J("defaultProfile", NullValueHandling = N.Ignore)] public string DefaultProfile { get; set; }
        [J("store", NullValueHandling = N.Ignore)] public Dictionary<string, Profile> Store { get; set; }
        [J("startDate", NullValueHandling = N.Ignore)] public DateTimeOffset? StartDate { get; set; }
        [J("mills", NullValueHandling = N.Ignore)] public string Mills { get; set; }
        [J("units", NullValueHandling = N.Ignore)] public string Units { get; set; }
        [J("created_at", NullValueHandling = N.Ignore)] public DateTimeOffset? CreatedAt { get; set; }
    }


    public partial class Profile
    {
        [J("dia", NullValueHandling = N.Ignore)] public string Dia { get; set; }
        [J("carbratio", NullValueHandling = N.Ignore)] public List<TimeElement> Carbratio { get; set; }
        [J("carbs_hr", NullValueHandling = N.Ignore)] public string CarbsHr { get; set; }
        [J("delay", NullValueHandling = N.Ignore)] public string Delay { get; set; }
        [J("sens", NullValueHandling = N.Ignore)] public List<TimeElement> Sens { get; set; }
        [J("timezone", NullValueHandling = N.Ignore)] public string Timezone { get; set; }
        [J("basal", NullValueHandling = N.Ignore)] public List<TimeElement> Basal { get; set; }
        [J("target_low", NullValueHandling = N.Ignore)] public List<TimeElement> TargetLow { get; set; }
        [J("target_high", NullValueHandling = N.Ignore)] public List<TimeElement> TargetHigh { get; set; }
        [J("startDate", NullValueHandling = N.Ignore)] public DateTimeOffset? StartDate { get; set; }
        [J("units", NullValueHandling = N.Ignore)] public string Units { get; set; }
    }

    public partial class TimeElement
    {
        [J("time", NullValueHandling = N.Ignore)] public string Time { get; set; }
        [J("value", NullValueHandling = N.Ignore)] public string Value { get; set; }
        [J("timeAsSeconds", NullValueHandling = N.Ignore)] public string TimeAsSeconds { get; set; }
    }
}
