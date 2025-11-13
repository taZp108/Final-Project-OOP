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

namespace LTHDT
{
    public partial class FormKhachHang : Form
    {
        List<Customer> customers = new List<Customer>();
        public FormKhachHang()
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
                HeaderText = "Họ và tên",
                Width = 150
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Birth",
                HeaderText = "Ngày sinh",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle() { Format = "dd/MM/yyyy" }
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Gender",
                HeaderText = "Giới tính",
                Width = 80
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Address",
                HeaderText = "Địa chỉ",
                Width = 200
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Phone",
                HeaderText = "Số điện thoại",
                Width = 120
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "CustomerCode",
                HeaderText = "Mã khách hàng",
                Width = 120
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "LoyaltyScore",
                HeaderText = "Điểm tích lũy",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle()
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Behavior",
                HeaderText = "Phân loại hành vi",
                Width = 150
            });

        }
        private void LoadDuLieuTuKho()
        {
            customers.Clear();
            customers = new List<Customer>(PersonManager.Instance.Customers);
            LoadDanhSach();
        }
        private void LoadDanhSach()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = customers;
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



        private void them_btn_Click(object sender, EventArgs e)
        {
            FormThemKhachHang f = new FormThemKhachHang();
            this.Hide();
            f.FormClosed += (s, a) =>
            {
                this.Show();
                LoadDuLieuTuKho();
            };
            f.ShowDialog();
        }

        private void xoa_btn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;


            List<Customer> toRemove = new List<Customer>();
            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                Customer p = row.DataBoundItem as Customer;
                if (p != null) toRemove.Add(p);
            }

            if (toRemove.Count == 0) return;
            DialogResult r = MessageBox.Show($"Xóa {toRemove.Count} Khách Hàng đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;


            foreach (Customer p in toRemove)
            {

                customers.Remove(p);

            }


            dataGridView1.DataSource = null;
            dataGridView1.DataSource = customers;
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

            Customer p = customers[rowIndex];

            FormInfoKhachHang f = new FormInfoKhachHang(p);
            this.Hide();
            f.FormClosed += (s, arg) =>
            {
                this.Show();
                LoadDanhSach();
            };
            f.ShowDialog();

        }

        private void timkiem_btn_Click(object sender, EventArgs e)
        {
            string namecheck = name_txt.Text.Trim().ToLower();
            int idcheck = 0;
            BehaviorTag hanhvi = BehaviorTag.CartAbandoner;
            int loyaltyscorefrom = 0;
            int loyaltyscoreto = 0;


            if (id_ckb.Checked)
            {
                if (!ParseManager.Instance.IntParse(ref idcheck, id_txt.Text))
                {
                    MessageBox.Show("ID không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }


            if (hanhvi_ckb.Checked)
            {
                if (!LinhTinh.Instance.KiemTraEnum<BehaviorTag>(ref hanhvi, hanhvi_cbb.Text))
                {
                    MessageBox.Show("Hành vi không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (loyaltyscore_ckb.Checked)
            {
                if (!ParseManager.Instance.IntParse(ref loyaltyscorefrom, loyaltyscorefrom_txt.Text) || !ParseManager.Instance.IntParse(ref loyaltyscoreto, loyaltyscoreto_txt.Text))
                {
                    MessageBox.Show("Khoảng điểm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }


            List<Customer> result = new List<Customer>();

            foreach (Customer p in customers)
            {
                bool match = true;

                if (name_ckb.Checked && !p.Name.ToLower().Contains(namecheck))
                    match = false;

                if (id_ckb.Checked && p.Id != idcheck)
                    match = false;

                if (hanhvi_ckb.Checked && p.Behavior != hanhvi)
                    match = false;

                if (loyaltyscore_ckb.Checked && (p.LoyaltyScore <= loyaltyscorefrom || p.LoyaltyScore >= loyaltyscoreto))
                    match = false;

                if (match)
                    result.Add(p);
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = result;
        }

        private void reset_btn_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
              "Đã Lưu Dữ Liệu Vào Kho Lưu Trữ!",
              "Save Data",
              MessageBoxButtons.OK,
              MessageBoxIcon.Information
          );
            PersonManager.Instance.Customers = customers;
            PersonManager.Instance.SaveAllToDuLieuMau();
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

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            FormThongKeCustomerY2K f = new FormThongKeCustomerY2K(PersonManager.Instance.Customers);
            this.Hide();
            f.FormClosed += (s, l) =>
            {
                this.Show();
            };
            f.ShowDialog();
        }
    }
}
