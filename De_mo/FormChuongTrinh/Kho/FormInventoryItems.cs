using LTHDT.FormChuongTrinh;
using LTHDT.Modal;
using LTHDT.Modal.inventory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTHDT
{
    public partial class FormInventoryItems : Form
    {
        private List<InventoryItem> items = new List<InventoryItem>();
        private string WareHouseName;
        public FormInventoryItems(string warehousename, List<InventoryItem> WInventoryitems)
        {
            InitializeComponent();
            dataGridView1.DataBindingComplete += DataGridView1_DataBindingComplete;
            TaoCot();
            items = WInventoryitems;
            WareHouseName = warehousename;  
            LoadDanhSach();
        }

        private void TaoCot()
        {

            dataGridView1.AutoGenerateColumns = false;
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

        private void LoadDanhSach()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = items;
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


   


        private void them_btn_Click_1(object sender, EventArgs e)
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

            InventoryItem p = items[rowIndex];

            FormInventoryItemInfo f = new FormInventoryItemInfo(p);
            this.Hide();
            f.FormClosed += (s, arg) => {
                this.Show();
                LoadDanhSach();
            };
            f.ShowDialog();
        }

        private void TimKiem_btn_Click_1(object sender, EventArgs e)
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


            List<InventoryItem> result = new List<InventoryItem>();

            foreach (InventoryItem p in items)
            {
                bool match = true;

                if (Name_ckb.Checked && !p.ProductName.ToLower().Contains(namecheck))
                    match = false;

                if (Id_ckb.Checked && p.ID != idcheck)
                    match = false;

                if (Type_ckb.Checked && p.ProductType != typecheck)
                    match = false;

                if (Price_ckb.Checked && (p.TotalPrice <= pricefromcheck || p.TotalPrice >= pricetocheck))
                    match = false;

                if (match)
                    result.Add(p);
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = result;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {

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

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            FormThongKeWarehouseY2K f = new FormThongKeWarehouseY2K(WareHouseName, items);

            this.Hide();
            f.FormClosed += (s, a) =>
            {
                this.Show();
            };
            f.ShowDialog();
        }
    }
}

