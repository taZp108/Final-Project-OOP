using LTHDT;
using System.Windows.Forms;

namespace LTHDT
{
    partial class FormInfoKhachHang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormInfoKhachHang));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.imageList2 = new System.Windows.Forms.ImageList(this.components);
            this.imageList3 = new System.Windows.Forms.ImageList(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.name_txt = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.loyaltyscore_txt = new System.Windows.Forms.TextBox();
            this.hanhvi_txt = new System.Windows.Forms.TextBox();
            this.thoat_btn = new System.Windows.Forms.Button();
            this.thaydoi_btn = new System.Windows.Forms.Button();
            this.luu_btn = new System.Windows.Forms.Button();
            this.huy_btn = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label12 = new System.Windows.Forms.Label();
            this.gioitinh_txt = new System.Windows.Forms.TextBox();
            this.gioitinh_cbb = new System.Windows.Forms.ComboBox();
            this.ngaysinh_txt = new System.Windows.Forms.TextBox();
            this.ngaysinh_dtp = new System.Windows.Forms.DateTimePicker();
            this.sdt_txt = new System.Windows.Forms.TextBox();
            this.diachi_txt = new System.Windows.Forms.TextBox();
            this.hanhvi_cbb = new System.Windows.Forms.ComboBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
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
            // name_txt
            // 
            this.name_txt.BackColor = System.Drawing.Color.White;
            this.name_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.name_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name_txt.Location = new System.Drawing.Point(355, 92);
            this.name_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.name_txt.Name = "name_txt";
            this.name_txt.ReadOnly = true;
            this.name_txt.Size = new System.Drawing.Size(160, 27);
            this.name_txt.TabIndex = 23;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(20, 314);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(162, 34);
            this.label7.TabIndex = 29;
            this.label7.Text = "LoyaltyScore:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(220, 312);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(151, 37);
            this.label8.TabIndex = 30;
            this.label8.Text = "BehaviorTag:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // loyaltyscore_txt
            // 
            this.loyaltyscore_txt.BackColor = System.Drawing.Color.White;
            this.loyaltyscore_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.loyaltyscore_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loyaltyscore_txt.Location = new System.Drawing.Point(154, 321);
            this.loyaltyscore_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.loyaltyscore_txt.Name = "loyaltyscore_txt";
            this.loyaltyscore_txt.ReadOnly = true;
            this.loyaltyscore_txt.Size = new System.Drawing.Size(39, 27);
            this.loyaltyscore_txt.TabIndex = 33;
            // 
            // hanhvi_txt
            // 
            this.hanhvi_txt.BackColor = System.Drawing.Color.White;
            this.hanhvi_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.hanhvi_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hanhvi_txt.Location = new System.Drawing.Point(361, 319);
            this.hanhvi_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.hanhvi_txt.Name = "hanhvi_txt";
            this.hanhvi_txt.ReadOnly = true;
            this.hanhvi_txt.Size = new System.Drawing.Size(114, 27);
            this.hanhvi_txt.TabIndex = 34;
            // 
            // thoat_btn
            // 
            this.thoat_btn.BackColor = System.Drawing.SystemColors.Control;
            this.thoat_btn.FlatAppearance.BorderColor = System.Drawing.Color.IndianRed;
            this.thoat_btn.FlatAppearance.BorderSize = 9;
            this.thoat_btn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.thoat_btn.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.thoat_btn.Location = new System.Drawing.Point(154, 436);
            this.thoat_btn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.thoat_btn.Name = "thoat_btn";
            this.thoat_btn.Size = new System.Drawing.Size(109, 44);
            this.thoat_btn.TabIndex = 38;
            this.thoat_btn.Text = "Thoát";
            this.thoat_btn.UseVisualStyleBackColor = false;
            this.thoat_btn.Click += new System.EventHandler(this.button3_Click);
            // 
            // thaydoi_btn
            // 
            this.thaydoi_btn.BackColor = System.Drawing.SystemColors.Control;
            this.thaydoi_btn.FlatAppearance.BorderColor = System.Drawing.Color.IndianRed;
            this.thaydoi_btn.FlatAppearance.BorderSize = 9;
            this.thaydoi_btn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.thaydoi_btn.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.thaydoi_btn.Location = new System.Drawing.Point(25, 436);
            this.thaydoi_btn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.thaydoi_btn.Name = "thaydoi_btn";
            this.thaydoi_btn.Size = new System.Drawing.Size(109, 44);
            this.thaydoi_btn.TabIndex = 39;
            this.thaydoi_btn.Text = "Thay đổi";
            this.thaydoi_btn.UseVisualStyleBackColor = false;
            this.thaydoi_btn.Click += new System.EventHandler(this.button1_Click);
            // 
            // luu_btn
            // 
            this.luu_btn.BackColor = System.Drawing.SystemColors.Control;
            this.luu_btn.FlatAppearance.BorderColor = System.Drawing.Color.IndianRed;
            this.luu_btn.FlatAppearance.BorderSize = 9;
            this.luu_btn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.luu_btn.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.luu_btn.Location = new System.Drawing.Point(25, 372);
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
            this.huy_btn.Location = new System.Drawing.Point(154, 369);
            this.huy_btn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.huy_btn.Name = "huy_btn";
            this.huy_btn.Size = new System.Drawing.Size(109, 44);
            this.huy_btn.TabIndex = 44;
            this.huy_btn.Text = "Hủy";
            this.huy_btn.UseVisualStyleBackColor = false;
            this.huy_btn.Visible = false;
            this.huy_btn.Click += new System.EventHandler(this.button4_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(302, 353);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(216, 125);
            this.pictureBox1.TabIndex = 47;
            this.pictureBox1.TabStop = false;
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(220, 269);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(162, 40);
            this.label12.TabIndex = 48;
            this.label12.Text = "Địa chỉ:";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gioitinh_txt
            // 
            this.gioitinh_txt.BackColor = System.Drawing.Color.White;
            this.gioitinh_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gioitinh_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gioitinh_txt.Location = new System.Drawing.Point(355, 137);
            this.gioitinh_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.gioitinh_txt.Name = "gioitinh_txt";
            this.gioitinh_txt.ReadOnly = true;
            this.gioitinh_txt.Size = new System.Drawing.Size(169, 27);
            this.gioitinh_txt.TabIndex = 50;
            // 
            // gioitinh_cbb
            // 
            this.gioitinh_cbb.BackColor = System.Drawing.Color.White;
            this.gioitinh_cbb.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gioitinh_cbb.FormattingEnabled = true;
            this.gioitinh_cbb.Items.AddRange(new object[] {
            "  Nam",
            "  Nữ",
            "  Gay",
            "  Les",
            "  Transgender",
            "  bisexual",
            "  Pansexual",
            "  Asexual",
            "  Graysexual",
            "  Polysexual",
            "  Omnisexual",
            "  Aegosexual",
            "  Cupiosexual",
            "  Skoliosexual",
            "  Lithromantic",
            "  Demisexual",
            "  Fraysexual",
            "  Pomosexual",
            "  Autosexual",
            "  Hyposexual",
            "  Autoheterosexual"});
            this.gioitinh_cbb.Location = new System.Drawing.Point(355, 137);
            this.gioitinh_cbb.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gioitinh_cbb.Name = "gioitinh_cbb";
            this.gioitinh_cbb.Size = new System.Drawing.Size(160, 27);
            this.gioitinh_cbb.TabIndex = 51;
            this.gioitinh_cbb.Visible = false;
            // 
            // ngaysinh_txt
            // 
            this.ngaysinh_txt.BackColor = System.Drawing.Color.White;
            this.ngaysinh_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ngaysinh_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ngaysinh_txt.Location = new System.Drawing.Point(358, 185);
            this.ngaysinh_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.ngaysinh_txt.Name = "ngaysinh_txt";
            this.ngaysinh_txt.ReadOnly = true;
            this.ngaysinh_txt.Size = new System.Drawing.Size(160, 27);
            this.ngaysinh_txt.TabIndex = 52;
            // 
            // ngaysinh_dtp
            // 
            this.ngaysinh_dtp.CustomFormat = "dd/MM/yyyy";
            this.ngaysinh_dtp.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ngaysinh_dtp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.ngaysinh_dtp.Location = new System.Drawing.Point(355, 185);
            this.ngaysinh_dtp.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ngaysinh_dtp.Name = "ngaysinh_dtp";
            this.ngaysinh_dtp.Size = new System.Drawing.Size(157, 27);
            this.ngaysinh_dtp.TabIndex = 53;
            this.ngaysinh_dtp.Visible = false;
            // 
            // sdt_txt
            // 
            this.sdt_txt.BackColor = System.Drawing.Color.White;
            this.sdt_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.sdt_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sdt_txt.Location = new System.Drawing.Point(357, 233);
            this.sdt_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.sdt_txt.Name = "sdt_txt";
            this.sdt_txt.ReadOnly = true;
            this.sdt_txt.Size = new System.Drawing.Size(157, 27);
            this.sdt_txt.TabIndex = 54;
            // 
            // diachi_txt
            // 
            this.diachi_txt.BackColor = System.Drawing.Color.White;
            this.diachi_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.diachi_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.diachi_txt.Location = new System.Drawing.Point(358, 275);
            this.diachi_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.diachi_txt.Name = "diachi_txt";
            this.diachi_txt.ReadOnly = true;
            this.diachi_txt.Size = new System.Drawing.Size(160, 27);
            this.diachi_txt.TabIndex = 55;
            // 
            // hanhvi_cbb
            // 
            this.hanhvi_cbb.BackColor = System.Drawing.Color.White;
            this.hanhvi_cbb.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hanhvi_cbb.FormattingEnabled = true;
            this.hanhvi_cbb.Items.AddRange(new object[] {
            "  ImpulseBuyer",
            "  BargainHunter",
            "  LoyalCustomer",
            "  WindowShopper",
            "  BigSpender",
            "  NewCustomer",
            "  Inactive",
            "  TrendFollower",
            "  Reviewer",
            "  CartAbandoner"});
            this.hanhvi_cbb.Location = new System.Drawing.Point(355, 319);
            this.hanhvi_cbb.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.hanhvi_cbb.Name = "hanhvi_cbb";
            this.hanhvi_cbb.Size = new System.Drawing.Size(160, 27);
            this.hanhvi_cbb.TabIndex = 56;
            this.hanhvi_cbb.Visible = false;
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
            this.pictureBox3.TabIndex = 57;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // FormInfoKhachHang
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(540, 494);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.hanhvi_cbb);
            this.Controls.Add(this.diachi_txt);
            this.Controls.Add(this.sdt_txt);
            this.Controls.Add(this.ngaysinh_dtp);
            this.Controls.Add(this.ngaysinh_txt);
            this.Controls.Add(this.gioitinh_cbb);
            this.Controls.Add(this.gioitinh_txt);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.huy_btn);
            this.Controls.Add(this.luu_btn);
            this.Controls.Add(this.thaydoi_btn);
            this.Controls.Add(this.thoat_btn);
            this.Controls.Add(this.hanhvi_txt);
            this.Controls.Add(this.loyaltyscore_txt);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.name_txt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormInfoKhachHang";
            this.Text = "FormProfile";
            this.Load += new System.EventHandler(this.FormProfile_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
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
        private System.Windows.Forms.TextBox name_txt;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox loyaltyscore_txt;
        private System.Windows.Forms.TextBox hanhvi_txt;
        private Button thoat_btn;
        private Button thaydoi_btn;
        private Button luu_btn;
        private Button huy_btn;
        private PictureBox pictureBox1;
        private Label label12;
        private TextBox gioitinh_txt;
        private ComboBox gioitinh_cbb;
        private TextBox ngaysinh_txt;
        private DateTimePicker ngaysinh_dtp;
        private TextBox sdt_txt;
        private TextBox diachi_txt;
        private ComboBox hanhvi_cbb;
        private PictureBox pictureBox3;
    }
}