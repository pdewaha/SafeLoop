using System;
using J = Newtonsoft.Json.JsonPropertyAttribute;
using N = Newtonsoft.Json.NullValueHandling;

namespace SafeLoop.BCL.Nightscout
{
    public partial class Food
    {
        [J("_id", NullValueHandling = N.Ignore)] public string Id { get; set; }
        [J("type", NullValueHandling = N.Ignore)] public string Type { get; set; }
        [J("category", NullValueHandling = N.Ignore)] public string Category { get; set; }
        [J("subcategory", NullValueHandling = N.Ignore)] public string Subcategory { get; set; }
        [J("name", NullValueHandling = N.Ignore)] public string Name { get; set; }
        [J("portion", NullValueHandling = N.Ignore)] public string Portion { get; set; }
        [J("carbs", NullValueHandling = N.Ignore)] public string Carbs { get; set; }
        [J("fat", NullValueHandling = N.Ignore)] public string Fat { get; set; }
        [J("protein", NullValueHandling = N.Ignore)] public string Protein { get; set; }
        [J("energy", NullValueHandling = N.Ignore)] public string Energy { get; set; }
        [J("gi", NullValueHandling = N.Ignore)] public string Gi { get; set; }
        [J("unit", NullValueHandling = N.Ignore)] public string Unit { get; set; }
        [J("created_at", NullValueHandling = N.Ignore)] public DateTimeOffset? CreatedAt { get; set; }
    }

}
