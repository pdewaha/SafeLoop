using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.BCL
{
    public class Permissions
    {
        public enum PERMISSIONS { 
            SMS_PERMISSION_CODE = 1,
            STORAGE_PERMISSION_CODE = 2,
            ACTIVITY = 3
        };

        public enum ACCESS
        {
            GRANTED = 1,
            DENIED = 2
        };
    }
}
