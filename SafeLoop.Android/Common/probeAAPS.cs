using System;
using System.Threading.Tasks;
using Android.Content;

namespace SafeLoop.BCL
{

    class probeAAPS : AAPSDirect
    {

        public probeAAPS(Context pContext) : base(pContext)
        {
        }

        public async Task<bool> start()
        {
            return await base.startDirectCommand("BG", 5) != null;
        }
    }
}
