using System;
using System.Collections.Generic;
using J = Newtonsoft.Json.JsonPropertyAttribute;
using N = Newtonsoft.Json.NullValueHandling;


namespace SafeLoop.BCL.Nightscout
{


    public partial class NSTreatment
    {
        [J("_id", NullValueHandling = N.Ignore)] public string Id { get; set; }
        [J("eventType", NullValueHandling = N.Ignore)] public string EventType { get; set; }
        [J("duration", NullValueHandling = N.Ignore)] public long? Duration { get; set; }
        [J("absolute", NullValueHandling = N.Ignore)] public double? Absolute { get; set; }
        [J("rate", NullValueHandling = N.Ignore)] public double? Rate { get; set; }
        [J("pumpId", NullValueHandling = N.Ignore)] public long? PumpId { get; set; }
        [J("created_at", NullValueHandling = N.Ignore)] public DateTimeOffset? CreatedAt { get; set; }
        [J("enteredBy", NullValueHandling = N.Ignore)] public string EnteredBy { get; set; }
        [J("NSCLIENT_ID", NullValueHandling = N.Ignore)] public long? NsclientId { get; set; }

        [J(Settings.NS_TREATMENT_PROPERTY)] public string iBot { get; set; }
        [J("carbs")] public long? Carbs { get; set; }
        [J("insulin")] public double? Insulin { get; set; }
        [J("date", NullValueHandling = N.Ignore)] public long? Date { get; set; }
        [J("isSMB", NullValueHandling = N.Ignore)] public bool? IsSmb { get; set; }
        [J("splitNow", NullValueHandling = N.Ignore)] public long? SplitNow { get; set; }
        [J("splitExt", NullValueHandling = N.Ignore)] public long? SplitExt { get; set; }
        [J("enteredinsulin", NullValueHandling = N.Ignore)] public double? Enteredinsulin { get; set; }
        [J("relative", NullValueHandling = N.Ignore)] public double? Relative { get; set; }
        [J("notes", NullValueHandling = N.Ignore)] public string Notes { get; set; }
        [J("glucose", NullValueHandling = N.Ignore)] public double? Glucose { get; set; }
        [J("reason", NullValueHandling = N.Ignore)] public string Reason { get; set; }
        [J("glucoseType", NullValueHandling = N.Ignore)] public string GlucoseType { get; set; }
        [J("units", NullValueHandling = N.Ignore)] public string Units { get; set; }
        [J("boluscalc", NullValueHandling = N.Ignore)] public Boluscalc Boluscalc { get; set; }
        [J("profile", NullValueHandling = N.Ignore)] public string Profile { get; set; }
        [J("profileJson", NullValueHandling = N.Ignore)] public string ProfileJson { get; set; }
        [J("profilePlugin", NullValueHandling = N.Ignore)] public string ProfilePlugin { get; set; }
        [J("targetBottom", NullValueHandling = N.Ignore)] public long? TargetBottom { get; set; }
        [J("targetTop", NullValueHandling = N.Ignore)] public long? TargetTop { get; set; }
        [J("SLEventID", NullValueHandling = N.Ignore)] public string SLEventID { get; set; }

    }

    public partial class Boluscalc
    {
        [J("profile", NullValueHandling = N.Ignore)] public string Profile { get; set; }
        [J("notes", NullValueHandling = N.Ignore)] public string Notes { get; set; }
        [J("eventTime", NullValueHandling = N.Ignore)] public DateTimeOffset? EventTime { get; set; }
        [J("targetBGLow", NullValueHandling = N.Ignore)] public long? TargetBgLow { get; set; }
        [J("targetBGHigh", NullValueHandling = N.Ignore)] public long? TargetBgHigh { get; set; }
        [J("isf", NullValueHandling = N.Ignore)] public long? Isf { get; set; }
        [J("ic", NullValueHandling = N.Ignore)] public long? Ic { get; set; }
        [J("iob", NullValueHandling = N.Ignore)] public long? Iob { get; set; }
        [J("bolusiob", NullValueHandling = N.Ignore)] public long? Bolusiob { get; set; }
        [J("basaliob", NullValueHandling = N.Ignore)] public long? Basaliob { get; set; }
        [J("bolusiobused", NullValueHandling = N.Ignore)] public bool? Bolusiobused { get; set; }
        [J("basaliobused", NullValueHandling = N.Ignore)] public bool? Basaliobused { get; set; }
        [J("bg", NullValueHandling = N.Ignore)] public long? Bg { get; set; }
        [J("insulinbg", NullValueHandling = N.Ignore)] public double? Insulinbg { get; set; }
        [J("insulinbgused", NullValueHandling = N.Ignore)] public bool? Insulinbgused { get; set; }
        [J("bgdiff", NullValueHandling = N.Ignore)] public long? Bgdiff { get; set; }
        [J("insulincarbs", NullValueHandling = N.Ignore)] public double? Insulincarbs { get; set; }
        [J("carbs", NullValueHandling = N.Ignore)] public long? Carbs { get; set; }
        [J("cob", NullValueHandling = N.Ignore)] public long? Cob { get; set; }
        [J("cobused", NullValueHandling = N.Ignore)] public bool? Cobused { get; set; }
        [J("insulincob", NullValueHandling = N.Ignore)] public long? Insulincob { get; set; }
        [J("othercorrection", NullValueHandling = N.Ignore)] public long? Othercorrection { get; set; }
        [J("insulinsuperbolus", NullValueHandling = N.Ignore)] public long? Insulinsuperbolus { get; set; }
        [J("insulintrend", NullValueHandling = N.Ignore)] public long? Insulintrend { get; set; }
        [J("insulin", NullValueHandling = N.Ignore)] public double? Insulin { get; set; }
        [J("superbolusused", NullValueHandling = N.Ignore)] public bool? Superbolusused { get; set; }
        [J("trendused", NullValueHandling = N.Ignore)] public bool? Trendused { get; set; }
        [J("trend", NullValueHandling = N.Ignore)] public string Trend { get; set; }
        [J("ttused", NullValueHandling = N.Ignore)] public bool? Ttused { get; set; }
    }

}
