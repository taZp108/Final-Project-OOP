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
    public partial class FormHuongDanDangKy : Form
    {
        private RichTextBox rtbHuongDan;
        private Button btnDong;
        public FormHuongDanDangKy()
        {
            // Thiết lập Form
            this.Text = "📜 Hướng Dẫn Đăng Ký Tài Khoản";
            this.Size = new Size(550, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // RichTextBox hiển thị nội dung hướng dẫn
            rtbHuongDan = new RichTextBox
            {
                ReadOnly = true,
                Dock = DockStyle.Top,
                Height = 300,
                Font = new Font("Arial", 12, FontStyle.Bold),
                BackColor = Color.White
            };

            // Nội dung hướng dẫn (chữ lớn hơn)
            rtbHuongDan.Text =
                "📌 **Tên đăng nhập & Mật khẩu:**\n"
                + "   ✅ Phải có chữ thường (a-z) và chữ hoa (A-Z).\n"
                + "   ✅ Phải có ít nhất một số (0-9).\n"
                + "   ✅ Phải có ít nhất một ký tự đặc biệt (!@#$%^&*).\n"
                + "   ❌ Không được chứa dấu tiếng Việt (â, ê, ô, ...).\n\n"

                + "📌 **Mật khẩu nhập lại:**\n"
                + "   ✅ Phải giống 100% với mật khẩu đã nhập.\n\n"

                + "📌 **Ngày sinh:**\n"
                + "   ✅ Phải hợp lệ.\n"
                + "   ✅ Tuổi từ **3 đến 100** (Không nhận trẻ trâu với mấy ông già 😂).\n\n"

                + "📌 **Số điện thoại:**\n"
                + "   ✅ Chỉ được nhập **10 hoặc 11 số**.\n"
                + "   ❌ Không chứa chữ hoặc ký tự đặc biệt (số điện thoại thì làm gì có chữ?).";

            // Nút đóng
            btnDong = new Button
            {
                Text = "Đóng",
                Dock = DockStyle.Bottom,
                Height = 50,
                Font = new Font("TimeNewRoman", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Red
            };
            btnDong.Click += (sender, e) => this.Close();

            // Thêm controls vào Form
            this.Controls.Add(rtbHuongDan);
            this.Controls.Add(btnDong);
        }

        private void FormHuongDanDangKy_Load(object sender, EventArgs e)
        {

        }
    }
}
