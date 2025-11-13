using LTHDT.FormChuongTrinh;
using LTHDT.Modal;
using LTHDT.Modal.inventory;
using LTHDT.Modal.TRANSACTION;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace LTHDT
{
    public partial class FormTaoPhieuNhap : Form
    {
        BindingList<InventoryItem> Imitems = new BindingList<InventoryItem>();
        ImportTransaction transaction = new ImportTransaction();

        public FormTaoPhieuNhap()
        {
            InitializeComponent();
            TaoCot();
            LoadCBB();

            dataGridView1.DataBindingComplete += DataGridView1_DataBindingComplete;
            dataGridView1.DataSource = Imitems;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoGenerateColumns = false;
        }

        private void LoadCBB()
        {
            kho_cbb.DataSource = null;
            sanpham_cbb.DataSource = null;
            nhanvien_cbb.DataSource = null;
            nguonhang_cbb.DataSource = null;


            kho_cbb.DataSource = InventoryManager.Instance.Warehouses;
            sanpham_cbb.DataSource = InventoryManager.Instance.Products;
            nhanvien_cbb.DataSource = PersonManager.Instance.Employees;
            nguonhang_cbb.DataSource = PersonManager.Instance.Suppliers;
        }

        private void TaoCot()
        {
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("STT", "STT");
            dataGridView1.Columns["STT"].Width = 50;

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "ID",
                HeaderText = "Item ID",
                Width = 60
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "ProductName",
                HeaderText = "Product Name",
                Width = 150
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "ProductType",
                HeaderText = "Category",
                Width = 100
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "ProductOrigin",
                HeaderText = "Product Origin",
                Width = 100
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "ProductUnit",
                HeaderText = "Product Unit",
                Width = 100
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "ProductUnitPrice",
                HeaderText = "Unit Price",
                Width = 100
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Quantity",
                HeaderText = "Quantity",
                Width = 70
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "TotalPrice",
                HeaderText = "Total Price",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle()
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
        }

        private void DataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                    dataGridView1.Rows[i].Cells["STT"].Value = i + 1;
            }
        }

        private void them_btn_Click(object sender, EventArgs e)
        {
            Warehouse wh = kho_cbb.SelectedItem as Warehouse;
            Product item = sanpham_cbb.SelectedItem as Product;
            int soluong = (int)soluong_nud.Value;

            if (soluong == 0)
            {
                MessageBox.Show("Vui Lòng Không Để Số Lượng Bằng 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            InventoryItem Imitem = new InventoryItem(item.Id, item, soluong);
            transaction.AddTransactionItem(wh.Id, Imitem);
            Imitems.Add(Imitem); // tự động cập nhật DataGridView
        }

        private void soluong_nud_ValueChanged(object sender, EventArgs e)
        {
            Product item = sanpham_cbb.SelectedItem as Product;
            if (item != null)
            {
                CultureInfo vn = new CultureInfo("vi-VN");
                thanhtine_txt.Text = (item.UnitPrice * (double)soluong_nud.Value).ToString("N0", vn);
            }
        }

        private void huy_btn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác Nhận Hủy Phiếu Nhập!", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }

        private void taodon_btn_Click(object sender, EventArgs e)
        {
            if (Imitems.Count == 0)
            {
                MessageBox.Show("Vui Lòng Thêm Sản Phẩm Vào Giao Dịch!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            transaction.HandledBy = nhanvien_cbb.SelectedItem as Employee;
            transaction.Supplier = nguonhang_cbb.SelectedItem as Supplier;
            transaction.TimeStamp = DateTime.Now;

            transaction.Apply();
            InventoryManager.Instance.AddImportTransaction(transaction);
            InventoryManager.Instance.SaveAllToDuLieuMau();

            MessageBox.Show("Đã Tạo Phiếu Nhập Hàng Thành Công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            FormThemProducts f = new FormThemProducts();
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

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            FormThemNguonHang f = new FormThemNguonHang();
            this.Hide();
            f.FormClosed += (s, af) =>
            {
                this.Show();
                LoadCBB();
            };
            f.ShowDialog();
        }



        private void xoa_btn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            var toRemove = new BindingList<InventoryItem>();
            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                InventoryItem p = row.DataBoundItem as InventoryItem;
                if (p != null) toRemove.Add(p);
            }

            if (toRemove.Count == 0) return;

            if (MessageBox.Show($"Xóa {toRemove.Count} sản phẩm đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            foreach (InventoryItem p in toRemove)
                Imitems.Remove(p); // tự động update DataGridView
        }

        private void sanpham_cbb_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            Product item = sanpham_cbb.SelectedItem as Product;
            if (item != null)
            {
                CultureInfo vn = new CultureInfo("vi-VN");
                donvi_txt.Text = item.UnitProduct.ToString();
                giasanpham_txt.Text = item.UnitPrice.ToString("N0", vn);
                thanhtine_txt.Text = (item.UnitPrice * (double)soluong_nud.Value).ToString("N0", vn);
            }
        }
    }
}