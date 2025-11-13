using LTHDT.Modal.inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTHDT.Modal.TRANSACTION
{
    public class ExportTransaction : Transaction
    {
        private Customer customer;

        public Customer Customer { get { return customer; } set { customer = value; } }


        public ExportTransaction() : base() { }


        public ExportTransaction(int id, DateTime timeStamp, Employee handledBy, Customer customer)
        : base(id, timeStamp, handledBy)
        {
            this.Customer = customer;
        }





        public override bool Apply()
        {

            if (ItemTransactiom.Count == 0) return false;

            foreach (int wh in ItemTransactiom.Keys)
            {
                foreach (InventoryItem item in ItemTransactiom[wh])
                {
                    Warehouse warehouse = InventoryManager.Instance.FindWarehouseById(wh);
                    InventoryItem whItem = warehouse.FindItemByItemId(item.ID);
                    if (whItem == null)
                        return false;
                    if (whItem.Quantity < item.Quantity)
                    {
                        MessageBox.Show($"Số Lượng Sản Phẩm {item.ProductName} Không Đủ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                    else if (whItem.Quantity == item.Quantity)
                    {
                        warehouse.RemoveItemById(item.ID);
                    }
                    else
                    {
                        whItem.DecreaseQuantity(item.Quantity);
                    }

                }
            }

            return true;
        }
     
    }
}
