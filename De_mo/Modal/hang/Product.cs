
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTHDT.Modal
{
    public class Product : IHasAvatar, IIdentifiable, INotifyPropertyChanged, IEquatable<Product>, ICloneable
    {
        private int id;
        private string name;
        private ProductType type;
        private double unitPrice;
        private string description;
        private CountryOfOrigin origin;
        private Unit unitProduct;
        private byte[] avatar;

        public int Id
        {
            get { return id; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(Id), "Id must be non-negative.");
                if (id != value) { id = value; OnPropertyChanged(nameof(Id)); }
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Name cannot be empty.", nameof(Name));
                if (name != value) { name = value; OnPropertyChanged(nameof(Name)); }
            }
        }

        public ProductType Type
        {
            get { return type; }
            set
            {
                if (!Enum.IsDefined(typeof(ProductType), value)) throw new ArgumentException("Invalid product type.", nameof(Type));
                if (type != value) { type = value; OnPropertyChanged(nameof(Type)); }
            }
        }

        public double UnitPrice
        {
            get { return unitPrice; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(UnitPrice), "UnitPrice cannot be negative.");
                if (Math.Abs(unitPrice - value) > double.Epsilon) { unitPrice = value; OnPropertyChanged(nameof(UnitPrice)); }
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (description != value) { description = value; OnPropertyChanged(nameof(Description)); }
            }
        }

        public CountryOfOrigin Origin
        {
            get { return origin; }
            set
            {
                if (!Enum.IsDefined(typeof(CountryOfOrigin), value)) throw new ArgumentException("Invalid origin.", nameof(Origin));
                if (origin != value) { origin = value; OnPropertyChanged(nameof(Origin)); }
            }
        }

        public Unit UnitProduct
        {
            get { return unitProduct; }
            set
            {
                if (!Enum.IsDefined(typeof(Unit), value)) throw new ArgumentException("Invalid unit.", nameof(UnitProduct));
                if (unitProduct != value) { unitProduct = value; OnPropertyChanged(nameof(UnitProduct)); }
            }
        }

        public byte[] Avatar
        {
            get { return avatar; }
            set
            {
                avatar = value;
                OnPropertyChanged(nameof(Avatar));
            }
        }

        public Product() { }

        public Product(int id, string name, double unitPrice, ProductType type, CountryOfOrigin origin, Unit unit, string description)
        {
            Id = id;
            Name = name;
            UnitPrice = unitPrice;
            Type = type;
            Description = description;
            Origin = origin;
            UnitProduct = unit;
        }

        public Product(int id, string name, double unitPrice, ProductType type, CountryOfOrigin origin, Unit unit, string description, byte[] avatar)
            : this(id, name, unitPrice, type, origin, unit, description)
        {
            Avatar = avatar;
        }

        public override string ToString()
        {
            return $"{Name} - {Id}";
        }

        public bool Equals(Product other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return Id == other.Id;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as Product);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public object Clone()
        {
            var copy = new Product(Id, Name, UnitPrice, Type, Origin, UnitProduct, Description);
            if (Avatar != null)
            {
                var avatarCopy = new byte[Avatar.Length];
                Array.Copy(Avatar, avatarCopy, Avatar.Length);
                copy.Avatar = avatarCopy;
            }
            return copy;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }

        public static Product TaoTuTemplate(int id, Product template, int? overridePriceInCents = null)
        {
            if (template == null) throw new ArgumentNullException(nameof(template));
            var p = (Product)template.Clone();
            p.Id = id;
            if (overridePriceInCents.HasValue) p.UnitPrice = overridePriceInCents.Value / 100.0;
            return p;
        }
    }
}






