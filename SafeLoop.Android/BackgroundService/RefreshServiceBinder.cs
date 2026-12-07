using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;

namespace iBot
{
    public class RefreshServiceBinder : Binder
    {
    
        RefreshService service;

        public RefreshServiceBinder(RefreshService service)
        {
            this.service = service;
        }

        public RefreshService GetRefreshService()
        {
            return service;
        }
    }
}
