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
    public partial class FormInventoryItemInfo : Form
    {
        InventoryItem Item;
        public FormInventoryItemInfo(InventoryItem iteminfo)
        {
            InitializeComponent();
            Item = iteminfo;
            LoadThongTin();
            An();
        }

        private void LoadThongTin()
        {
            id_txt.Text = Item.ID.ToString();
            name_txt.Text = Item.ProductName.ToString();
            type_txt.Text = Item.ProductType.ToString();
            price_txt.Text = Item.ProductUnitPrice.ToString();
            xuatxu_txt.Text = Item.ProductOrigin.ToString();
            totalprice_txt.Text = Item.TotalPrice.ToString();
            soluong_txt.Text = Item.Quantity.ToString();
            mota_rtxt.Text = Item.ProductDescription.ToString();
            if(Item.Product.Avatar != null)
            {
                pictureBox1.Image = LinhTinh.Instance.ChuyenAnh(Item.Product.Avatar);
            }
        }

        private void An()
        {
            id_txt.ReadOnly = true;
            name_txt.ReadOnly = true;
            type_txt.ReadOnly = true;
            price_txt.ReadOnly = true;
            xuatxu_txt.ReadOnly = true;
            xuatxu_txt.ReadOnly = true;
            totalprice_txt.ReadOnly = true;
            soluong_txt.ReadOnly = true;
            mota_rtxt.ReadOnly = true;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
