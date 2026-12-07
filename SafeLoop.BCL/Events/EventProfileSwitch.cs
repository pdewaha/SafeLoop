using SafeLoop.BCL.Nightscout;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SafeLoop.Common;

// Only used when received in live, no need to scan events, as it is reflected in the profilename in devicestatus
namespace SafeLoop.BCL
{
    public class EventProfileSwitch : ExecutionEvent, ifLiveFillIn
    {
        public const string TAG = nameof(EventProfileSwitch);

        public const string NS_EVENT_TYPE = "Profile Switch";

        public override string getTag() => TAG;


        public EventProfileSwitch() : base()
        {
        }

        public Event createNew(Event.SOURCE pSource, double pModulation=1, double pDuration=60)
        {
            this.set("duration", pDuration);
            this.set("profileModulation", pModulation);


            return base.createNew(pSource, DESTINATION.MASTER);
        }


        async public override Task<Result> execute(ifContext pContext)
        {
            if ((await base.execute(pContext)).isSuccess() == false)
                return new Result(false, "Generic error");


            var cloudSettings = pContext.getCloudSettings();

            var result = await pContext.getPump().executeChangeProfile(cloudSettings.loopConfiguration.profile.getName(), getModulation());
            if (result.isSuccess() == false)
                return result;

            cloudSettings.loopConfiguration.profile.modulation = getModulation();
            cloudSettings.loopConfiguration.profile.deadline = getModulation() == 1 ? (DateTimeOffset?)null : DateTimeOffset.UtcNow.Add(new TimeSpan(0, getDuration(), 0));

            if (cloudSettings.saveAs<CloudSettings>(true) == false)
                return new Result(false, "Cloud synchronization error");



            this.triggerStatusRefresh();

            return new Result(true);
        }

        public int getDuration()
        {
            return (int) this.getDouble("duration");
        }

        public double getModulation()
        {
            return this.getDouble("profileModulation", 1d);
        }

        public override string getLabel()
        {
            return "Profile Switch";
        }

        public override string getDescription()
        {
            return string.Format(string.Format("Profile switched to {0:0}% with {1:0}mins", this.getModulation() * 100, this.getDuration()));
        }
       
    }
}
