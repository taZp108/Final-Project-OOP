using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTHDT.Modal
{
    public class Supplier : Person
    {
        private string supplierCode;
        private int reliabilityScore;
        private DateTime lastDeliveryDate;

        public string SupplierCode
        {
            get { return supplierCode; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Supplier code cannot be empty.", nameof(SupplierCode));
                supplierCode = value;
            }
        }

        public int ReliabilityScore
        {
            get { return reliabilityScore; }
            set { reliabilityScore = value < 0 ? 0 : value; }
        }

        public DateTime LastDeliveryDate
        {
            get { return lastDeliveryDate; }
            set
            {
                if (value > DateTime.Now)
                    throw new ArgumentException("Last delivery date cannot be in the future.");
                lastDeliveryDate = value;
            }
        }

        public Supplier() { }

        public Supplier(int id, string name, DateTime birth, Genders gender, string address, string phone)
            : base(id, name, birth, gender, address, phone) { }

        public Supplier(int id, string name, DateTime birth, Genders gender, string address, string phone, string supplierCode)
            : this(id, name, birth, gender, address, phone)
        {
            this.SupplierCode = supplierCode;
        }

        public Supplier(int id, string name, DateTime birth, Genders gender, string address, string phone,
                        string supplierCode, int reliabilityScore, DateTime lastDeliveryDate)
            : this(id, name, birth, gender, address, phone, supplierCode)
        {
            this.ReliabilityScore = reliabilityScore;
            this.LastDeliveryDate = lastDeliveryDate;
        }

        public bool IsReliable() => ReliabilityScore >= 80;

        public override string ToString()
        {
            return $"{SupplierCode} - {Name} (Reliability: {ReliabilityScore}, LastDelivery: {LastDeliveryDate:yyyy-MM-dd})";
        }
    }
}
