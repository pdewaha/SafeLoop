using Android.Graphics;
using Android.Views;
using Android.Widget;
using SafeLoop.BCL;
using System;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{
    class phoneAndPumpDataController : viewController
    {
        private static readonly Color NormalValueColor = Color.ParseColor("#0F172A");
        private static readonly Color WarningValueColor = Color.ParseColor("#92400E");
        private static readonly Color AlertValueColor = Color.ParseColor("#B91C1C");

        public override void dataUpdate(Status pStatus)
        {
            try
            {
                updataData(pStatus);
                updateVisual(pStatus);
            }
            catch (Exception)
            {
            }
        }

        private void updataData(Status pStatus)
        {
            var peripherals = pStatus?.peripherals;
            updateText(Resource.Id.dbPumpBat, peripherals?.pumpBattery * 100);
            updateText(Resource.Id.dbPhoneBat, peripherals?.phoneBattery * 100);
            updateAge(Resource.Id.dbCage, Resource.Id.dbCageUnit, peripherals?.cage);
            updateAge(Resource.Id.dbIage, Resource.Id.dbIageUnit, peripherals?.iage);
            updateAge(Resource.Id.dbSage, Resource.Id.dbSageUnit, peripherals?.sage);
            updateAge(Resource.Id.dbBage, Resource.Id.dbBageUnit, peripherals?.bage);
            updateAge(Resource.Id.dbProfileAge, Resource.Id.dbProfileAgeUnit, new TimeSpan(0)); // replace
            updateText(Resource.Id.dbReservoir, peripherals?.iReservoir);
        }

        private async Task updateVisual(Status pStatus)
        {
            var features = pStatus?.metrics?.features;
            var peripherals = pStatus?.peripherals;

            updateText(Resource.Id.dbCarbPerIU, features?.cif);
            updateText(Resource.Id.dbSensitivity, features?.isf);

            if (peripherals == null)
            {
                resetTileVisuals();
                return;
            }

            var warnLowPump = SL.storage.getIntValue(Storage.PUMP_BATTERY_LOW_WARNING, Settings.PUMP_BATTERY_LOW_WARNING);
            var alertLowPump = SL.storage.getIntValue(Storage.PUMP_BATTERY_LOW_ALERT, Settings.PUMP_BATTERY_LOW_ALERT);
            var pumpPercent = peripherals.pumpBattery.HasValue ? (int?)(peripherals.pumpBattery.Value * 100d) : null;
            var pumpAlert = pumpPercent.HasValue && pumpPercent.Value <= alertLowPump;
            var pumpWarning = !pumpAlert && pumpPercent.HasValue && pumpPercent.Value <= warnLowPump;
            alerts += updateAttentionLevelIfLess(Resource.Id.dbPumpBatLabel, pumpPercent, warnLowPump, alertLowPump);
            applyTileVisual(Resource.Id.dbPumpBatTile, Resource.Id.dbPumpBat, Resource.Id.dbPumpBatAlertBadge, pumpAlert, pumpWarning);

            var warnLowPhone = SL.storage.getIntValue(Storage.PHONE_BATTERY_LOW_WARNING, Settings.PHONE_BATTERY_LOW_WARNING);
            var alertLowPhone = SL.storage.getIntValue(Storage.PHONE_BATTERY_LOW_ALERT, Settings.PHONE_BATTERY_LOW_ALERT);
            var phonePercent = peripherals.phoneBattery.HasValue ? (int?)(peripherals.phoneBattery.Value * 100d) : null;
            var phoneAlert = phonePercent.HasValue && phonePercent.Value <= alertLowPhone;
            var phoneWarning = !phoneAlert && phonePercent.HasValue && phonePercent.Value <= warnLowPhone;
            alerts += updateAttentionLevelIfLess(Resource.Id.dbPhoneBatLabel, phonePercent, warnLowPhone, alertLowPhone);
            applyTileVisual(Resource.Id.dbPhoneBatTile, Resource.Id.dbPhoneBat, Resource.Id.dbPhoneBatAlertBadge, phoneAlert, phoneWarning);

            var warnCage = SL.storage.getIntValue(Storage.PUMP_CAGE_WARNING, Settings.PUMP_CAGE_WARNING);
            var alerCage = SL.storage.getIntValue(Storage.PUMP_CAGE_ALERT, Settings.PUMP_CAGE_ALERT);
            var cageHours = peripherals.cage.HasValue ? (int?)(peripherals.cage.Value / 60) : null;
            var cageAlert = Status.isCageAlert(peripherals) || (cageHours.HasValue && cageHours.Value >= alerCage);
            var cageWarning = !cageAlert && cageHours.HasValue && cageHours.Value >= warnCage;
            applyMetricAttention(Resource.Id.dbCageLabel, cageAlert, cageWarning);
            applyTileVisual(Resource.Id.dbCageTile, Resource.Id.dbCage, Resource.Id.dbCageAlertBadge, cageAlert, cageWarning);

            var warnSage = SL.storage.getIntValue(Storage.PUMP_SAGE_WARNING, Settings.PUMP_SAGE_WARNING);
            var alerSage = SL.storage.getIntValue(Storage.PUMP_SAGE_ALERT, Settings.PUMP_SAGE_ALERT);
            var sageHours = peripherals.sage.HasValue ? (int?)(peripherals.sage.Value / 60) : null;
            var sageAlert = sageHours.HasValue && sageHours.Value >= alerSage;
            var sageWarning = !sageAlert && sageHours.HasValue && sageHours.Value >= warnSage;
            alerts += updateAttentionLevelIfMore(Resource.Id.dbSageLabel, sageHours, warnSage, alerSage);
            applyTileVisual(Resource.Id.dbSageTile, Resource.Id.dbSage, Resource.Id.dbSageAlertBadge, sageAlert, sageWarning);

            var warnIage = SL.storage.getIntValue(Storage.PUMP_IAGE_WARNING, Settings.PUMP_IAGE_WARNING);
            var alerIage = SL.storage.getIntValue(Storage.PUMP_IAGE_ALERT, Settings.PUMP_IAGE_ALERT);
            var iageHours = peripherals.iage.HasValue ? (int?)(peripherals.iage.Value / 60) : null;
            var iageAlert = Status.isIageAlert(peripherals) || (iageHours.HasValue && iageHours.Value >= alerIage);
            var iageWarning = !iageAlert && iageHours.HasValue && iageHours.Value >= warnIage;
            applyMetricAttention(Resource.Id.dbIageLabel, iageAlert, iageWarning);
            applyTileVisual(Resource.Id.dbIageTile, Resource.Id.dbIage, Resource.Id.dbIageAlertBadge, iageAlert, iageWarning);

            var bageAlert = Status.isBageAlert(peripherals);
            applyMetricAttention(Resource.Id.dbBageLabel, bageAlert, false);
            applyTileVisual(Resource.Id.dbBageTile, Resource.Id.dbBage, Resource.Id.dbBageAlertBadge, bageAlert, false);

            var warnReservoir = SL.storage.getIntValue(Storage.PUMP_RESERVOIR_WARNING, Settings.PUMP_RESERVOIR_WARNING);
            var reservoirVal = peripherals.iReservoir.HasValue ? (int?)peripherals.iReservoir.Value : null;
            var reservoirAlert = Status.isReservoirAlert(peripherals);
            var reservoirWarning = !reservoirAlert && reservoirVal.HasValue && reservoirVal.Value <= warnReservoir;
            applyMetricAttention(Resource.Id.dbReservoirLabel, reservoirAlert, reservoirWarning);
            applyTileVisual(Resource.Id.dbReservoirTile, Resource.Id.dbReservoir, Resource.Id.dbReservoirAlertBadge, reservoirAlert, reservoirWarning);
        }

        private void applyMetricAttention(int pLabelId, bool pIsAlert, bool pIsWarning)
        {
            var level = pIsAlert
                ? ViewUtils.ATTENTION_LEVEL.ALERT
                : (pIsWarning ? ViewUtils.ATTENTION_LEVEL.WARNING : ViewUtils.ATTENTION_LEVEL.NONE);

            ViewUtils.updateAttentionLevel(view?.FindViewById(pLabelId), level);
            if (pIsAlert)
                alerts += 1;
        }

        private void applyTileVisual(int pTileId, int pValueId, int pBadgeId, bool pIsAlert, bool pIsWarning)
        {
            var tile = view?.FindViewById(pTileId);
            if (tile != null)
            {
                var bgRes = pIsAlert
                    ? Resource.Drawable.analytics_tile_alert
                    : (pIsWarning ? Resource.Drawable.analytics_tile_warning : Resource.Drawable.analytics_tile);
                tile.SetBackgroundResource(bgRes);
            }

            var valueView = view?.FindViewById<TextView>(pValueId);
            if (valueView != null)
            {
                valueView.SetTextColor(pIsAlert ? AlertValueColor : (pIsWarning ? WarningValueColor : NormalValueColor));
            }

            var badgeView = view?.FindViewById<TextView>(pBadgeId);
            if (badgeView != null)
            {
                badgeView.Visibility = pIsAlert ? ViewStates.Visible : ViewStates.Gone;
            }
        }

        private void resetTileVisuals()
        {
            applyTileVisual(Resource.Id.dbPumpBatTile, Resource.Id.dbPumpBat, Resource.Id.dbPumpBatAlertBadge, false, false);
            applyTileVisual(Resource.Id.dbPhoneBatTile, Resource.Id.dbPhoneBat, Resource.Id.dbPhoneBatAlertBadge, false, false);
            applyTileVisual(Resource.Id.dbCageTile, Resource.Id.dbCage, Resource.Id.dbCageAlertBadge, false, false);
            applyTileVisual(Resource.Id.dbSageTile, Resource.Id.dbSage, Resource.Id.dbSageAlertBadge, false, false);
            applyTileVisual(Resource.Id.dbIageTile, Resource.Id.dbIage, Resource.Id.dbIageAlertBadge, false, false);
            applyTileVisual(Resource.Id.dbBageTile, Resource.Id.dbBage, Resource.Id.dbBageAlertBadge, false, false);
            applyTileVisual(Resource.Id.dbReservoirTile, Resource.Id.dbReservoir, Resource.Id.dbReservoirAlertBadge, false, false);
        }
    }
}
