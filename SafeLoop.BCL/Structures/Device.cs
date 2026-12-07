using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.BCL
{
    public class Device
    {
        public enum MODE
        {
            UNDEFINED = 0,
            MASTER = 1,
            SLAVE = 2,
            CLOUD = 3
        }

        public string id { get; set; }
        public string author { get; set; }
        public int mode { get; set; }


    }
}
