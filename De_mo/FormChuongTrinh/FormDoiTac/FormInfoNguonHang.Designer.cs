using System.Windows.Forms;

namespace LTHDT
{
    partial class FormInfoNguonHang
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormInfoNguonHang));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.imageList2 = new System.Windows.Forms.ImageList(this.components);
            this.imageList3 = new System.Windows.Forms.ImageList(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.sdt_txt = new System.Windows.Forms.TextBox();
            this.name_txt = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.uytin_txt = new System.Windows.Forms.TextBox();
            this.giaohang_txt = new System.Windows.Forms.TextBox();
            this.thoat = new System.Windows.Forms.Button();
            this.thaydoi_btn = new System.Windows.Forms.Button();
            this.ngaysinh_txt = new System.Windows.Forms.TextBox();
            this.luu_btn = new System.Windows.Forms.Button();
            this.huy_btn = new System.Windows.Forms.Button();
            this.ngaysinh_dtp = new System.Windows.Forms.DateTimePicker();
            this.gioitinh_cbb = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.diachi_txt = new System.Windows.Forms.TextBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.gioitinh_txt = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // imageList2
            // 
            this.imageList2.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList2.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList2.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // imageList3
            // 
            this.imageList3.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList3.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList3.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(220, 86);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 40);
            this.label2.TabIndex = 16;
            this.label2.Text = "Họ tên:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(220, 225);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(162, 40);
            this.label1.TabIndex = 17;
            this.label1.Text = "Số điện thoại:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(220, 178);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(122, 40);
            this.label3.TabIndex = 18;
            this.label3.Text = "Ngày sinh:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(220, 131);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(119, 40);
            this.label4.TabIndex = 19;
            this.label4.Text = "Giới tính:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // sdt_txt
            // 
            this.sdt_txt.BackColor = System.Drawing.Color.White;
            this.sdt_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.sdt_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sdt_txt.Location = new System.Drawing.Point(361, 233);
            this.sdt_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.sdt_txt.Name = "sdt_txt";
            this.sdt_txt.ReadOnly = true;
            this.sdt_txt.Size = new System.Drawing.Size(154, 27);
            this.sdt_txt.TabIndex = 22;
            // 
            // name_txt
            // 
            this.name_txt.BackColor = System.Drawing.Color.White;
            this.name_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.name_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name_txt.Location = new System.Drawing.Point(361, 94);
            this.name_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.name_txt.Name = "name_txt";
            this.name_txt.ReadOnly = true;
            this.name_txt.Size = new System.Drawing.Size(154, 27);
            this.name_txt.TabIndex = 23;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(21, 307);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(162, 34);
            this.label7.TabIndex = 29;
            this.label7.Text = "ReliabilityScore:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(220, 307);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(151, 37);
            this.label8.TabIndex = 30;
            this.label8.Text = "LastDelivery:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uytin_txt
            // 
            this.uytin_txt.BackColor = System.Drawing.Color.White;
            this.uytin_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.uytin_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uytin_txt.Location = new System.Drawing.Point(170, 313);
            this.uytin_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.uytin_txt.Name = "uytin_txt";
            this.uytin_txt.ReadOnly = true;
            this.uytin_txt.Size = new System.Drawing.Size(39, 27);
            this.uytin_txt.TabIndex = 33;
            // 
            // giaohang_txt
            // 
            this.giaohang_txt.BackColor = System.Drawing.Color.White;
            this.giaohang_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.giaohang_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.giaohang_txt.Location = new System.Drawing.Point(358, 314);
            this.giaohang_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.giaohang_txt.Name = "giaohang_txt";
            this.giaohang_txt.ReadOnly = true;
            this.giaohang_txt.Size = new System.Drawing.Size(114, 27);
            this.giaohang_txt.TabIndex = 34;
            // 
            // thoat
            // 
            this.thoat.BackColor = System.Drawing.SystemColors.Control;
            this.thoat.FlatAppearance.BorderColor = System.Drawing.Color.IndianRed;
            this.thoat.FlatAppearance.BorderSize = 9;
            this.thoat.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.thoat.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.thoat.Location = new System.Drawing.Point(421, 359);
            this.thoat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.thoat.Name = "thoat";
            this.thoat.Size = new System.Drawing.Size(109, 44);
            this.thoat.TabIndex = 38;
            this.thoat.Text = "Thoát";
            this.thoat.UseVisualStyleBackColor = false;
            this.thoat.Click += new System.EventHandler(this.button3_Click);
            // 
            // thaydoi_btn
            // 
            this.thaydoi_btn.BackColor = System.Drawing.SystemColors.Control;
            this.thaydoi_btn.FlatAppearance.BorderColor = System.Drawing.Color.IndianRed;
            this.thaydoi_btn.FlatAppearance.BorderSize = 9;
            this.thaydoi_btn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.thaydoi_btn.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.thaydoi_btn.Location = new System.Drawing.Point(292, 359);
            this.thaydoi_btn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.thaydoi_btn.Name = "thaydoi_btn";
            this.thaydoi_btn.Size = new System.Drawing.Size(109, 44);
            this.thaydoi_btn.TabIndex = 39;
            this.thaydoi_btn.Text = "Thay đổi";
            this.thaydoi_btn.UseVisualStyleBackColor = false;
            this.thaydoi_btn.Click += new System.EventHandler(this.button1_Click);
            // 
            // ngaysinh_txt
            // 
            this.ngaysinh_txt.BackColor = System.Drawing.Color.White;
            this.ngaysinh_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ngaysinh_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ngaysinh_txt.Location = new System.Drawing.Point(361, 186);
            this.ngaysinh_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.ngaysinh_txt.Name = "ngaysinh_txt";
            this.ngaysinh_txt.ReadOnly = true;
            this.ngaysinh_txt.Size = new System.Drawing.Size(160, 27);
            this.ngaysinh_txt.TabIndex = 42;
            // 
            // luu_btn
            // 
            this.luu_btn.BackColor = System.Drawing.SystemColors.Control;
            this.luu_btn.FlatAppearance.BorderColor = System.Drawing.Color.IndianRed;
            this.luu_btn.FlatAppearance.BorderSize = 9;
            this.luu_btn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.luu_btn.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.luu_btn.Location = new System.Drawing.Point(25, 359);
            this.luu_btn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.luu_btn.Name = "luu_btn";
            this.luu_btn.Size = new System.Drawing.Size(109, 44);
            this.luu_btn.TabIndex = 43;
            this.luu_btn.Text = "Lưu";
            this.luu_btn.UseVisualStyleBackColor = false;
            this.luu_btn.Visible = false;
            this.luu_btn.Click += new System.EventHandler(this.button2_Click);
            // 
            // huy_btn
            // 
            this.huy_btn.BackColor = System.Drawing.SystemColors.Control;
            this.huy_btn.FlatAppearance.BorderColor = System.Drawing.Color.IndianRed;
            this.huy_btn.FlatAppearance.BorderSize = 9;
            this.huy_btn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.huy_btn.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.huy_btn.Location = new System.Drawing.Point(154, 359);
            this.huy_btn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.huy_btn.Name = "huy_btn";
            this.huy_btn.Size = new System.Drawing.Size(109, 44);
            this.huy_btn.TabIndex = 44;
            this.huy_btn.Text = "Hủy";
            this.huy_btn.UseVisualStyleBackColor = false;
            this.huy_btn.Visible = false;
            this.huy_btn.Click += new System.EventHandler(this.button4_Click);
            // 
            // ngaysinh_dtp
            // 
            this.ngaysinh_dtp.CustomFormat = "dd/MM/yyyy";
            this.ngaysinh_dtp.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ngaysinh_dtp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.ngaysinh_dtp.Location = new System.Drawing.Point(361, 185);
            this.ngaysinh_dtp.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ngaysinh_dtp.Name = "ngaysinh_dtp";
            this.ngaysinh_dtp.Size = new System.Drawing.Size(154, 27);
            this.ngaysinh_dtp.TabIndex = 45;
            this.ngaysinh_dtp.Visible = false;
            // 
            // gioitinh_cbb
            // 
            this.gioitinh_cbb.BackColor = System.Drawing.Color.White;
            this.gioitinh_cbb.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gioitinh_cbb.FormattingEnabled = true;
            this.gioitinh_cbb.Items.AddRange(new object[] {
            "Nam",
            "Nữ",
            "Gay",
            "Les",
            "Transgender",
            "bisexual",
            "Pansexual",
            "Asexual",
            "Graysexual ",
            "Polysexual",
            "Omnisexual ",
            "Aegosexual ",
            "Cupiosexual ",
            "Skoliosexual ",
            "Lithromantic ",
            "Demisexual ",
            "Fraysexual ",
            "Pomosexual ",
            "Autosexual ",
            "Hyposexual ",
            "Autoheterosexual "});
            this.gioitinh_cbb.Location = new System.Drawing.Point(361, 139);
            this.gioitinh_cbb.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gioitinh_cbb.Name = "gioitinh_cbb";
            this.gioitinh_cbb.Size = new System.Drawing.Size(154, 27);
            this.gioitinh_cbb.TabIndex = 46;
            this.gioitinh_cbb.Visible = false;
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(220, 267);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(162, 40);
            this.label12.TabIndex = 48;
            this.label12.Text = "Địa chỉ:";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // diachi_txt
            // 
            this.diachi_txt.BackColor = System.Drawing.Color.White;
            this.diachi_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.diachi_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.diachi_txt.Location = new System.Drawing.Point(361, 275);
            this.diachi_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.diachi_txt.Name = "diachi_txt";
            this.diachi_txt.ReadOnly = true;
            this.diachi_txt.Size = new System.Drawing.Size(154, 27);
            this.diachi_txt.TabIndex = 49;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox3.BackgroundImage")));
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox3.Cursor = System.Windows.Forms.Cursors.Default;
            this.pictureBox3.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox3.InitialImage")));
            this.pictureBox3.Location = new System.Drawing.Point(25, 86);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(168, 213);
            this.pictureBox3.TabIndex = 58;
            this.pictureBox3.TabStop = false;
            // 
            // gioitinh_txt
            // 
            this.gioitinh_txt.BackColor = System.Drawing.Color.White;
            this.gioitinh_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gioitinh_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gioitinh_txt.Location = new System.Drawing.Point(361, 139);
            this.gioitinh_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.gioitinh_txt.Name = "gioitinh_txt";
            this.gioitinh_txt.ReadOnly = true;
            this.gioitinh_txt.Size = new System.Drawing.Size(169, 27);
            this.gioitinh_txt.TabIndex = 21;
            // 
            // FormInfoNguonHang
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(540, 430);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.diachi_txt);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.gioitinh_cbb);
            this.Controls.Add(this.ngaysinh_dtp);
            this.Controls.Add(this.huy_btn);
            this.Controls.Add(this.luu_btn);
            this.Controls.Add(this.ngaysinh_txt);
            this.Controls.Add(this.thaydoi_btn);
            this.Controls.Add(this.thoat);
            this.Controls.Add(this.giaohang_txt);
            this.Controls.Add(this.uytin_txt);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.name_txt);
            this.Controls.Add(this.sdt_txt);
            this.Controls.Add(this.gioitinh_txt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormInfoNguonHang";
            this.Text = "FormProfile";
            this.Load += new System.EventHandler(this.FormProfile_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ImageList imageList2;
        private System.Windows.Forms.ImageList imageList3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox sdt_txt;
        private System.Windows.Forms.TextBox name_txt;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox uytin_txt;
        private System.Windows.Forms.TextBox giaohang_txt;
        private Button thoat;
        private Button thaydoi_btn;
        private TextBox ngaysinh_txt;
        private Button luu_btn;
        private Button huy_btn;
        private DateTimePicker ngaysinh_dtp;
        private ComboBox gioitinh_cbb;
        private Label label12;
        private TextBox diachi_txt;
        private PictureBox pictureBox3;
        private TextBox gioitinh_txt;
    }
}