using Android.Text;
using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.BCL.Store;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SafeLoop.Droid.Dialogs
{
    public class HypoDialog : SafeLoop.Droid.Dialogs.Dialog<bool>
    {

        public const string TAG = "HypoDialog";

        private FoodItem foodItem;
        ArrayAdapter<string> adapter;

        private TextView header;
        private Spinner spinner;
        private Dictionary<double, string> itemList;

        double quantity;
        string quantityLabel;


        public HypoDialog(MainActivity pActivity, FoodItem pFoodItem) : base(pActivity, "Hypo Snack")
        {
            foodItem = pFoodItem;

            alert.SetPositiveButton("Confirm", (senderAlert, args) =>
            {
                setResult(true);

                execute();

            });

            alert.SetNegativeButton("Cancel", (senderAlert, args) =>
            {
                setResult(false);
            });
        }

        protected override void createView(int pLayout = Resource.Layout.instructionDialog)
        {
            view = setCustomView(Resource.Layout.hypoSnackDialogForm);

            //configureFlipBox(view, Resource.Id.iDialogDetails, "Additonal");

            // actions = view.FindViewById<TextView>(Resource.Id.iDialogActions);
            spinner = view.FindViewById<Spinner>(Resource.Id.hypoDialogQuantity);
            header = view.FindViewById<TextView>(Resource.Id.iDialogHypoFoodItem);

            spinner.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(itemSelected);


            header.TextFormatted = Html.FromHtml(string.Format("<b>{0}</b> has <b>{1}</b><i>g</i> of carbs per <b>{2}</b><i>{3}</i>", foodItem.name, foodItem.carbs, foodItem.portion, foodItem.getUnitInText()), FromHtmlOptions.ModeLegacy);

            itemList = createItemList();
            adapter = new ArrayAdapter<string>(activity, Android.Resource.Layout.SimpleSpinnerItem, new List<string>(itemList.Values));
            adapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);

            spinner.Prompt = "Select quantity";
            spinner.Adapter = adapter;
        }

        public override void OnStart()
        {
            showOrHideFeedback(null);
            setConfirmEnabled(false);
        }

        private void execute()
        {

            var evt = new EventHypoSnack().createNew(Event.SOURCE.HUMAN, quantity, quantityLabel, foodItem);

            SL.eventMng.execute(evt);
        }

        private Dictionary<double, string> createItemList()
        {
            var result = new Dictionary<double, string>();

            result.Add(0, "Select quantity");

            if (foodItem.unit.Equals((int)FoodItem.FOOD_UNIT.PIECE))
            {
                result.Add(0.5, "1/2 piece");
                result.Add(1, "1 pieces");
                result.Add(2, "2 pieces");
                result.Add(3, "3 pieces");
                result.Add(4, "4 pieces");
            }


            if (foodItem.unit.Equals((int)FoodItem.FOOD_UNIT.GRAMS))
            {
                result.Add(2, "2 grams");
                result.Add(4, "4 grams");
                result.Add(6, "6 grams");
                result.Add(8, "8 grams");
                result.Add(10, "10 grams");
                result.Add(12, "12 grams");
                result.Add(14, "14 grams");
                result.Add(16, "16 grams");
                result.Add(18, "18 grams");
                result.Add(20, "20 grams");
                result.Add(30, "30 grams");
                result.Add(40, "40 grams");
                result.Add(50, "50 grams");
                result.Add(60, "60 grams");

            }

            if (foodItem.unit.Equals((int)FoodItem.FOOD_UNIT.MILLILITER))
            {

                result.Add(50, "50 ml");
                result.Add(100, "100 ml");
                result.Add(150, "150 ml");
                result.Add(200, "200 ml");
                result.Add(250, "250 ml");
            }

            return result;
        }

        private string createExplanation(string pQuantityLabel, double pQuantity)
        {
            return String.Format("<b>{0}</b> of <b>{1}</b> adding up to <b>{2}</b><i>g</i> of carbs", pQuantityLabel, foodItem.name, foodItem.getCarbsPerQuantity(pQuantity));
        }


        private void itemSelected(object sender, AdapterView.ItemSelectedEventArgs e)

        {

            var position = e.Position;
            if (position == 0)
            {
                showOrHideFeedback(null);
                setConfirmEnabled(false);
                //actions.Text = "";
                return;
            }

            quantityLabel = itemList.Values.ToList()[position];
            quantity = itemList.Keys.ToList()[position];

            Log.d(TAG, "Quantity (" + quantityLabel + ") selected");

            showOrHideFeedback(createExplanation(quantityLabel, quantity));
            setConfirmEnabled(true);

        }
    }
}