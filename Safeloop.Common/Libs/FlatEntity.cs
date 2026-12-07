using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Common
{
    abstract public class FlatEntity : Entity, ifTimeIndexable
    {
        public const string TAG = "FlatEntity";

        public FlatEntity() : base()
        {

        }

        public long index { get { return Convert.ToInt64(this.id); } set { id = value.ToString(); } }

        public string getTag()
        {
            return this.GetType().getTag();
        }
    }
}
