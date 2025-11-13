using LTHDT.Modal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTHDT.FormChuongTrinh
{
    public partial class FormXemProducts : Form
    {
        private Product productInfo;
        private byte[] avatar;
        public FormXemProducts(Product product)
        {
            InitializeComponent();
            this.productInfo = product;
            LoadThongTin();
            An();
        }


        private void LoadThongTin()
        {
            id_txt.Text = productInfo.Id.ToString();

            name_txt.Text = productInfo.Name.ToString();

            Type_txt.Text = productInfo.Type.ToString();

            price_txt.Text = productInfo.UnitPrice.ToString();

            xuatxu_txt.Text = productInfo.Origin.ToString();

            Unit_txt.Text = productInfo.UnitProduct.ToString();

            mota_rtxt.Text = productInfo.Description.ToString();

            if (productInfo.Avatar != null)
            {
                pictureBox2.Image = LinhTinh.Instance.ChuyenAnh(productInfo.Avatar);
                pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }
        private void Hien()
        {
            id_txt.ReadOnly = false;
            name_txt.ReadOnly = false;
            Type_txt.Visible = false;
            type_cbb.Visible = true;
            type_cbb.Text = Type_txt.Text;
            price_txt.ReadOnly = false;
            xuatxu_txt.Visible = false;
            xuatxu_cbb.Visible = true;
            xuatxu_cbb.Text = xuatxu_txt.Text;
            Unit_txt.Visible = false;
            Unit_cbb.Visible = true;
            Unit_cbb.Text = Unit_txt.Text;
            mota_rtxt.ReadOnly = false;

            Luu_btn.Visible = true;
            Luu_btn.Enabled = true;
            huy_btn.Visible = true;
            huy_btn.Enabled = true;
            change_btn.Visible = false;
            change_btn.Enabled = false;
            pictureBox2.Cursor = Cursors.Hand;
            pictureBox2.Click += pictureBox2_Click;
        }


        private void An()
        {
            id_txt.ReadOnly = true;
            name_txt.ReadOnly = true;
            Type_txt.Visible = true;
            Type_txt.ReadOnly = true;
            type_cbb.Visible = false;
            price_txt.ReadOnly = true;
            xuatxu_txt.Visible = true;
            xuatxu_txt.ReadOnly = true;
            xuatxu_cbb.Visible = false;
            Unit_txt.Visible = true;
            Unit_txt.ReadOnly = true;
            Unit_cbb.Visible = false;
            mota_rtxt.ReadOnly = true;

            Luu_btn.Visible = false;
            Luu_btn.Enabled = false;
            huy_btn.Visible = false;
            huy_btn.Enabled = false;
            change_btn.Visible = true;
            change_btn.Enabled = true;
            pictureBox2.Cursor = Cursors.Default;
            pictureBox2.Click -= pictureBox2_Click;
        }


        private void change_Click(object sender, EventArgs e)
        {
            Hien();

        }

        private void huy_Click(object sender, EventArgs e)
        {
            An();
        }

        private void Luu_btn_Click(object sender, EventArgs e)
        {
            int id = 0;
            string name = name_txt.Text;
            ProductType type = ProductType.Others;
            double price = 0;
            CountryOfOrigin xuatxu = CountryOfOrigin.Other;
            Unit donvi = Unit.Gram;
            string mota = mota_rtxt.Text;

            if (string.IsNullOrEmpty(name))
            {
                LinhTinh.Instance.XuLyChuoi(ref name);
                MessageBox.Show("Tên sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            LinhTinh.Instance.XuLyChuoi(ref name);
            if (!LinhTinh.Instance.KiemTraTonTaiId<Product>(ref id, id_txt.Text, InventoryManager.Instance.Products, productInfo.Id))
            {
                MessageBox.Show("ID không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!LinhTinh.Instance.KiemTraEnum<ProductType>(ref type, type_cbb.Text))
            {
                MessageBox.Show("Loại sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!LinhTinh.Instance.KiemTraGia(ref price, price_txt.Text))
            {
                MessageBox.Show("Giá không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!LinhTinh.Instance.KiemTraEnum<CountryOfOrigin>(ref xuatxu, xuatxu_cbb.Text))
            {
                MessageBox.Show("Xuất xứ sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!LinhTinh.Instance.KiemTraEnum<Unit>(ref donvi, Unit_cbb.Text))
            {
                MessageBox.Show("Đơn vị sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            productInfo.Name = name;
            productInfo.Id = id;
            productInfo.Type = type;
            productInfo.UnitPrice = price;
            productInfo.Origin = xuatxu;
            productInfo.UnitProduct = donvi;
            productInfo.Description = mota;
            if (avatar != null)
                productInfo.Avatar = avatar;
            LoadThongTin();
            An();

            MessageBox.Show("Đã thay đổi thông tin sản phẩm!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void thoat_btn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Chọn ảnh đại diện",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                pictureBox2.Image = Image.FromFile(filePath);
                pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
                avatar = File.ReadAllBytes(filePath);
            }
        }
    }
}
