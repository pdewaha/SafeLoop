using SafeLoop.Common;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.BCL
{
    public class Indicators : FlatEntity, ifTimeIndexable
    {
        [PrimaryKey]
        public override string id { get; set; }
        public override DateTimeOffset datetime { get; set; }

        [Indexed]
        public long index { get; set; }
    }
}
