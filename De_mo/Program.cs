using LTHDT.FormChuongTrinh;
using LTHDT.Modal;
using LTHDT.Modal.inventory;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTHDT
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);


            PersonManager.Instance.GenerateLargeSampleDataAndSave();
            InventoryManager.Instance.GenerateLargeSampleDataAndSave();
            //InventoryManager.Instance.LoadAllFromDuLieuMau();
            //PersonManager.Instance.LoadAllFromDuLieuMau();
            Random r = new Random();
            Employee e = PersonManager.Instance.Employees[r.Next(15)];
            MessageBox.Show($"Tài khoản: {e.Username}, Mật khẩu: {e.Password}", "Cung Cấp Tài Khoản Ngẫu Nhiên Để Chạy Chương Trình", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Run(new FormDangNhap());

        }


 
    }
}
