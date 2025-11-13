using LTHDT.Modal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace LTHDT.FormChuongTrinh
{
    public partial class FormProducts : Form
    {
        private List<Product> products = new List<Product>();   
        public FormProducts()
        {
            InitializeComponent();
            dataGridView1.DataBindingComplete += DataGridView1_DataBindingComplete;
            TaoCot();
            LoadDuLieuTuKho();
        }

        private void TaoCot()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("STT", "STT");
            dataGridView1.Columns["STT"].Width = 50;

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 50
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Name",
                HeaderText = "Product Name",
                Width = 180
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Type",
                HeaderText = "Category",
                Width = 120
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "UnitPrice",
                HeaderText = "Price (VND)",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle() { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Origin",
                HeaderText = "Origin",
                Width = 90
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "UnitProduct",
                HeaderText = "Unit",
                Width = 70
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Description",
                HeaderText = "Description",
                Width = 250
            });

        }
        private void LoadDuLieuTuKho()
        {
            products.Clear();
            products = new List<Product>(InventoryManager.Instance.Products);
            LoadDanhSach();
        }
        private void LoadDanhSach()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = products;
        }
        public void STT()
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

        private void TimKiem_btn_Click(object sender, EventArgs e)
        {
            string namecheck = Name_txt.Text.Trim().ToLower();
            int idcheck = 0;
            double pricefromcheck = 0;
            double pricetocheck = 0;
            ProductType typecheck = ProductType.Others;


            if (Id_ckb.Checked)
            {
                if (!ParseManager.Instance.IntParse(ref idcheck, Id_txt.Text))
                {
                    MessageBox.Show("ID không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }


            if (Type_ckb.Checked)
            {
                if (!ParseManager.Instance.EnumParse<ProductType>(ref typecheck, Type_cbb.Text))
                {
                    MessageBox.Show("Loại sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (Price_ckb.Checked)
            {
                if (!ParseManager.Instance.DoubleParse(ref pricefromcheck, Pricefrom_txt.Text) || !ParseManager.Instance.DoubleParse(ref pricetocheck, Priceto_txt.Text))
                {
                    MessageBox.Show("Khoảng giá không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }


            List<Product> result = new List<Product>();

            foreach (Product p in products)
            {
                bool match = true;

                if (Name_ckb.Checked && !p.Name.ToLower().Contains(namecheck))
                    match = false;

                if (Id_ckb.Checked && p.Id != idcheck)
                    match = false;

                if (Type_ckb.Checked && p.Type != typecheck)
                    match = false;

                if (Price_ckb.Checked && (p.UnitPrice <= pricefromcheck || p.UnitPrice >= pricetocheck))
                    match = false;

                if (match)
                    result.Add(p);
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = result;
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void them_btn_Click(object sender, EventArgs e)
        {
            FormThemProducts f = new FormThemProducts();

            this.Hide();
            f.FormClosed += (s, arg) => { 
                this.Show();
                LoadDuLieuTuKho();
            };
            f.ShowDialog();

        }

        private void xoa_btn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

  
            List<Product> toRemove = new List<Product>();
            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                Product p = row.DataBoundItem as Product;
                if (p != null) toRemove.Add(p);
            }

            if (toRemove.Count == 0) return;
            DialogResult r = MessageBox.Show($"Xóa {toRemove.Count} sản phẩm đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;


            foreach (Product p in toRemove)
            {

                products.Remove(p);

            }


            dataGridView1.DataSource = null;
            dataGridView1.DataSource = products;
        }

        private void xem_btn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng để tiếp tục.");
                return;
            }
            else if (dataGridView1.SelectedRows.Count > 1)
            {
                MessageBox.Show("Vui lòng chỉ chọn một dòng để tiếp tục!");
                return;
            }

            int rowIndex = dataGridView1.CurrentRow.Index;

            Product p = products[rowIndex];

            FormXemProducts f = new FormXemProducts(p);
            this.Hide();
            f.FormClosed += (s, arg) => {
                this.Show();
                LoadDanhSach();
            };
            f.ShowDialog();
         
        }

        private void reset_btn_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void toolStripDropDownButton1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
               "Đã Lưu Dữ Liệu Vào Kho Lưu Trữ!",
               "Save Data",
               MessageBoxButtons.OK,
               MessageBoxIcon.Information
           );
            InventoryManager.Instance.Products = products;
            InventoryManager.Instance.SaveAllToDuLieuMau();
            
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
              "Đã Tải Lại Dữ Liệu Ban Đầu!",
              "BackUp Data",
              MessageBoxButtons.OK,
              MessageBoxIcon.Information
             );
            LoadDuLieuTuKho();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Xác Nhận Thoát?", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question );
            if (res == DialogResult.No) return;

            this.Close();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            SkibidaSigmaRizzOhioLilYoungDaBoi f = new SkibidaSigmaRizzOhioLilYoungDaBoi();
            this.Hide();
            f.FormClosed += (s, eg) =>
            {
                this.Show();
            };
            f.ShowDialog();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            FormThongKeProducts f = new FormThongKeProducts(products);
            this.Hide();
            f.FormClosed += (s, a) =>
            {
                this.Show();
            };
            f.ShowDialog();
        }
    }
}
