using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTHDT.Modal
{
   
    public abstract class Person : IHasAvatar, IIdentifiable
    {

        private int id;
        private string name;
        private DateTime birth;
        private Genders gender;
        private string address;
        private string phone;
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

        public DateTime Birth
        {
            get { return birth; }
            set
            {
                if (value > DateTime.Now) throw new ArgumentException("Birth date cannot be in the future.");
                birth = value;
            }
        }

        public Genders Gender
        {
            get { return gender; }
            set { gender = value; }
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

        public string Phone
        {
            get { return phone; }
            set { phone = value; }
        }

        public byte[] Avatar
        {
            get { return avatar; }
            set { avatar = value; }
        }

        public int Age
        {
            get
            {
                int age = DateTime.Now.Year - Birth.Year;
                if (DateTime.Now.DayOfYear < Birth.DayOfYear) age--;
                return age;
            }
        }



        public Person() { }


        public Person(int id, string name, DateTime age, Genders gender, string address, string phone)
        {
            this.Id = id;
            this.Name = name;
            this.Birth = age;
            this.Gender = gender;
            this.Address = address;
            this.Phone = phone;
        }


        public override string ToString()
        {
            return string.Format("{0} - {1}", this.Id, this.Name);
        }
    }
}
