using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Common
{
    abstract public class Entity 
    {
        public Entity()
        {

        }

        public abstract string id { get; set; }        
        public abstract DateTimeOffset datetime { get; set; }  

        public string getTag()
        {
            return this.GetType().getTag();
        }
    }
}
