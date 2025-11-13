using LTHDT.Modal;
using LTHDT.Modal.inventory;
using LTHDT.Modal.TRANSACTION;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTHDT.Modal
{
    internal class PersonManager : Singleton<PersonManager>, IIO
    {
        private List<Employee> employees;   
        private List<Customer> customers;
        private List<Supplier> suppliers;

        private string filepath;
        public List<Employee> Employees {  get { return employees; } set { employees = value; } }   
        public List<Customer> Customers { get { return customers; } set { customers = value; } }
        public List<Supplier> Suppliers { get { return suppliers; } set { suppliers = value; } }

        public string FilePath { get { return filepath; } set { filepath = value; } }

        public PersonManager()
        {
            employees = new List<Employee>();
            customers = new List<Customer>();
            suppliers = new List<Supplier>();
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            string file =  "Person_data_large.json";
            SetDuLieuMau(folder, file);
        }


        public void AddEmployee(Employee employee)
        {
            employees.Add(employee);
        }
        public void AddCustomer(Customer customer)
        {
            customers.Add(customer);
        }
        public void AddSupplier(Supplier supplier) 
        {
            suppliers.Add(supplier);
        }

        public Employee FindEmployeeById(int id)
        {
            foreach(Employee emp in employees)
            {
                if(emp.Id == id) return emp;
            }
            return null;
        }
        public Customer FindCustomerById(int id)
        {
            foreach (Customer ctm in Customers)
            {
                if (ctm.Id == id) return ctm;
            }
            return null;
        }
        public Supplier SupplierById(int id)
        {
            foreach (Supplier supplier in Suppliers)
            {
                if (supplier.Id == id) return supplier;
            }
            return null;
        }
        public bool SaveAll(string path)
        {
            return FileStorage.Instance.SaveToFile<PersonManager>(path, this);
        }


        public bool LoadAll(string path)
        {

            PersonManager manager = FileStorage.Instance.LoadFromFile<PersonManager>(path);
            if (manager == null) return false;
            lock (this)
            {
                if (manager.Employees != null) this.Employees = manager.Employees;


                if (manager.Customers != null) this.Customers = manager.Customers;

                if (manager.Suppliers != null) this.Suppliers = manager.Suppliers;
            }
            return true;
        }
      
        public void SaveAllToDuLieuMau()
        {
            SaveAll(this.FilePath);
        }
        public void LoadAllFromDuLieuMau()
        {
            LoadAll(this.FilePath);
        }
        public void SetDuLieuMau(string folder, string file)
        {
            this.FilePath = Path.Combine(folder, file);
        }
        public void GenerateLargeSampleDataAndSave(int employeeCount = 50, int supplierCount = 50, int customerCount = 500)
        {
            Random rnd = new Random(123456);

            Employees.Clear();
            Customers.Clear();
            Suppliers.Clear();

            string[] vietnameseHoes = { "Nguyễn", "Trần", "Lê", "Phạm", "Hoàng", "Phan", "Vũ", "Đặng", "Bùi", "Đỗ", "Lý", "Đinh", "Mai", "Tạ", "Hồ" };
            string[] vietnameseMiddles = { "Thị", "Văn", "Hồng", "Minh", "Anh", "Quang", "Thu", "Gia", "Hoài", "Khánh", "Trường", "Bảo", "Ngọc", "Đức", "Tuấn" };
            string[] vietnameseNames = { "Huy", "Tuấn", "Linh", "Trang", "Nhung", "Anh", "Hà", "Vy", "Nam", "Bảo", "Quang", "Hải", "Thảo", "Thiện", "Lan", "Hương", "Kiên" };

            string[] cities = { "Hà Nội", "TP. Hồ Chí Minh", "Đà Nẵng", "Hải Phòng", "Cần Thơ", "Nha Trang", "Huế", "Vinh", "Buôn Ma Thuột", "Quy Nhơn", "Long Xuyên", "Phan Thiết", "Thái Nguyên" };
            string[] streets = { "Nguyễn Trãi", "Lê Lợi", "Trần Phú", "Phan Đình Phùng", "Điện Biên Phủ", "Hai Bà Trưng", "Trần Hưng Đạo", "Hoàng Diệu", "Bạch Đằng", "Hùng Vương", "Lý Thường Kiệt" };

            EmployeePosition[] positions = (EmployeePosition[])Enum.GetValues(typeof(EmployeePosition));
            Genders[] genders = (Genders[])Enum.GetValues(typeof(Genders));
            BehaviorTag[] behaviors = (BehaviorTag[])Enum.GetValues(typeof(BehaviorTag));

            for (int e = 1; e <= employeeCount; e++)
            {
                string fullName = $"{vietnameseHoes[rnd.Next(vietnameseHoes.Length)]} " +
                                  $"{vietnameseMiddles[rnd.Next(vietnameseMiddles.Length)]} " +
                                  $"{vietnameseNames[rnd.Next(vietnameseNames.Length)]}";

                DateTime dob = DateTime.Now.AddYears(-20 - rnd.Next(15)).AddDays(rnd.Next(365));
                Genders gender = genders[rnd.Next(genders.Length)];
                string address = $"{rnd.Next(1, 300)} {streets[rnd.Next(streets.Length)]}, {cities[rnd.Next(cities.Length)]}";
                string phone = $"0{rnd.Next(3, 10)}{rnd.Next(10000000, 99999999)}";
                string employeeCode = $"EMP{e:000}";
                EmployeePosition position = positions[rnd.Next(positions.Length)];
                double salary = 7000000 + rnd.Next(0, 15000000);
                string username = $"nv{rnd.Next(1000, 9999)}";
                string password = $"pass{rnd.Next(1000, 9999)}";
                string email = $"nv{rnd.Next(1000, 9999)}@company.vn";

                Employees.Add(new Employee(
                    e,
                    fullName,
                    dob,
                    gender,
                    address,
                    phone,
                    employeeCode,
                    position,
                    salary,
                    username,
                    password,
                    email
                ));
            }

            string[] supplierPrefixes = { "Công ty TNHH", "Công ty CP", "Công ty Tư nhân", "Doanh nghiệp", "Cơ sở" };
            string[] supplierNames = { "Minh An", "Hòa Bình", "Thanh Hương", "Đại Phát", "An Phát", "Thiên Long", "Kim Ngân", "Phú Quý", "Vĩnh Phát", "Ngọc Anh" };

            for (int s = 1; s <= supplierCount; s++)
            {
                string name = $"{supplierPrefixes[rnd.Next(supplierPrefixes.Length)]} {supplierNames[rnd.Next(supplierNames.Length)]} #{s}";
                DateTime established = DateTime.Now.AddYears(-rnd.Next(1, 20));
                Genders gender = genders[rnd.Next(genders.Length)];
                string address = $"{rnd.Next(1, 500)} {streets[rnd.Next(streets.Length)]}, {cities[rnd.Next(cities.Length)]}";
                string phone = $"0{rnd.Next(2, 9)}{rnd.Next(10000000, 99999999)}";
                string supplierCode = $"SUP{s:000}";
                int reliability = rnd.Next(50, 100);
                DateTime lastDelivery = DateTime.Now.AddDays(-rnd.Next(1, 365));

                Suppliers.Add(new Supplier(s, name, established, gender, address, phone, supplierCode, reliability, lastDelivery));
            }

            for (int c = 1; c <= customerCount; c++)
            {
                string fullName = $"{vietnameseHoes[rnd.Next(vietnameseHoes.Length)]} " +
                                  $"{vietnameseMiddles[rnd.Next(vietnameseMiddles.Length)]} " +
                                  $"{vietnameseNames[rnd.Next(vietnameseNames.Length)]}";

                DateTime dob = DateTime.Now.AddYears(-18 - rnd.Next(40)).AddDays(rnd.Next(365));
                Genders gender = genders[rnd.Next(genders.Length)];
                string address = $"{rnd.Next(1, 500)} {streets[rnd.Next(streets.Length)]}, {cities[rnd.Next(cities.Length)]}";
                string phone = $"0{rnd.Next(3, 10)}{rnd.Next(10000000, 99999999)}";
                string customerCode = $"CUST{c:000}";
                int loyaltyScore = rnd.Next(0, 500);
                BehaviorTag behavior = behaviors[rnd.Next(behaviors.Length)];

                Customers.Add(new Customer(c, fullName, dob, gender, address, phone, customerCode, loyaltyScore, behavior));
            }

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(folder);
            string filePath = Path.Combine(folder, "Person_data_large.json");
            bool ok = SaveAll(filePath);

            MessageBox.Show(
                $"Hoàn tất tạo dữ liệu mẫu cực đa dạng.\nEmployees: {Employees.Count}\nCustomers: {Customers.Count}\nSuppliers: {Suppliers.Count}\nFile saved: {filePath}\nSave OK: {ok}",
                "Generate Sample",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

    }
}
