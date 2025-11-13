using System.Windows.Forms;

namespace LTHDT
{
    partial class FormThemKhachHang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormThemKhachHang));
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.mota_rtxt = new System.Windows.Forms.RichTextBox();
            this.thoat_btn = new System.Windows.Forms.Button();
            this.name_txt = new System.Windows.Forms.TextBox();
            this.sdt_txt = new System.Windows.Forms.TextBox();
            this.gioitinh_cbb = new System.Windows.Forms.ComboBox();
            this.them_btn = new System.Windows.Forms.Button();
            this.ngaysinh_dtp = new System.Windows.Forms.DateTimePicker();
            this.diachi_txt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.id_txt = new System.Windows.Forms.TextBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(319, 111);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(117, 27);
            this.label4.TabIndex = 42;
            this.label4.Text = "Họ Tên:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(299, 160);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(131, 27);
            this.label7.TabIndex = 43;
            this.label7.Text = "Giới Tính:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(293, 208);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 27);
            this.label1.TabIndex = 44;
            this.label1.Text = "Ngày Sinh:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(83, 308);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(104, 34);
            this.label5.TabIndex = 47;
            this.label5.Text = "Mô Tả:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(137, 9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(356, 42);
            this.label6.TabIndex = 48;
            this.label6.Text = "ĐĂNG KÝ KHÁCH HÀNG";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(256, 254);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(185, 34);
            this.label8.TabIndex = 49;
            this.label8.Text = "Số Điện Thoại:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(321, 305);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(132, 34);
            this.label9.TabIndex = 50;
            this.label9.Text = "Địa Chỉ:";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mota_rtxt
            // 
            this.mota_rtxt.Location = new System.Drawing.Point(77, 360);
            this.mota_rtxt.Name = "mota_rtxt";
            this.mota_rtxt.Size = new System.Drawing.Size(517, 186);
            this.mota_rtxt.TabIndex = 52;
            this.mota_rtxt.Text = "";
            // 
            // thoat_btn
            // 
            this.thoat_btn.BackColor = System.Drawing.SystemColors.Control;
            this.thoat_btn.FlatAppearance.BorderColor = System.Drawing.Color.IndianRed;
            this.thoat_btn.FlatAppearance.BorderSize = 9;
            this.thoat_btn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.thoat_btn.Font = new System.Drawing.Font("Times New Roman", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.thoat_btn.Location = new System.Drawing.Point(492, 568);
            this.thoat_btn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.thoat_btn.Name = "thoat_btn";
            this.thoat_btn.Size = new System.Drawing.Size(103, 45);
            this.thoat_btn.TabIndex = 55;
            this.thoat_btn.Text = "Thoát";
            this.thoat_btn.UseVisualStyleBackColor = false;
            this.thoat_btn.Click += new System.EventHandler(this.thoat_btn_Click_1);
            // 
            // name_txt
            // 
            this.name_txt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.name_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name_txt.Location = new System.Drawing.Point(426, 108);
            this.name_txt.Multiline = true;
            this.name_txt.Name = "name_txt";
            this.name_txt.Size = new System.Drawing.Size(168, 30);
            this.name_txt.TabIndex = 57;
            // 
            // sdt_txt
            // 
            this.sdt_txt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sdt_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sdt_txt.Location = new System.Drawing.Point(425, 254);
            this.sdt_txt.Multiline = true;
            this.sdt_txt.Name = "sdt_txt";
            this.sdt_txt.Size = new System.Drawing.Size(168, 30);
            this.sdt_txt.TabIndex = 66;
            // 
            // gioitinh_cbb
            // 
            this.gioitinh_cbb.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
            this.gioitinh_cbb.Location = new System.Drawing.Point(425, 157);
            this.gioitinh_cbb.Name = "gioitinh_cbb";
            this.gioitinh_cbb.Size = new System.Drawing.Size(169, 30);
            this.gioitinh_cbb.TabIndex = 67;
            // 
            // them_btn
            // 
            this.them_btn.BackColor = System.Drawing.SystemColors.Control;
            this.them_btn.FlatAppearance.BorderColor = System.Drawing.Color.IndianRed;
            this.them_btn.FlatAppearance.BorderSize = 9;
            this.them_btn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.them_btn.Font = new System.Drawing.Font("Times New Roman", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.them_btn.Location = new System.Drawing.Point(358, 568);
            this.them_btn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.them_btn.Name = "them_btn";
            this.them_btn.Size = new System.Drawing.Size(103, 45);
            this.them_btn.TabIndex = 68;
            this.them_btn.Text = "Thêm";
            this.them_btn.UseVisualStyleBackColor = false;
            this.them_btn.Click += new System.EventHandler(this.them_btn_Click);
            // 
            // ngaysinh_dtp
            // 
            this.ngaysinh_dtp.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ngaysinh_dtp.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.ngaysinh_dtp.Location = new System.Drawing.Point(425, 205);
            this.ngaysinh_dtp.Name = "ngaysinh_dtp";
            this.ngaysinh_dtp.Size = new System.Drawing.Size(169, 30);
            this.ngaysinh_dtp.TabIndex = 69;
            // 
            // diachi_txt
            // 
            this.diachi_txt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.diachi_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.diachi_txt.Location = new System.Drawing.Point(425, 305);
            this.diachi_txt.Multiline = true;
            this.diachi_txt.Name = "diachi_txt";
            this.diachi_txt.Size = new System.Drawing.Size(168, 30);
            this.diachi_txt.TabIndex = 70;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(239, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(203, 27);
            this.label2.TabIndex = 71;
            this.label2.Text = "Mã Khách Hàng:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // id_txt
            // 
            this.id_txt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.id_txt.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.id_txt.Location = new System.Drawing.Point(425, 61);
            this.id_txt.Multiline = true;
            this.id_txt.Name = "id_txt";
            this.id_txt.Size = new System.Drawing.Size(168, 30);
            this.id_txt.TabIndex = 72;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.BackgroundImage")));
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox2.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.InitialImage")));
            this.pictureBox2.Location = new System.Drawing.Point(77, 61);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(137, 174);
            this.pictureBox2.TabIndex = 75;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click_1);
            // 
            // FormThemKhachHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(631, 627);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.id_txt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.diachi_txt);
            this.Controls.Add(this.ngaysinh_dtp);
            this.Controls.Add(this.them_btn);
            this.Controls.Add(this.gioitinh_cbb);
            this.Controls.Add(this.sdt_txt);
            this.Controls.Add(this.name_txt);
            this.Controls.Add(this.thoat_btn);
            this.Controls.Add(this.mota_rtxt);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label4);
            this.Name = "FormThemKhachHang";
            this.Text = "ProductInfo";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.RichTextBox mota_rtxt;
        private System.Windows.Forms.Button thoat_btn;
        private System.Windows.Forms.TextBox name_txt;
        private System.Windows.Forms.TextBox sdt_txt;
        private System.Windows.Forms.ComboBox gioitinh_cbb;
        private System.Windows.Forms.Button them_btn;
        private DateTimePicker ngaysinh_dtp;
        private TextBox diachi_txt;
        private Label label2;
        private TextBox id_txt;
        private PictureBox pictureBox2;
    }
}