using LTHDT.Modal;
using LTHDT.Modal.inventory;
using LTHDT.Modal.TRANSACTION;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace LTHDT
{
    public partial class FormTaoPhieuXuat : Form
    {
        BindingList<InventoryItem> Imitems = new BindingList<InventoryItem>();
        ExportTransaction transaction = new ExportTransaction();

        public FormTaoPhieuXuat()
        {
            InitializeComponent();

            dataGridView1.DataBindingComplete += DataGridView1_DataBindingComplete;

            TaoCot();
            LoadCBB();


            dataGridView1.DataSource = Imitems;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoGenerateColumns = false;

        }


        private void LoadCBB()
        {

            kho_cbb.DataSource = null;
            nhanvien_cbb.DataSource = null;
            nguonhang_cbb.DataSource = null;


            kho_cbb.DataSource = InventoryManager.Instance.Warehouses;
            nhanvien_cbb.DataSource = PersonManager.Instance.Employees;
            nguonhang_cbb.DataSource = PersonManager.Instance.Customers;
        }
        private void TaoCot()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("STT", "STT");
            dataGridView1.Columns["STT"].Width = 50;

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn() { DataPropertyName = "ID", HeaderText = "Item ID", Width = 60 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn() { DataPropertyName = "ProductName", HeaderText = "Product Name", Width = 150 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn() { DataPropertyName = "ProductType", HeaderText = "Category", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn() { DataPropertyName = "ProductOrigin", HeaderText = "Product Origin", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn() { DataPropertyName = "ProductUnit", HeaderText = "Product Unit", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn() { DataPropertyName = "ProductUnitPrice", HeaderText = "Unit Price", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn() { DataPropertyName = "Quantity", HeaderText = "Quantity", Width = 70 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "TotalPrice",
                HeaderText = "Total Price",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle() { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

  
        private void STT()
        {
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                    dataGridView1.Rows[i].Cells["STT"].Value = i + 1;
            }
        }

        private void DataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            STT();
        }

        private void kho_cbb_SelectedIndexChanged(object sender, EventArgs e)
        {
            Warehouse wh = kho_cbb.SelectedItem as Warehouse;
            if (wh != null)
                sanpham_cbb.DataSource = wh.Items;
        }

        private void sanpham_cbb_SelectedIndexChanged(object sender, EventArgs e)
        {
            InventoryItem item = sanpham_cbb.SelectedItem as InventoryItem;
            if (item != null)
            {
                soluong_nud.Maximum = item.Quantity;
                CultureInfo vn = new CultureInfo("vi-VN");

                donvi_txt.Text = item.ProductUnit.ToString();
                giasanpham_txt.Text = item.ProductUnitPrice.ToString("N0", vn);
                thanhtine_txt.Text = (item.ProductUnitPrice * (double)soluong_nud.Value).ToString("N0", vn);
            }
        }

        private void soluong_nud_ValueChanged(object sender, EventArgs e)
        {
            InventoryItem item = sanpham_cbb.SelectedItem as InventoryItem;
            if (item != null)
            {
                CultureInfo vn = new CultureInfo("vi-VN");
                thanhtine_txt.Text = (item.ProductUnitPrice * (double)soluong_nud.Value).ToString("N0", vn);
            }
        }

        private void them_btn_Click(object sender, EventArgs e)
        {
            Warehouse wh = kho_cbb.SelectedItem as Warehouse;
            InventoryItem item = sanpham_cbb.SelectedItem as InventoryItem;
            int soluong = (int)soluong_nud.Value;

            if (item == null || soluong == 0)
            {
                MessageBox.Show("Vui Lòng chọn sản phẩm và số lượng khác 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            InventoryItem Imitem = new InventoryItem(item.ID, item.Product, soluong);
            transaction.AddTransactionItem(wh.Id, Imitem);
            Imitems.Add(Imitem);

        }

        private void xoa_btn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            List<InventoryItem> toRemove = new List<InventoryItem>();
            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                InventoryItem p = row.DataBoundItem as InventoryItem;
                if (p != null) toRemove.Add(p);
            }

            if (toRemove.Count == 0) return;

            DialogResult r = MessageBox.Show($"Xóa {toRemove.Count} sản phẩm đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            foreach (InventoryItem p in toRemove)
                Imitems.Remove(p);

        }

        private void taodon_btn_Click(object sender, EventArgs e)
        {
            if (Imitems.Count == 0)
            {
                MessageBox.Show("Vui Lòng Thêm Sản Phẩm Vào Giao Dịch!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Employee handle = nhanvien_cbb.SelectedItem as Employee;
            Customer khachhang = nguonhang_cbb.SelectedItem as Customer;

            transaction.HandledBy = handle;
            transaction.Customer = khachhang;
            transaction.TimeStamp = DateTime.Now;

            transaction.Apply();
            InventoryManager.Instance.AddExportTransasction(transaction);
            InventoryManager.Instance.SaveAllToDuLieuMau();

            MessageBox.Show("Đã Tạo Phiếu Xuất Hàng Thành Công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void huy_btn_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show($"Xác Nhận Hủy Phiếu Xuất!", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;
            this.Close();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            FormTaoKho f = new FormTaoKho();
            this.Hide();
            f.FormClosed += (s, af) =>
            {
                this.Show();
                LoadCBB();
            };
            f.ShowDialog();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            FormDangKy f = new FormDangKy();
            this.Hide();
            f.FormClosed += (s, af) =>
            {
                this.Show();
                LoadCBB();
            };
            f.ShowDialog();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            FormThemKhachHang f = new FormThemKhachHang();
            this.Hide();
            f.FormClosed += (s, af) =>
            {
                this.Show();
                LoadCBB();
            };
            f.ShowDialog();
        }
    }
}