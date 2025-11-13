using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTHDT.Modal.inventory
{
    public class Warehouse : IHasAvatar, IIdentifiable
    {
        private int id;
        private string name;
        private string address;
        private List<InventoryItem> items;
        private byte[] avatar;

        public int Id
        {
            get { return id; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(Id), "Id must be non-negative.");
                id = value;
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Name cannot be empty.", nameof(Name));
                name = value;
            }
        }

        public string Address
        {
            get { return address; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Address cannot be empty.", nameof(Address));
                address = value;
            }
        }
        public List<InventoryItem> Items { get { return items; } set { items = value; } }
        public byte[] Avatar
        {
            get { return avatar; }
            set { avatar = value; }
        }
        public int SumQuantity { get { return SumQuantityItems(); }  }
        public double TotalValue { get { return CalculateTotalValue(); } }


        public Warehouse()
        {
            this.Items = new List<InventoryItem>();
        }


        public Warehouse(int id, string name, string address)
        {
            this.Id = id;
            this.Name = name;
            this.Address = address;
            this.Items = new List<InventoryItem>();
        }


        public Warehouse(int id, string name, string address, List<InventoryItem> Items, byte[] avatar)
        {
            this.Id = id;
            this.Name = name;
            this.Address = address;
            this.Items = new List<InventoryItem>();
            this.Avatar = avatar;
        }
        public void AddItem(InventoryItem item)
        {
            this.Items.Add(item);
        }


        public bool RemoveItemById(int itemId)
        {
            int index = -1;
            int i = 0;
            while (i < this.Items.Count)
            {
                if (this.Items[i].ID == itemId)
                {
                    index = i;
                    break;
                }
                i = i + 1;
            }


            if (index >= 0)
            {
                this.Items.RemoveAt(index);
                return true;
            }


            return false;
        }


        public InventoryItem FindItemByProductId(int productId)
        {
            int i = 0;
            while (i < this.Items.Count)
            {
                if (this.Items[i].Product != null && this.Items[i].Product.Id == productId)
                {
                    return this.Items[i];
                }
                i = i + 1;
            }
            return null;
        }
        public InventoryItem FindItemByItemId(int ItemId)
        {
            int i = 0;
            while (i < this.Items.Count)
            {
                if (this.Items[i].Product != null && this.Items[i].ID == ItemId)
                {
                    return this.Items[i];
                }
                i = i + 1;
            }
            return null;
        }
        public int GetQuantityByProductId(int productId)
        {
            InventoryItem item = FindItemByProductId(productId);
            return item?.Quantity ?? 0;
        }
        public int SumQuantityItems()
        {
            int Res = 0;
            foreach(InventoryItem item in this.Items)
            {
                Res += item.Quantity;
            }
            return Res;
        }
        public double CalculateTotalValue()
        {
            double res = 0;
            foreach (var item in items)
                res += item.TotalPrice;
            return res;
        }

        public Warehouse Clone()
        {
            List<InventoryItem> clonedItems = new List<InventoryItem>(items);
            return new Warehouse(this.Id, this.Name, this.Address, clonedItems, this.Avatar);
        }
        public override string ToString()
        {
            return $"{Name} - {Id}";
        }
    }
}
