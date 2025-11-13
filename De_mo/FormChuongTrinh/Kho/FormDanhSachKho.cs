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
    public partial class FormDanhSachKho : Form
    {
        private List<Warehouse> Warehouses = new List<Warehouse>();
        public FormDanhSachKho()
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
            dataGridView1.Columns["STT"].Width = 80;

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 80,

            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Name",
                HeaderText = "Warehouse Name",
                Width = 210
            });


            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Address",
                HeaderText = "Address",
                Width = 240
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "SumQuantity",
                HeaderText = "Quantity",
                Width = 120
            });

        }
        private void LoadDuLieuTuKho()
        {
            Warehouses.Clear();
            Warehouses = new List<Warehouse>(InventoryManager.Instance.Warehouses);
            LoadDanhSach();
        }
        private void LoadDanhSach()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Warehouses;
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


        private void timkiem_btn_Click(object sender, EventArgs e)
        {
            string namecheck = name_txt.Text.Trim().ToLower();
            int idcheck = 0;
            string addresscheck = diachi_txt.Text.Trim().ToLower();


            if (Id_ckb.Checked)
            {
                if (!ParseManager.Instance.IntParse(ref idcheck, Id_txt.Text))
                {
                    MessageBox.Show("ID không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            List<Warehouse> result = new List<Warehouse>();

            foreach (Warehouse p in Warehouses)
            {
                bool match = true;

                if (name_ckb.Checked && !p.Name.Trim().ToLower().Contains(namecheck))
                    match = false;

                if (Id_ckb.Checked && p.Id != idcheck)
                    match = false;

                if (diachi_ckb.Checked && p.Address.Trim().ToLower().Contains(addresscheck))
                    match = false;


                if (match)
                    result.Add(p);
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = result;
        }

        private void them_btn_Click(object sender, EventArgs e)
        {
            FormTaoKho f = new FormTaoKho();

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


            List<Warehouse> toRemove = new List<Warehouse>();
            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                Warehouse p = row.DataBoundItem as Warehouse;
                if (p != null) toRemove.Add(p);
            }

            if (toRemove.Count == 0) return;
            DialogResult r = MessageBox.Show($"Xóa {toRemove.Count} kho hàng đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;


            foreach (Warehouse p in toRemove)
            {

                Warehouses.Remove(p);

            }


            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Warehouses;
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

            Warehouse p = Warehouses[rowIndex];

            FormInventoryItems f = new FormInventoryItems(p.Name, p.Items);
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

        private void toolStripMenuItem2_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show(
             "Đã Lưu Dữ Liệu Vào Kho Lưu Trữ!",
             "Save Data",
             MessageBoxButtons.OK,
             MessageBoxIcon.Information
         );
            InventoryManager.Instance.Warehouses = Warehouses;
            InventoryManager.Instance.SaveAllToDuLieuMau();
        }

        private void toolStripMenuItem3_Click_1(object sender, EventArgs e)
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
            DialogResult res = MessageBox.Show("Xác Nhận Thoát?", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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
    }
}
