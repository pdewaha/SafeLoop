using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.BCL.Nightscout
{
    public class NSDocument
    {
        public Dictionary<string, string> data { get; set; }

        public NSDocument()
        {
            this.data = new Dictionary<string, string>();

        }
        public void Add(string pKey, string pValue)
        {
            this.data.Add(pKey, pValue);
        }
    }
}
