using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.BCL
{

     public class DataUpdate : Update
    {
        public const string TAG = "DataSourceUpdate";

        private Object data;

        public override string getTag()
        {
            return TAG;
        }

        public DataUpdate()
        {
        }

        public DataUpdate(Object pData)
        {
            data = pData;
        }

        public T get<T>() where T : class
        {
            return data as T;
        }
    }
}
