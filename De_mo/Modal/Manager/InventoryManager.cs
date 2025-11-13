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
    public class InventoryManager : Singleton<InventoryManager>, IIO
    {
        private List<Warehouse> warehouse;
        private List<Product> products;
        private List<ImportTransaction> importTransactions;
        private List<ExportTransaction> exportTransactions;

        private string filepath;
        public List<Warehouse> Warehouses { get { return warehouse; } set { warehouse = value; } }
        public List<Product> Products { get { return products; } set { products = value; } }
        public List<ImportTransaction> ImportTransactions { get { return importTransactions; } set { importTransactions = value; } }
        public List<ExportTransaction> ExportTransactions { get { return exportTransactions; } set { exportTransactions = value; } }

        public string FilePath {  get {  return filepath; } set { filepath = value; } }

        public InventoryManager()
        {
            this.Warehouses = new List<Warehouse>();
            this.Products = new List<Product>();
            this.ImportTransactions = new List<ImportTransaction>();
            this.ExportTransactions = new List<ExportTransaction>();
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            string file = "inventory_data_ultra.json";
            SetDuLieuMau(folder, file);
        }


        public void AddWarehouse(Warehouse wh)
        {
            this.Warehouses.Add(wh);
        }


        public void AddProduct(Product p)
        {
            this.Products.Add(p);
        }

        public void AddImportTransaction(ImportTransaction importTransaction)
        {
            ImportTransactions.Add(importTransaction);
        }
        public void AddExportTransasction(ExportTransaction exportTransaction)
        {
            exportTransactions.Add(exportTransaction);
        }


        public Warehouse FindWarehouseById(int id)
        {
            int i = 0;
            while (i < this.Warehouses.Count)
            {
                if (this.Warehouses[i].Id == id)
                {
                    return this.Warehouses[i];
                }
                i = i + 1;
            }
            return null;
        }


        public Product FindProductById(int id)
        {
            int i = 0;
            while (i < this.Products.Count)
            {
                if (this.Products[i].Id == id)
                {
                    return this.Products[i];
                }
                i = i + 1;
            }
            return null;
        }







        public bool SaveAll(string path)
        {
            return FileStorage.Instance.SaveToFile<InventoryManager>(path, this);
        }


        public bool LoadAll(string path)
        {

            InventoryManager manager = FileStorage.Instance.LoadFromFile<InventoryManager>(path);
            if(manager == null) return false;
            lock (this)
            {

                if (manager.Warehouses != null) this.Warehouses = manager.Warehouses;


                if (manager.Products != null) this.Products = manager.Products;
                
                if (manager.ImportTransactions != null) this.ImportTransactions = manager.ImportTransactions;

                if (manager.ExportTransactions != null) this.ExportTransactions = manager.ExportTransactions;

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
        public void GenerateLargeSampleDataAndSave(int productCount = 400, int warehouseCount = 50, int importsPerWarehouse = 20, int exportsCount = 20)
        {
            Random rnd = new Random(987654);

            InventoryManager.Instance.Warehouses.Clear();
            InventoryManager.Instance.Products.Clear();
            InventoryManager.Instance.ImportTransactions.Clear();
            InventoryManager.Instance.ExportTransactions.Clear();

            string[] prefixes = { "Bánh", "Sữa", "Nước", "Kẹo", "Trà", "Cà phê", "Snack", "Bia", "Đồ uống", "Phụ kiện", "Dụng cụ", "Gia vị", "Hạt", "Thảo mộc" };
            string[] adjectives = { "Ngon", "Thơm", "Đặc biệt", "Cao cấp", "Tiêu chuẩn", "Siêu", "Mini", "Max", "Premium", "Organic", "Ngọt", "Mát", "Đậm đà", "Tươi" };
            string[] flavors = { "Vani", "Socola", "Dâu", "Matcha", "Chanh", "Sữa", "Cà phê", "Hạnh nhân", "Dừa", "Táo", "Cam" };
            string[] types = { "Hộp", "Gói", "Chai", "Lon", "Set", "Combo", "Túi" };

            ProductType[] productTypes = (ProductType[])Enum.GetValues(typeof(ProductType));
            CountryOfOrigin[] origins = (CountryOfOrigin[])Enum.GetValues(typeof(CountryOfOrigin));
            Unit[] units = (Unit[])Enum.GetValues(typeof(Unit));


            for (int i = 1; i <= productCount; i++)
            {
                string name = $"{prefixes[rnd.Next(prefixes.Length)]} {adjectives[rnd.Next(adjectives.Length)]} {flavors[rnd.Next(flavors.Length)]} {types[rnd.Next(types.Length)]} #{i}";
                double price = Math.Round(500 + rnd.NextDouble() * 1000000, 0); 
                ProductType type = productTypes[rnd.Next(productTypes.Length)];
                CountryOfOrigin origin = origins[rnd.Next(origins.Length)];
                Unit unit = units[rnd.Next(units.Length)];

                string description = $"Sản phẩm {name} chất lượng cao, được sản xuất từ {origin}, phù hợp cho mọi nhu cầu. Hương vị {flavors[rnd.Next(flavors.Length)]}, dạng {types[rnd.Next(types.Length)]}, dùng tiện lợi và đảm bảo an toàn thực phẩm.";

                Product p = new Product(i, name, price, type, origin, unit, description);
                InventoryManager.Instance.AddProduct(p);
            }

            string[] cities = { "Hà Nội", "TP. HCM", "Đà Nẵng", "Hải Phòng", "Cần Thơ", "Nha Trang", "Huế", "Vũng Tàu", "Bắc Ninh", "Bình Dương" };
            string[] districts = { "Quận 1", "Quận 3", "Quận 5", "Quận 10", "Huyện Thanh Trì", "Huyện Hoài Đức", "Huyện Nhà Bè", "Huyện Bình Chánh" };
            string[] streets = { "Nguyễn Trãi", "Lê Lợi", "Trần Phú", "Hai Bà Trưng", "Điện Biên Phủ", "Bạch Đằng", "Hoàng Diệu", "Cách Mạng Tháng 8", "Phan Đình Phùng" };

            for (int w = 1; w <= warehouseCount; w++)
            {
                string address = $"{rnd.Next(1, 999)} {streets[rnd.Next(streets.Length)]}, {districts[rnd.Next(districts.Length)]}, {cities[rnd.Next(cities.Length)]}";
                Warehouse wh = new Warehouse(1000 + w, $"Kho Siêu Đa Dạng {w:00}", address);
                InventoryManager.Instance.AddWarehouse(wh);
            }

            int txnIdCounter = 10000;
            int inventoryItemIdCounter = 1;
            List<Product> productPool = InventoryManager.Instance.Products;

            foreach (Warehouse wh in InventoryManager.Instance.Warehouses)
            {
                for (int k = 0; k < importsPerWarehouse; k++)
                {
                    Employee emp = PersonManager.Instance.Employees[rnd.Next(PersonManager.Instance.Employees.Count)];
                    Supplier sup = PersonManager.Instance.Suppliers[rnd.Next(PersonManager.Instance.Suppliers.Count)];

                    ImportTransaction importTxn = new ImportTransaction(
                        txnIdCounter++,
                        DateTime.Now.AddDays(-rnd.Next(0, 365)).AddMinutes(-rnd.Next(0, 1440)),
                        emp, sup
                    );

                    int itemsCount = 1 + rnd.Next(6, 12); 
                    HashSet<int> usedProductIds = new HashSet<int>();

                    for (int it = 0; it < itemsCount; it++)
                    {
                        Product p = productPool[rnd.Next(productPool.Count)];
                        if (usedProductIds.Contains(p.Id)) continue;
                        usedProductIds.Add(p.Id);

                        int qty = 5 + rnd.Next(995); 
                        InventoryItem item = new InventoryItem(inventoryItemIdCounter++, p, qty);
                        importTxn.AddTransactionItem(wh.Id, item);
                    }

                    importTxn.Apply();
                    InventoryManager.Instance.ImportTransactions.Add(importTxn);
                }
            }


            for (int ex = 0; ex < exportsCount; ex++)
            {
                Employee emp = PersonManager.Instance.Employees[rnd.Next(PersonManager.Instance.Employees.Count)];
                Customer cust = PersonManager.Instance.Customers[rnd.Next(PersonManager.Instance.Customers.Count)];

                ExportTransaction exportTxn = new ExportTransaction(
                    txnIdCounter++,
                    DateTime.Now.AddDays(-rnd.Next(0, 180)).AddMinutes(-rnd.Next(0, 1440)),
                    emp, cust
                );

                int itemsCount = 1 + rnd.Next(5, 10); 
                HashSet<int> used = new HashSet<int>();

                for (int it = 0; it < itemsCount; it++)
                {
                    Product p = productPool[rnd.Next(productPool.Count)];
                    if (used.Contains(p.Id)) continue;
                    used.Add(p.Id);

                    Warehouse chosen = null;
                    InventoryItem found = null;
                    List<Warehouse> whList = InventoryManager.Instance.Warehouses.OrderBy(x => rnd.Next()).ToList();

                    foreach (Warehouse wh in whList)
                    {
                        InventoryItem existing = wh.FindItemByProductId(p.Id);
                        if (existing != null && existing.Quantity > 0)
                        {
                            chosen = wh;
                            found = existing;
                            break;
                        }
                    }

                    if (found == null) continue;
                    int maxTake = Math.Min(found.Quantity, 300);
                    if (maxTake <= 0) continue;

                    int qty = 1 + rnd.Next(Math.Min(50, maxTake));
                    InventoryItem item = new InventoryItem(inventoryItemIdCounter++, p, qty);
                    exportTxn.AddTransactionItem(chosen.Id, item);
                }

                exportTxn.Apply();
                InventoryManager.Instance.ExportTransactions.Add(exportTxn);
            }

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(folder);
            string filePath = Path.Combine(folder, "inventory_data_ultra.json");
            bool ok = InventoryManager.Instance.SaveAll(filePath);

            MessageBox.Show(
                $"🔥 Hoàn tất tạo dữ liệu SIÊU ĐA DẠNG.\n" +
                $"Products: {InventoryManager.Instance.Products.Count}\n" +
                $"Warehouses: {InventoryManager.Instance.Warehouses.Count}\n" +
                $"Transactions: {InventoryManager.Instance.ImportTransactions.Count + InventoryManager.Instance.ExportTransactions.Count}\n" +
                $"File saved: {filePath}\n" +
                $"Save OK: {ok}",
                "Generate Sample",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
