using LTHDT.FormChuongTrinh;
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
    public partial class FormEmployee : Form
    {
        List<Employee> employees = new List<Employee>();
        public FormEmployee()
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
                DataPropertyName = "EmployeeCode",
                HeaderText = "Mã nhân viên",
                Width = 100
            });


            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Position",
                HeaderText = "Chức vụ",
                Width = 120
            });


            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Salary",
                HeaderText = "Lương (VND)",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle()
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

        }
        private void LoadDuLieuTuKho()
        {
            employees.Clear();
            employees = new List<Employee>(PersonManager.Instance.Employees);
            LoadDanhSach();
        }
        private void LoadDanhSach()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = employees;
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
        
 
        private void xoa_btn_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;


            List<Employee> toRemove = new List<Employee>();
            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                Employee p = row.DataBoundItem as Employee;
                if (p != null) toRemove.Add(p);
            }

            if (toRemove.Count == 0) return;
            DialogResult r = MessageBox.Show($"Xóa {toRemove.Count} Nhân Viên đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;


            foreach (Employee p in toRemove)
            {

                employees.Remove(p);

            }


            dataGridView1.DataSource = null;
            dataGridView1.DataSource = employees;
        }

        private void reset_btn_Click_1(object sender, EventArgs e)
        {
            LoadDanhSach();

        }

        private void them_btn_Click_1(object sender, EventArgs e)
        {

            FormDangKy f = new FormDangKy();

            this.Hide();
            f.FormClosed += (s, arg) => {
                this.Show();
                LoadDanhSach();
            };
            f.ShowDialog();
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

            Employee p = employees[rowIndex];

            FormProfile f = new FormProfile(p);
            this.Hide();
            f.FormClosed += (s, arg) =>
            {
                this.Show();
                LoadDanhSach();
            };
            f.ShowDialog();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string namecheck = name_txt.Text.Trim().ToLower();
            int idcheck = 0;
            double salaryfromcheck = 0;
            double salarytocheck = 0;
            EmployeePosition vitri = EmployeePosition.Intern;


            if (id_ckb.Checked)
            {
                if (!ParseManager.Instance.IntParse(ref idcheck, id_txt.Text))
                {
                    MessageBox.Show("ID không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }


            if (vitri_ckb.Checked)
            {
                if (!ParseManager.Instance.EnumParse<EmployeePosition>(ref vitri, vitri_cbb.Text))
                {
                    MessageBox.Show("Vị trí không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (luong_ckb.Checked)
            {
                if (!ParseManager.Instance.DoubleParse(ref salaryfromcheck, luongfrom_txt.Text) || !ParseManager.Instance.DoubleParse(ref salarytocheck, luongto_txt.Text))
                {
                    MessageBox.Show("Khoảng lương không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }


            List<Employee> result = new List<Employee>();

            foreach (Employee p in employees)
            {
                bool match = true;

                if (name_ckb.Checked && !p.Name.ToLower().Contains(namecheck))
                    match = false;

                if (id_ckb.Checked && p.Id != idcheck)
                    match = false;

                if (vitri_ckb.Checked && p.Position != vitri)
                    match = false;

                if (luong_ckb.Checked && (p.Salary <= salaryfromcheck || p.Salary >= salarytocheck))
                    match = false;

                if (match)
                    result.Add(p);
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = result;
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
              "Đã Lưu Dữ Liệu Vào Kho Lưu Trữ!",
              "Save Data",
              MessageBoxButtons.OK,
              MessageBoxIcon.Information
          );
            PersonManager.Instance.Employees = employees;
            PersonManager.Instance.SaveAllToDuLieuMau();
        }

  

        private void toolStripMenuItem2_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show(
             "Đã Lưu Dữ Liệu Vào Kho Lưu Trữ!",
             "Save Data",
             MessageBoxButtons.OK,
             MessageBoxIcon.Information
         );
            PersonManager.Instance.Employees = employees;
            PersonManager.Instance.SaveAllToDuLieuMau();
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

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            FormThongKeEmployeesY2K f = new FormThongKeEmployeesY2K(PersonManager.Instance.Employees);
            this.Hide();
            f.FormClosed += (s, l) =>
            {
                this.Show();
            };
            f.ShowDialog();

        }
    }
}
