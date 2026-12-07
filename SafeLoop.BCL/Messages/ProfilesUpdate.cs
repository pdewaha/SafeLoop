using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace SafeLoop.BCL
{
    public class ProfilesUpdate : DataSourceUpdate<Profiles>
    {
        public ProfilesUpdate(Profiles pData) : base(pData)
        {
            Log.d(TAG, "Received profile update");
        }
    }
}