using SafeLoop.BCL;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeLoop.Droid.Messages
{
    public class PermissionUpdate : DataUpdate
    {
        Permissions.PERMISSIONS permission;
        Permissions.ACCESS access;

        public PermissionUpdate(Permissions.PERMISSIONS pData, Permissions.ACCESS pAccess) : base()
        {
            permission = pData;
            access = pAccess;
        }
    }
}