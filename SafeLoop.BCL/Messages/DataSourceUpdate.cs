using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.BCL
{

     abstract public class DataSourceUpdate<T> : Update where T : class
    {
        public const string TAG = "AAPSyncUpdate";

        private T data;
        private List<T> dataList;

        public override string getTag()
        {
            return TAG;
        }

        public DataSourceUpdate()
        {
        }

        public DataSourceUpdate(T pData)
        {
            if (pData == null)
            {
                throw new Exception("Empty payload");
            }


            data = pData;
            dataList = new List<T>() { pData };
        }

        public DataSourceUpdate(List<T> pData)
        {
            if (pData == null)
            {
                throw new Exception("Empty payload");
            }
            dataList = pData;

            if (pData.Count > 0)
                data = pData[0];

        }
        public T get()
        {
            return data;
        }

        public List<T> getList()
        {
            return this.dataList;
        }
    }
}
