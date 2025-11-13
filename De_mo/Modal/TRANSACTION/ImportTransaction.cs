using LTHDT.Modal.inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTHDT.Modal.TRANSACTION
{
    public class ImportTransaction : Transaction
    {

        private Supplier supplier;


        public Supplier Supplier { get { return supplier; } set { supplier = value; } }


        public ImportTransaction() : base() { }
        


        public ImportTransaction(int id, DateTime timeStamp, Employee handledBy, Supplier supplier)
        : base(id, timeStamp, handledBy)
        {
            this.Supplier = supplier;
        }





        public override bool Apply()
        {
            if (ItemTransactiom.Count == 0) return false;

            foreach(int wh in ItemTransactiom.Keys)
            {
                foreach(InventoryItem item in ItemTransactiom[wh])
                {
                    Warehouse warehouse = InventoryManager.Instance.FindWarehouseById(wh);
                    InventoryItem whItem = warehouse.FindItemByItemId(item.ID);
                    if(whItem == null)
                    {
                        warehouse.AddItem(item);
                    }
                    else
                    {
                        whItem.IncreaseQuantity(item.Quantity);
                    }
                }
            }

            return true;
        }



    }
}
