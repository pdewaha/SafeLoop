using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.BCL
{
    public interface ifContext
    {
        Status getStatus();
        CloudSettings getCloudSettings();

        bool inMasterMode();

        SafePump getPump();


 /*       void showToast(string pMessage, ViewUtils.ATTENTION_LEVEL pLevel = ViewUtils.ATTENTION_LEVEL.NEUTRAL);*/
        T spawnEvent<T>(DateTimeOffset? pOptionalDateIndiciation = null) where T : Event, new();

        iLoopInterface getLoopInterface();
    }
}
