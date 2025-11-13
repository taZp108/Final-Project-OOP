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
    public partial class FormNguonHang : Form
    {
        List<Supplier> suppliers = new List<Supplier>();
        public FormNguonHang()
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
                DataPropertyName = "SupplierCode",
                HeaderText = "Mã nguồn hàng",
                Width = 120
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "ReliabilityScore",
                HeaderText = "ReliabilityScore",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle()
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "LastDeliveryDate",
                HeaderText = "LastDeliveryDate",
                DefaultCellStyle = new DataGridViewCellStyle() { Format = "dd/MM/yyyy" },
                Width = 150
            });

        }
        private void LoadDuLieuTuKho()
        {
            suppliers.Clear();
            suppliers = new List<Supplier>(PersonManager.Instance.Suppliers);
            LoadDanhSach();
        }
        private void LoadDanhSach()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = suppliers;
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
            FormThemNguonHang f = new FormThemNguonHang();
            this.Hide();
            f.FormClosed += (s, a) =>
            {
                this.Show();
                LoadDuLieuTuKho();
            };
            f.ShowDialog();
        }

        private void reset_btn_Click_1(object sender, EventArgs e)
        {
            LoadDanhSach();

        }

        private void search_btn_Click(object sender, EventArgs e)
        {
            string namecheck = name_txt.Text.Trim().ToLower();
            int idcheck = 0;

            int uytinscorefrom = 0;
            int uytintyscoreto = 0;

            DateTime lastgiaohangdatefrom = giaohangdatefrom_dtp.Value;
            DateTime lastgiaohangdateto = giaohangdateto_dtp.Value;


            if (id_ckb.Checked)
            {
                if (!ParseManager.Instance.IntParse(ref idcheck, id_txt.Text))
                {
                    MessageBox.Show("ID không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (uytin_ckb.Checked)
            {
                if (!ParseManager.Instance.IntParse(ref uytinscorefrom, uytinfrom_txt.Text) || !ParseManager.Instance.IntParse(ref uytintyscoreto, uytinto_txt.Text))
                {
                    MessageBox.Show("Khoảng điểm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }


            List<Supplier> result = new List<Supplier>();

            foreach (Supplier p in suppliers)
            {
                bool match = true;

                if (name_ckb.Checked && !p.Name.ToLower().Contains(namecheck))
                    match = false;

                if (id_ckb.Checked && p.Id != idcheck)
                    match = false;

                if (uytin_ckb.Checked && (p.ReliabilityScore < uytinscorefrom || p.ReliabilityScore > uytintyscoreto))
                    match = false;

                if (giaohangdate_ckb.Checked && (p.LastDeliveryDate < lastgiaohangdatefrom || p.LastDeliveryDate > lastgiaohangdateto))
                    match = false;

                if (match)
                    result.Add(p);
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = result;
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

            Supplier p = suppliers[rowIndex];

            FormInfoNguonHang f = new FormInfoNguonHang(p);
            this.Hide();
            f.FormClosed += (s, arg) =>
            {
                this.Show();
                LoadDanhSach();
            };
            f.ShowDialog();
        }

        private void xoa_btn_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count == 0) return;


            List<Supplier> toRemove = new List<Supplier>();
            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                Supplier p = row.DataBoundItem as Supplier;
                if (p != null) toRemove.Add(p);
            }

            if (toRemove.Count == 0) return;
            DialogResult r = MessageBox.Show($"Xóa {toRemove.Count} nguồn hàng đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;


            foreach (Supplier p in toRemove)
            {

                suppliers.Remove(p);

            }


            dataGridView1.DataSource = null;
            dataGridView1.DataSource = suppliers;
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
          "Đã Lưu Dữ Liệu Vào Kho Lưu Trữ!",
          "Save Data",
          MessageBoxButtons.OK,
          MessageBoxIcon.Information
      );
            PersonManager.Instance.Suppliers = suppliers;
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
            FormThongKeSupplierY2K f = new FormThongKeSupplierY2K(PersonManager.Instance.Suppliers);
            this.Hide();
            f.FormClosed += (s, l) =>
            {
                this.Show();
            };
            f.ShowDialog();
        }
    }
}
