using LTHDT.Modal.inventory;
using LTHDT.Modal.TRANSACTION;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTHDT
{
    public partial class FormInfoTransaction : Form
    {
        private List<InventoryItem> items;
        public FormInfoTransaction(List<InventoryItem> items)
        {
            InitializeComponent();
            this.items = items;
            TaoCot();
            STT();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = items;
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

            //dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            //{
            //    DataPropertyName = "ProductType",
            //    HeaderText = "Category",
            //    Width = 100
            //});

            //dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            //{
            //    DataPropertyName = "ProductOrigin",
            //    HeaderText = "Product Origin",
            //    Width = 100
            //});

            //dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            //{
            //    DataPropertyName = "ProductUnit",
            //    HeaderText = "Product Unit",
            //    Width = 100
            //});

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
        public void STT()
        {
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                dataGridView1.Rows[i].Cells["STT"].Value = i + 1;
            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = dataGridView1.CurrentRow.Index;

            InventoryItem p = items[rowIndex];
            CultureInfo vn = new CultureInfo("vi-VN");

            id_txt.Text = p.ID.ToString();
            name_txt.Text = p.ProductName.ToString();
            giatien_txt.Text = p.ProductUnitPrice.ToString("N0", vn);
            thanhtien_txt.Text = p.TotalPrice.ToString("N0", vn);
            soluong_txt.Text = p.Quantity.ToString();
            donvi_txt.Text = p.ProductUnit.ToString();
            xuatxu_txt.Text = p.ProductOrigin.ToString();
            loaihang_txt.Text = p.ProductType.ToString();
        }

        private void thoat_btn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
