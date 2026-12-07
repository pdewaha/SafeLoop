//using Android.Support.Design.Widget;
using Android.Widget;
using Google.Android.Material.TextField;
using SafeLoop.BCL;
using SafeLoop.Common;
using SafeLoop.Loop;
using System;
using System.Collections.Generic;

namespace SafeLoop.Droid.Dialogs
{
    public class MealDialog : CorrectionDialog
    {
        private int? carbs;
        private Spinner spinner;
        private Dictionary<long, string> itemList;
        private ArrayAdapter<string> adapter;
        private EditText carbEntry;

        public MealDialog(MainActivity pActivity, int? pCarbs) : base(pActivity, Event.SOURCE.HUMAN)
        {
            carbs = pCarbs;
        }


        protected override void createView(int pLayout = Resource.Layout.mealDialog)
        {
            base.createView(Resource.Layout.mealDialog);
            
            itemList = createItemList();
            adapter = new ArrayAdapter<string>(activity, Android.Resource.Layout.SimpleSpinnerItem, new List<string>(itemList.Values));
            adapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);

            spinner = view.FindViewById<Spinner>(Resource.Id.mealDialogSpinner);
            spinner.Prompt = "Select quantity";
            spinner.Adapter = adapter;
            spinner.SetSelection(2);

            var viewCreated = false;
            spinner.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>((object sender, AdapterView.ItemSelectedEventArgs e)=> {
                if (viewCreated)
                    initRecalculation();
            });

            viewCreated = true;


            carbEntry = this.configureTextInput(view, Resource.Id.mealCarbEntry, (txt) =>
            {
                if (CommonUtils.validateIU(txt, true)==false)
                    return "0";

                carbs = (int?)CommonUtils.Text2IU(txt);

                this.initRecalculation();
                //enableButtons(, Resource.Id.TCarbsButton);

                return txt;
            });

            if (this.carbs.HasValue)
                carbEntry.Text = this.carbs.ToString();
        }

        public override void OnStart()
        {
            base.OnStart();

            if (this.carbs.HasValue==false)
            {
                setVisible(Resource.Id.adjustHeader, false);
                setFormAppendix(false);
            }
        }

        private Dictionary<long, string> createItemList()
        {
            var result = new Dictionary<long, string>();

            result.Add((long)EventMeal.ABSORBTIONRATE.VERY_FAST, "Very fast");
            result.Add((long)EventMeal.ABSORBTIONRATE.FAST, "Fast");
            result.Add((long)EventMeal.ABSORBTIONRATE.NORMAL, "Normal");
            result.Add((long)EventMeal.ABSORBTIONRATE.SLOW, "Slow");
            result.Add((long)EventMeal.ABSORBTIONRATE.VERY_SLOW, "Very slow");

            return result;
        }

        protected void hideAdditionnalContent()
        {
            view.FindViewById(Resource.Id.DialogContentDetails).setVisible(false);
        }

        protected void hideAbsorptionRate()
        {
            view.FindViewById(Resource.Id.absorptionSpeedbox).setVisible(false);
        }

        protected void hideInsulinAdjustment()
        {
            view.FindViewById(Resource.Id.adjustHeader2).setVisible(false);
        }

        private void absorptionChanged(object sender, RadioGroup.CheckedChangeEventArgs e)
        {
            initRecalculation();
        }

        protected virtual EventMeal.ABSORBTIONRATE getSelectedAbsorption()
        {

            var keys = new List<long>(this.itemList.Keys);


            return (EventMeal.ABSORBTIONRATE) keys[this.spinner.SelectedItemPosition];
        }


        protected async override void calculateInstructionsFor(long? pBG, double pInsulinAdjustment)
        {

            if (carbs.HasValue == false)
                return;

            setVisible(Resource.Id.adjustHeader, true);
            setFormAppendix(true);
            setConfirmEnabled(true);

            var bgSeries = this.getContext().getStatus().series.ContainsKey(Series.SYNTHETIC_BG_PREDICTION) ? this.getContext().getStatus().series[Series.SYNTHETIC_BG_PREDICTION].getAsDataPoints() : null;

            var calculator = new MealCalculator(this.getContext(), this.getContext().getStatus().metrics, bgSeries);

            var result = await calculator.execute(pInsulinAdjustment, carbs.Value, getSelectedAbsorption(), pBG);

            if (result.isSuccess() == false)
            {
                showOrHideFeedback(result.getMessage());
                return;
            }

            setInstructions(calculator.getEvent());
        }
    }
}