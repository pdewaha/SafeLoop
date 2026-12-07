using SafeLoop.BCL.Nightscout;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SafeLoop.BCL
{
    public partial class PlatformState : CloudEntity
    {
        public const string TAG = "Globals";
        public const string DOCUMENT = "Globals/state";


        public bool isBlocked { get; set; }
        public string blockAnnouncement { get; set; }
        public string latestAndroidVersion { get; set; }
        public string latestIOSVersion { get; set; }
        public string announcement { get; set; }

        public bool executed { get; set; }

        public PlatformState()
        {          
        }

        public static new async Task<PlatformState> fetch()
        {
            var state = await PlatformState.fetch<PlatformState>(null, true);

            if (state!=null && state.updated != null)
            {
                var last = SL.storage.GetDateTimeValue(Storage.LAST_PLATFORM_STATE, null);
                if (last.HasValue && state.updated > last.Value)
                {
                    Log.i(TAG, "Received new platform state");

                    SL.storage.setDate(Storage.LAST_PLATFORM_STATE, state.updated);
                    return state;
                }

#if UAT
                return state;
#endif

            }

            return null;
        }
        /*
        public async Task<bool> invokeNecessaryDialog(Activity pActivity, bool pConsiderDiscard=false, bool pIncludeHints=false)
        {
            if (pConsiderDiscard && executed)
                return true;

            if (announcement != null)
            {
                
                var dialog = new ConfirmationDialog(pActivity, "Announcement", announcement);
                await dialog.Show();
                if (pConsiderDiscard)
                {
                    discard();
                }
                return false;

            }

            if (isBlocked)
            {
                var dialog = new ConfirmationDialog(pActivity, "Announcement", blockAnnouncement);

                if (await dialog.Show())
                {
                    if (pConsiderDiscard)
                        discard();

                    SL.session.logout();

                    return false;
                }
            }

            if (latestAndroidVersion != null && Version.Parse(VersionTracking.CurrentVersion).Major < Version.Parse(latestAndroidVersion).Major)
            {
                await new ConfirmationDialog(pActivity, "Version", "Unfortunately the current version of your SafeLoop app, is not supported anymore. Please upgrade.").Show();
                return false;
            }

            if (pIncludeHints)
            {
                if (latestAndroidVersion != null && Version.Parse(VersionTracking.CurrentVersion).Minor < Version.Parse(latestAndroidVersion).Minor)
                {
                    await new ConfirmationDialog(pActivity, "Version", "There is a new SafeLoop version available. Please upgrade.").Show();

                    if (pConsiderDiscard)
                        discard();

                    return false;
                }
            }

            return true;
        }
        */

        public bool discard()
        {
            this.executed = true;
            return this.saveAs<PlatformState>(false);
        }
    }
}
