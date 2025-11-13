using LTHDT.Modal;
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
    public partial class FormXuat : Form
    {
        List<ExportTransaction> transactions = new List<ExportTransaction>();
        public FormXuat()
        {
            InitializeComponent();
            dataGridView1.DataBindingComplete += DataGridView1_DataBindingComplete;
            TaoCot();
            LoadDuLieuTuKho();
            nguonhang_cbb.DataSource = PersonManager.Instance.Customers;
            nhanvien_cbb.DataSource = PersonManager.Instance.Employees;

        }
        private void TaoCot()
        {

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("STT", "STT");
            dataGridView1.Columns["STT"].Width = 50;

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "id",
                HeaderText = "Txn ID",
                Width = 70
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "TimeStamp",
                HeaderText = "Date",
                Width = 160,
                DefaultCellStyle = new DataGridViewCellStyle()
                {
                    Format = "yyyy-MM-dd HH:mm",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "HandledBy",
                HeaderText = "Employee",
                Width = 240
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Customer",
                HeaderText = "Customer",
                Width = 300
            });





        }
        private void LoadDuLieuTuKho()
        {
            transactions.Clear();
            transactions = new List<ExportTransaction>(InventoryManager.Instance.ExportTransactions);
            LoadDanhSach();
        }
        private void LoadDanhSach()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = transactions;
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

        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {

            int rowIndex = dataGridView1.CurrentRow.Index;

            ExportTransaction p = transactions[rowIndex];

            iid_txt.Text = p.ID.ToString();
            inhanvien_txt.Text = p.HandledBy.Name + "-" + p.HandledBy.Id.ToString();
            inguonhang_txt.Text = p.Customer.Name + "-" + p.Customer.Id.ToString();
            CultureInfo vn = new CultureInfo("vi-VN");
            ithanhtien_txt.Text = p.TotalBill.ToString("N0", vn);
            ithoigian_txt.Text = p.TimeStamp.ToString();
        }

        private void xem_btn_Click_1(object sender, EventArgs e)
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

            ExportTransaction p = transactions[rowIndex];

            List<InventoryItem> allItems = new List<InventoryItem>();

            foreach (List<InventoryItem> items in p.ItemTransactiom.Values)
            {
                allItems.AddRange(items);
            }

            FormInfoTransaction f = new FormInfoTransaction(allItems);
            this.Hide();
            f.FormClosed += (s, arg) => {
                this.Show();
                LoadDanhSach();
            };
            f.ShowDialog();
        }

        private void tao_btn_Click_1(object sender, EventArgs e)
        {
            FormTaoPhieuXuat f = new FormTaoPhieuXuat();
            this.Hide();
            f.FormClosed += (s, avg) => {
                this.Show();
                this.LoadDuLieuTuKho();
            };
            f.ShowDialog();
        }

        private void reset_btn_Click_1(object sender, EventArgs e)
        {
            LoadDanhSach();

        }

        private void thoat_btn_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Xác Nhận Thoát?", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.No) return;

            this.Close();
        }

        private void timkiem_btn_Click_1(object sender, EventArgs e)
        {
            int idcheck = 0;
            Customer khachhang = nguonhang_cbb.SelectedValue as Customer;
            Employee nhanvien = nhanvien_cbb.SelectedValue as Employee;
            DateTime tgfrom = tgfrom_dtp.Value;
            DateTime tgto = tgto_dtp.Value;

            if (id_ckb.Checked)
            {
                if (!ParseManager.Instance.IntParse(ref idcheck, id_txt.Text))
                {
                    MessageBox.Show("ID không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }





            List<ExportTransaction> result = new List<ExportTransaction>();

            foreach (ExportTransaction p in transactions)
            {
                bool match = true;


                if (id_ckb.Checked && p.ID != idcheck)
                    match = false;

                if (nguonhang_ckb.Checked && p.Customer.Id != khachhang.Id)
                    match = false;

                if (nhanvien_ckb.Checked && p.HandledBy.Id != nhanvien.Id)
                    match = false;

                if (tg_ckb.Checked && (p.TimeStamp <= tgfrom || p.TimeStamp >= tgto))
                    match = false;

                if (match)
                    result.Add(p);
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = result;
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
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
            FormThongKeTransactionsY2K f = new FormThongKeTransactionsY2K(InventoryManager.Instance.ImportTransactions, InventoryManager.Instance.ExportTransactions);
            this.Hide();
            f.FormClosed += (s, a) =>
            {
                this.Show();
            };
            f.ShowDialog();
        }

        private void xoa_btn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;


            List<ExportTransaction> toRemove = new List<ExportTransaction>();
            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                ExportTransaction p = row.DataBoundItem as ExportTransaction;
                if (p != null) toRemove.Add(p);
            }

            if (toRemove.Count == 0) return;
            DialogResult r = MessageBox.Show($"Xóa {toRemove.Count} sản phẩm đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;


            foreach (ExportTransaction p in toRemove)
            {

                transactions.Remove(p);

            }


            dataGridView1.DataSource = null;
            dataGridView1.DataSource = transactions;
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
           "Đã Lưu Dữ Liệu Vào Kho Lưu Trữ!",
           "Save Data",
           MessageBoxButtons.OK,
           MessageBoxIcon.Information
       );
            InventoryManager.Instance.ExportTransactions = transactions;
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
    }
}
