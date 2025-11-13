using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTHDT.Modal
{
    public class Customer : Person
    {
        private string customerCode;
        private int loyaltyScore;
        private BehaviorTag behavior;

        public string CustomerCode
        {
            get { return customerCode; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Customer code cannot be empty.", nameof(CustomerCode));
                customerCode = value;
            }
        }

        public int LoyaltyScore
        {
            get { return loyaltyScore; }
            set { loyaltyScore = value < 0 ? 0 : value; }
        }

        public BehaviorTag Behavior
        {
            get { return behavior; }
            set { behavior = value; }
        }

        public Customer() { }

        public Customer(int id, string name, DateTime birth, Genders gender, string address, string phone)
            : base(id, name, birth, gender, address, phone) { }

        public Customer(int id, string name, DateTime birth, Genders gender, string address, string phone, string customerCode)
            : this(id, name, birth, gender, address, phone)
        {
            this.CustomerCode = customerCode;
        }

        public Customer(int id, string name, DateTime birth, Genders gender, string address, string phone,
                        string customerCode, int loyaltyScore, BehaviorTag behavior)
            : this(id, name, birth, gender, address, phone, customerCode)
        {
            this.LoyaltyScore = loyaltyScore;
            this.Behavior = behavior;
        }

        public bool IsLoyal() => LoyaltyScore >= 100;

        public override string ToString()
        {
            return $"{CustomerCode} - {Name} (Loyalty: {LoyaltyScore}, Behavior: {Behavior})";
        }
    }
}
