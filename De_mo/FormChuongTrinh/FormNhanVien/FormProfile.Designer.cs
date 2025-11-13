using System.Windows.Forms;

namespace LTHDT
{
    partial class FormProfile : Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormProfile));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.imageList2 = new System.Windows.Forms.ImageList(this.components);
            this.imageList3 = new System.Windows.Forms.ImageList(this.components);
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.gioitinh_txt = new System.Windows.Forms.TextBox();
            this.sdt_txt = new System.Windows.Forms.TextBox();
            this.name_txt = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.matkhau_txt = new System.Windows.Forms.TextBox();
            this.taikhoan_txt = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.vitri_txt = new System.Windows.Forms.TextBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.thoat_btn = new System.Windows.Forms.Button();
            this.thaydoi_btn = new System.Windows.Forms.Button();
            this.ngaysinh_txt = new System.Windows.Forms.TextBox();
            this.luu_btn = new System.Windows.Forms.Button();
            this.huy_btn = new System.Windows.Forms.Button();
            this.ngaysinh_dtp = new System.Windows.Forms.DateTimePicker();
            this.gioitinh_cbb = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label12 = new System.Windows.Forms.Label();
            this.diachi_txt = new System.Windows.Forms.TextBox();
            this.vitri_cbb = new System.Windows.Forms.ComboBox();
            this.luong_txt = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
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
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.BackgroundImage")));
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox2.Cursor = System.Windows.Forms.Cursors.Default;
            this.pictureBox2.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.InitialImage")));
            this.pictureBox2.Location = new System.Drawing.Point(25, 81);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(180, 224);
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click_1);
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
            this.label2.Click += new System.EventHandler(this.label2_Click);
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
            this.gioitinh_txt.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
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
            this.sdt_txt.Size = new System.Drawing.Size(157, 27);
            this.sdt_txt.TabIndex = 22;
            this.sdt_txt.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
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
            this.name_txt.Size = new System.Drawing.Size(160, 27);
            this.name_txt.TabIndex = 23;
            this.name_txt.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(21, 382);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(146, 40);
            this.label5.TabIndex = 24;
            this.label5.Text = "Mật khẩu:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(21, 344);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(162, 40);
            this.label6.TabIndex = 25;
            this.label6.Text = "Tài Khoản:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // matkhau_txt
            // 
            this.matkhau_txt.BackColor = System.Drawing.Color.White;
            this.matkhau_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.matkhau_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.matkhau_txt.Location = new System.Drawing.Point(137, 390);
            this.matkhau_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.matkhau_txt.Name = "matkhau_txt";
            this.matkhau_txt.ReadOnly = true;
            this.matkhau_txt.Size = new System.Drawing.Size(164, 27);
            this.matkhau_txt.TabIndex = 27;
            // 
            // taikhoan_txt
            // 
            this.taikhoan_txt.BackColor = System.Drawing.Color.White;
            this.taikhoan_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.taikhoan_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.taikhoan_txt.Location = new System.Drawing.Point(138, 352);
            this.taikhoan_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.taikhoan_txt.Name = "taikhoan_txt";
            this.taikhoan_txt.ReadOnly = true;
            this.taikhoan_txt.Size = new System.Drawing.Size(143, 27);
            this.taikhoan_txt.TabIndex = 28;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(20, 309);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(162, 34);
            this.label7.TabIndex = 29;
            this.label7.Text = "Mức lương:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(271, 306);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(90, 37);
            this.label8.TabIndex = 30;
            this.label8.Text = "Vị Trí:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // vitri_txt
            // 
            this.vitri_txt.BackColor = System.Drawing.Color.White;
            this.vitri_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.vitri_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vitri_txt.Location = new System.Drawing.Point(361, 316);
            this.vitri_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.vitri_txt.Name = "vitri_txt";
            this.vitri_txt.ReadOnly = true;
            this.vitri_txt.Size = new System.Drawing.Size(157, 27);
            this.vitri_txt.TabIndex = 34;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox1.Location = new System.Drawing.Point(29, 420);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(126, 20);
            this.checkBox1.TabIndex = 37;
            this.checkBox1.Text = "Hiển thị mật khẩu";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // thoat_btn
            // 
            this.thoat_btn.BackColor = System.Drawing.SystemColors.Control;
            this.thoat_btn.FlatAppearance.BorderColor = System.Drawing.Color.IndianRed;
            this.thoat_btn.FlatAppearance.BorderSize = 9;
            this.thoat_btn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.thoat_btn.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.thoat_btn.Location = new System.Drawing.Point(391, 485);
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
            this.thaydoi_btn.Location = new System.Drawing.Point(276, 485);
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
            this.ngaysinh_txt.TextChanged += new System.EventHandler(this.textBox12_TextChanged);
            // 
            // luu_btn
            // 
            this.luu_btn.BackColor = System.Drawing.SystemColors.Control;
            this.luu_btn.FlatAppearance.BorderColor = System.Drawing.Color.IndianRed;
            this.luu_btn.FlatAppearance.BorderSize = 9;
            this.luu_btn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.luu_btn.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.luu_btn.Location = new System.Drawing.Point(39, 485);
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
            this.huy_btn.Location = new System.Drawing.Point(154, 485);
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
            this.ngaysinh_dtp.Location = new System.Drawing.Point(361, 186);
            this.ngaysinh_dtp.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ngaysinh_dtp.Name = "ngaysinh_dtp";
            this.ngaysinh_dtp.Size = new System.Drawing.Size(157, 27);
            this.ngaysinh_dtp.TabIndex = 45;
            this.ngaysinh_dtp.Visible = false;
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
            this.gioitinh_cbb.Location = new System.Drawing.Point(361, 139);
            this.gioitinh_cbb.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gioitinh_cbb.Name = "gioitinh_cbb";
            this.gioitinh_cbb.Size = new System.Drawing.Size(160, 27);
            this.gioitinh_cbb.TabIndex = 46;
            this.gioitinh_cbb.Visible = false;
            this.gioitinh_cbb.SelectedIndexChanged += new System.EventHandler(this.gioitinh_cbb_SelectedIndexChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(308, 352);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(216, 125);
            this.pictureBox1.TabIndex = 47;
            this.pictureBox1.TabStop = false;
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
            this.diachi_txt.Size = new System.Drawing.Size(160, 27);
            this.diachi_txt.TabIndex = 49;
            // 
            // vitri_cbb
            // 
            this.vitri_cbb.BackColor = System.Drawing.Color.White;
            this.vitri_cbb.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vitri_cbb.FormattingEnabled = true;
            this.vitri_cbb.Items.AddRange(new object[] {
            " Director",
            " Manager",
            " Supervisor",
            " Accountant",
            " Engineer",
            " Technician",
            " Staff",
            " Intern"});
            this.vitri_cbb.Location = new System.Drawing.Point(361, 314);
            this.vitri_cbb.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.vitri_cbb.Name = "vitri_cbb";
            this.vitri_cbb.Size = new System.Drawing.Size(160, 27);
            this.vitri_cbb.TabIndex = 50;
            this.vitri_cbb.Visible = false;
            // 
            // luong_txt
            // 
            this.luong_txt.BackColor = System.Drawing.Color.White;
            this.luong_txt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.luong_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.luong_txt.Location = new System.Drawing.Point(138, 315);
            this.luong_txt.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.luong_txt.Name = "luong_txt";
            this.luong_txt.ReadOnly = true;
            this.luong_txt.Size = new System.Drawing.Size(109, 27);
            this.luong_txt.TabIndex = 51;
            // 
            // FormProfile
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(540, 556);
            this.Controls.Add(this.luong_txt);
            this.Controls.Add(this.vitri_cbb);
            this.Controls.Add(this.diachi_txt);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.gioitinh_cbb);
            this.Controls.Add(this.ngaysinh_dtp);
            this.Controls.Add(this.huy_btn);
            this.Controls.Add(this.luu_btn);
            this.Controls.Add(this.ngaysinh_txt);
            this.Controls.Add(this.thaydoi_btn);
            this.Controls.Add(this.thoat_btn);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.vitri_txt);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.taikhoan_txt);
            this.Controls.Add(this.matkhau_txt);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.name_txt);
            this.Controls.Add(this.sdt_txt);
            this.Controls.Add(this.gioitinh_txt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox2);
            this.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormProfile";
            this.Text = "FormProfile";
            this.Load += new System.EventHandler(this.FormProfile_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ImageList imageList2;
        private System.Windows.Forms.ImageList imageList3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox gioitinh_txt;
        private System.Windows.Forms.TextBox sdt_txt;
        private System.Windows.Forms.TextBox name_txt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox matkhau_txt;
        private System.Windows.Forms.TextBox taikhoan_txt;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox vitri_txt;
        private CheckBox checkBox1;
        private Button thoat_btn;
        private Button thaydoi_btn;
        private TextBox ngaysinh_txt;
        private Button luu_btn;
        private Button huy_btn;
        private DateTimePicker ngaysinh_dtp;
        private ComboBox gioitinh_cbb;
        private PictureBox pictureBox1;
        private Label label12;
        private TextBox diachi_txt;
        private ComboBox vitri_cbb;
        private TextBox luong_txt;
    }
}