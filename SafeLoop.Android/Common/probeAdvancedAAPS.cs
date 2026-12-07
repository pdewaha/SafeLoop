using System;
using System.Threading.Tasks;
using Android.Content;

namespace SafeLoop.BCL
{

    class probeAdvancedAAPS : AAPSDirect
    {

        public probeAdvancedAAPS(Context pContext) : base(pContext)
        {
        }

        public async Task<bool> start()
        {
            var result = await base.startDirectCommand("BG",  10);

            return result != null;// && result.ToLower().Equals("");
        }
    }
}
