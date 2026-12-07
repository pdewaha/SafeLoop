using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using J = Newtonsoft.Json.JsonPropertyAttribute;
using R = Newtonsoft.Json.Required;
using N = Newtonsoft.Json.NullValueHandling;


namespace SafeLoop.BCL.Nightscout
{

    public partial class NSResult
    {
        [J("n", NullValueHandling = N.Ignore)] public long? Number { get; set; }
        [J("nModified", NullValueHandling = N.Ignore)] public long? NModified { get; set; }
        [J("upserted", NullValueHandling = N.Ignore)] public List<Upserted> Upserted { get; set; }
        [J("opTime", NullValueHandling = N.Ignore)] public OpTime OpTime { get; set; }
        [J("electionId", NullValueHandling = N.Ignore)] public string ElectionId { get; set; }
        [J("ok", NullValueHandling = N.Ignore)] public long? Ok { get; set; }
        [J("operationTime", NullValueHandling = N.Ignore)] public string OperationTime { get; set; }
        [J("$clusterTime", NullValueHandling = N.Ignore)] public ClusterTime ClusterTime { get; set; }
    }

    public partial class ClusterTime
    {
        [J("clusterTime", NullValueHandling = N.Ignore)] public string ClusterTimeClusterTime { get; set; }
        [J("signature", NullValueHandling = N.Ignore)] public Signature Signature { get; set; }
    }

    public partial class Signature
    {
        [J("hash", NullValueHandling = N.Ignore)] public string Hash { get; set; }
        [J("keyId", NullValueHandling = N.Ignore)] public string KeyId { get; set; }
    }

    public partial class OpTime
    {
        [J("ts", NullValueHandling = N.Ignore)] public string Ts { get; set; }
        [J("t", NullValueHandling = N.Ignore)] public long? T { get; set; }
    }

    public partial class Upserted
    {
        [J("index", NullValueHandling = N.Ignore)] public long? Index { get; set; }
        [J("_id", NullValueHandling = N.Ignore)] public string Id { get; set; }
    }
}