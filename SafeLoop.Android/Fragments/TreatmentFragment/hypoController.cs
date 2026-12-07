using Android.Widget;
using SafeLoop.BCL;
using SafeLoop.BCL.Nightscout;
 
using SafeLoop.Droid.Dialogs;
using SafeLoop.Droid.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SafeLoop.Droid
{
    public class hypoController : viewController
    {
        /*
        public const string TAG = "HypoController";

        Spinner spinner;
       // List<FoodItem> items;
        ArrayAdapter<string> adapter;
        FoodItem selected;

        public hypoController() : base()
        {

        }

        public async override void OnCreate()
        {
            base.OnCreate();
            
            spinner = view.FindViewById<Spinner>(Resource.Id.THypoSnackInput);
            spinner.ItemSelected += new EventHandler<AdapterView.ItemSelectedEventArgs>(itemSelected);

            items = FoodManager.GetInstance().getFoodsOf("HypoSnack");
            var foodnames = adaptFoodList(items);

            adapter = new ArrayAdapter<string>(fragment.Activity, Android.Resource.Layout.SimpleSpinnerItem, foodnames);
            adapter.SetDropDownViewResource(Android.Resource.Layout.SimpleSpinnerDropDownItem);

            spinner.Adapter = adapter;

            /*
            addButtonHandler(Resource.Id.THypoButton, async (s,e) => {

                if (selected == null)
                    return;

                var result = await new HypoDialog(this.Activity, selected).Show();

                enableButtons(false, Resource.Id.THypoButton);
                spinner.SetSelection(0);
            });
        }
        
        public List<string> adaptFoodList(List<FoodItem> pInputItems)
        {

            var foodNames = new List<string>() { { "Select hypo snack" } };

            items = pInputItems.Where(x => x.category.Equals("HypoSnack")).ToList();
            foodNames.AddRange(items.Select(x => x.name).ToList());

            return foodNames;
        }

        public void receiveUpdate(FoodsUpdate pUpdate)
        {
            items = (pUpdate as DataSourceUpdate<Foods>).get().items;

            adapter.Clear();
            adapter.AddAll(adaptFoodList(items));
            adapter.NotifyDataSetChanged();

        }

        private async void itemSelected(object sender, AdapterView.ItemSelectedEventArgs e)
        {

            if (e.Position == 0)
            {
                //      enableButtons(false, Resource.Id.THypoButton);
                return;
            }

            if (items.Count > e.Position - 1)
            {
                var position = e.Position - 1;

                selected = items[position];

                //    enableButtons(true, Resource.Id.THypoButton);

                Log.d(TAG, "Hypo Snack (" + position + ") got selected");

                execute();

            } 
        }

        private async void execute()
        {
            if (selected == null)
            {
                return;
            }

            var result = await this.showDialog(new HypoDialog(Activity, selected));

            //     enableButtons(false, Resource.Id.THypoButton);
            spinner.SetSelection(0);
        }*/
    }
}