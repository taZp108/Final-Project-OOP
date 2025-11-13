using LTHDT.Modal.inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTHDT.Modal.TRANSACTION
{
    public abstract class Transaction
    {
        private int id;
        private DateTime timestamp;
        private Employee handleby;
        private Dictionary<int, List<InventoryItem>> itemtransactiom;

        public int ID { get { return id; } set { id = value; } }
        public DateTime TimeStamp { get { return timestamp; } set { timestamp = value; } }
        public Employee HandledBy { get { return handleby; } set { handleby = value; } }
        public Dictionary<int, List<InventoryItem>> ItemTransactiom { get { return itemtransactiom; } set { itemtransactiom = value; } }
        public double TotalBill { get { return sum(); } }


        protected Transaction()
        { 
            ItemTransactiom = new Dictionary<int, List<InventoryItem>>();
        }


        protected Transaction(int id, DateTime timeStamp, Employee handledBy)
        {
            this.ID = id;
            this.TimeStamp = timeStamp;
            this.HandledBy = handledBy;
            ItemTransactiom = new Dictionary<int, List<InventoryItem>>();

        }

        public void AddTransactionItem(int wh, InventoryItem item)
        {

            if (!ItemTransactiom.ContainsKey(wh))
                ItemTransactiom[wh] = new List<InventoryItem>();
            this.ItemTransactiom[wh].Add(item);
        }

        public abstract bool Apply();

        protected double sum()
        {
            double res = 0;
            foreach (List<InventoryItem> items in ItemTransactiom.Values)
            {
                foreach (InventoryItem item in items)
                {
                    res += item.TotalPrice;
                }
            }
            return res;
        }
        public override string ToString()
        {
            return string.Format("Txn[{0}] at {1} by {2}", this.ID, this.TimeStamp.ToString("yyyy-MM-dd HH:mm"), this.HandledBy == null ? "Unknown" : this.HandledBy.Name);
        }
    }
}
