using System;
using System.Threading.Tasks;
using Android.Content;

namespace SafeLoop.BCL
{

    class probeSMS : AAPSDirect
    {

        public probeSMS(Context pContext) : base(pContext)
        {
        }

        public async Task<bool> start()
        {
            return await base.startDirectCommand("BG", 15, ComMessage.TYPE.COMMAND_SEND_SMS) != null;
        }
    }
}
