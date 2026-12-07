using System;

namespace SafeLoop.Droid
{
    class Intents
    {

        public const String RECEIVER_PERMISSION = "com.eveningoutpost.dexdrip.permissions.RECEIVE_BG_ESTIMATE";

        public const String ACTION_NEW_BG_ESTIMATE = "com.eveningoutpost.dexdrip.BgEstimate";
        public const String EXTRA_SENDER = "com.eveningoutpost.dexdrip.Extras.Sender";
        public const String EXTRA_BG_ESTIMATE = "com.eveningoutpost.dexdrip.Extras.BgEstimate";
        public const String EXTRA_BG_SLOPE = "com.eveningoutpost.dexdrip.Extras.BgSlope";
        public const String EXTRA_BG_SLOPE_NAME = "com.eveningoutpost.dexdrip.Extras.BgSlopeName";
        public const String EXTRA_SENSOR_BATTERY = "com.eveningoutpost.dexdrip.Extras.SensorBattery";
        public const String EXTRA_TIMESTAMP = "com.eveningoutpost.dexdrip.Extras.Time";
        public const String EXTRA_RAW = "com.eveningoutpost.dexdrip.Extras.Raw";
        public const String EXTRA_NOISE = "com.eveningoutpost.dexdrip.Extras.Noise";
        public const String EXTRA_NOISE_WARNING = "com.eveningoutpost.dexdrip.Extras.NoiseWarning";
        public const String EXTRA_NOISE_BLOCK_LEVEL = "com.eveningoutpost.dexdrip.Extras.NoiseBlockLevel";
        public const String EXTRA_NS_NOISE_LEVEL = "com.eveningoutpost.dexdrip.Extras.NsNoiseLevel";
        public const String XDRIP_DATA_SOURCE_DESCRIPTION = "com.eveningoutpost.dexdrip.Extras.SourceDesc";
        public const String XDRIP_DATA_SOURCE_INFO = "com.eveningoutpost.dexdrip.Extras.SourceInfo";

    }
}