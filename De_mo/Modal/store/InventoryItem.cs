using LTHDT.Modal;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTHDT.Modal.inventory
{
    [JsonObject(MemberSerialization.OptOut)]
    public class InventoryItem : IEquatable<InventoryItem>, ICloneable
    {
        private int id;
        private Product product;
        private int quantity;

        public int ID
        {
            get { return this.id; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(ID), "ID must be non-negative.");
                this.id = value;
            }
        }

        public Product Product
        {
            get { return this.product; }
            set
            {
                if (value == null) throw new ArgumentNullException(nameof(Product));
                this.product = value;
            }
        }

        [JsonProperty]
        public int Quantity
        {
            get { return this.quantity; }
            set { this.quantity = value; }
        }
        public double TotalPrice
        {
            get
            {
                if (this.product == null) return 0;
                return this.product.UnitPrice * this.quantity;
            }
        }

        public string ProductName { get { return this.Product?.Name ?? ""; } }
        public ProductType ProductType { get { return this.Product?.Type ?? default; } }
        public double ProductUnitPrice { get { return this.Product?.UnitPrice ?? 0; } }
        public CountryOfOrigin ProductOrigin { get { return this.Product?.Origin ?? default; } }
        public Unit ProductUnit { get { return this.Product?.UnitProduct ?? default; } }
        public string ProductDescription { get { return this.Product?.Description ?? ""; } }

        public InventoryItem() { }

        public InventoryItem(int id, Product product, int quantity)
        {
            if (id < 0) throw new ArgumentOutOfRangeException(nameof(id));
            if (product == null) throw new ArgumentNullException(nameof(product));
            if (quantity < 0) throw new ArgumentOutOfRangeException(nameof(quantity));

            this.id = id;
            this.product = product;
            this.quantity = quantity;
        }

        public void IncreaseQuantity(int amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
            this.Quantity += amount;
        }

        public void DecreaseQuantity(int amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
            if (amount > this.Quantity) throw new InvalidOperationException("Cannot decrease more than current quantity.");
            this.Quantity -= amount;
        }

        public void SetQuantity(int newQuantity)
        {
            if (newQuantity < 0) throw new ArgumentOutOfRangeException(nameof(newQuantity));
            this.Quantity = newQuantity;
        }

        public override string ToString()
        {
            return this.Product?.ToString() ?? string.Empty;
        }

        public string ToCsv()
        {
            string name = this.ProductName.Replace("\"", "\"\"");
            return string.Format("{0},\"{1}\",{2},{3:0.##}", this.ID, name, this.Quantity, this.TotalPrice);
        }

        public override bool Equals(object obj)
        {
            InventoryItem other = obj as InventoryItem;
            return Equals(other);
        }

        public bool Equals(InventoryItem other)
        {
            if (other == null) return false;
            return this.ID == other.ID;
        }

        public override int GetHashCode()
        {
            return this.ID.GetHashCode();
        }

        public object Clone()
        {
            Product clonedProduct = this.Product; // shallow copy
            return new InventoryItem(this.ID, clonedProduct, this.Quantity);
        }
    }
}
