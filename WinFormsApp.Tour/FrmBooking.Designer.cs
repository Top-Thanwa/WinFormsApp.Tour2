namespace WinFormsApp.Tour
{
    partial class FrmBooking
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
            txtBookingID = new TextBox();
            cboPackage = new ComboBox();
            txtNameTH = new TextBox();
            txtNameEN = new TextBox();
            txtPassport = new TextBox();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            rdoSingle = new RadioButton();
            rdoDouble = new RadioButton();
            groupBox1 = new GroupBox();
            cboTravelerType = new ComboBox();
            txtPrice = new TextBox();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            dgvBooking = new DataGridView();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            label10 = new Label();
            btnSearch = new Button();
            txtSearch = new TextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooking).BeginInit();
            SuspendLayout();
            // 
            // txtBookingID
            // 
            txtBookingID.Location = new Point(58, 43);
            txtBookingID.Name = "txtBookingID";
            txtBookingID.ReadOnly = true;
            txtBookingID.Size = new Size(113, 31);
            txtBookingID.TabIndex = 0;
            // 
            // cboPackage
            // 
            cboPackage.FormattingEnabled = true;
            cboPackage.Location = new Point(205, 43);
            cboPackage.Name = "cboPackage";
            cboPackage.Size = new Size(121, 33);
            cboPackage.TabIndex = 1;
            cboPackage.SelectedIndexChanged += cboPackage_SelectedIndexChanged;
            // 
            // txtNameTH
            // 
            txtNameTH.Location = new Point(58, 106);
            txtNameTH.Name = "txtNameTH";
            txtNameTH.Size = new Size(385, 31);
            txtNameTH.TabIndex = 2;
            // 
            // txtNameEN
            // 
            txtNameEN.Location = new Point(58, 168);
            txtNameEN.Name = "txtNameEN";
            txtNameEN.Size = new Size(385, 31);
            txtNameEN.TabIndex = 3;
            // 
            // txtPassport
            // 
            txtPassport.Location = new Point(484, 106);
            txtPassport.Name = "txtPassport";
            txtPassport.Size = new Size(238, 31);
            txtPassport.TabIndex = 4;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(484, 168);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(238, 31);
            txtPhone.TabIndex = 5;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(58, 230);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(465, 31);
            txtEmail.TabIndex = 6;
            // 
            // rdoSingle
            // 
            rdoSingle.AutoSize = true;
            rdoSingle.Checked = true;
            rdoSingle.Location = new Point(30, 41);
            rdoSingle.Name = "rdoSingle";
            rdoSingle.Size = new Size(93, 29);
            rdoSingle.TabIndex = 7;
            rdoSingle.TabStop = true;
            rdoSingle.Text = "ห้องเดี่ยว";
            rdoSingle.UseVisualStyleBackColor = true;
            rdoSingle.CheckedChanged += rdoSingle_CheckedChanged;
            // 
            // rdoDouble
            // 
            rdoDouble.AutoSize = true;
            rdoDouble.Location = new Point(30, 76);
            rdoDouble.Name = "rdoDouble";
            rdoDouble.Size = new Size(71, 29);
            rdoDouble.TabIndex = 8;
            rdoDouble.TabStop = true;
            rdoDouble.Text = "ห้องคู่";
            rdoDouble.UseVisualStyleBackColor = true;
            rdoDouble.CheckedChanged += rdoDouble_CheckedChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdoSingle);
            groupBox1.Controls.Add(rdoDouble);
            groupBox1.Location = new Point(783, 72);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(171, 120);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "ประเภทห้อง";
            // 
            // cboTravelerType
            // 
            cboTravelerType.FormattingEnabled = true;
            cboTravelerType.Location = new Point(571, 230);
            cboTravelerType.Name = "cboTravelerType";
            cboTravelerType.Size = new Size(151, 33);
            cboTravelerType.TabIndex = 10;
            cboTravelerType.SelectedIndexChanged += cboTravelerType_SelectedIndexChanged;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(783, 232);
            txtPrice.Name = "txtPrice";
            txtPrice.ReadOnly = true;
            txtPrice.Size = new Size(210, 31);
            txtPrice.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(192, 15);
            label2.Name = "label2";
            label2.Size = new Size(101, 25);
            label2.TabIndex = 47;
            label2.Text = "รหัสแพคเกจ ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(46, 15);
            label1.Name = "label1";
            label1.Size = new Size(93, 25);
            label1.TabIndex = 48;
            label1.Text = "รหัสการจอง";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(46, 78);
            label3.Name = "label3";
            label3.Size = new Size(99, 25);
            label3.TabIndex = 49;
            label3.Text = "ชื่อ-นามสกุล";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(46, 140);
            label4.Name = "label4";
            label4.Size = new Size(185, 25);
            label4.TabIndex = 50;
            label4.Text = "ชื่อ-นามสกุลภาษาอังกฤษ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(46, 202);
            label5.Name = "label5";
            label5.Size = new Size(61, 25);
            label5.TabIndex = 51;
            label5.Text = "E-mail";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(469, 78);
            label6.Name = "label6";
            label6.Size = new Size(144, 25);
            label6.TabIndex = 52;
            label6.Text = "หมายเลขพาสปอร์ต";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(469, 140);
            label7.Name = "label7";
            label7.Size = new Size(71, 25);
            label7.TabIndex = 53;
            label7.Text = "เบอร์โทร";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(746, 202);
            label8.Name = "label8";
            label8.Size = new Size(157, 25);
            label8.TabIndex = 54;
            label8.Text = "ราคาแพคเกจที่ซื้อจริง";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(553, 202);
            label9.Name = "label9";
            label9.Size = new Size(75, 25);
            label9.TabIndex = 55;
            label9.Text = "ผู้เดินทาง";
            // 
            // dgvBooking
            // 
            dgvBooking.AllowUserToAddRows = false;
            dgvBooking.AllowUserToDeleteRows = false;
            dgvBooking.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBooking.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooking.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooking.Location = new Point(12, 321);
            dgvBooking.Name = "dgvBooking";
            dgvBooking.ReadOnly = true;
            dgvBooking.RowHeadersWidth = 51;
            dgvBooking.Size = new Size(1004, 332);
            dgvBooking.TabIndex = 56;
            dgvBooking.CellClick += dgvBooking_CellClick;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Lime;
            btnAdd.Location = new Point(371, 277);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 38);
            btnAdd.TabIndex = 57;
            btnAdd.Text = "เพิ่มข้อมูล";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Aqua;
            btnEdit.Location = new Point(471, 277);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 38);
            btnEdit.TabIndex = 58;
            btnEdit.Text = "แก้ไข";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(571, 277);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 38);
            btnDelete.TabIndex = 59;
            btnDelete.Text = "ลบ";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Silver;
            btnClear.Location = new Point(913, 26);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 38);
            btnClear.TabIndex = 60;
            btnClear.Text = "เคลียร์";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Leelawadee UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(358, 3);
            label10.Name = "label10";
            label10.Size = new Size(207, 23);
            label10.TabIndex = 63;
            label10.Text = "ชื่อแพคเกจที่ต้องการค้นหา";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ActiveCaption;
            btnSearch.Location = new Point(836, 27);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(71, 36);
            btnSearch.TabIndex = 62;
            btnSearch.Text = "ตกลง";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(415, 29);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(415, 31);
            txtSearch.TabIndex = 61;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // FrmBooking
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1028, 665);
            Controls.Add(label10);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(dgvBooking);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(txtPrice);
            Controls.Add(cboTravelerType);
            Controls.Add(groupBox1);
            Controls.Add(txtEmail);
            Controls.Add(txtPhone);
            Controls.Add(txtPassport);
            Controls.Add(txtNameEN);
            Controls.Add(txtNameTH);
            Controls.Add(cboPackage);
            Controls.Add(txtBookingID);
            Font = new Font("Leelawadee UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "FrmBooking";
            Text = "FrmBooking";
            WindowState = FormWindowState.Maximized;
            Load += FrmBooking_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooking).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBookingID;
        private ComboBox cboPackage;
        private TextBox txtNameTH;
        private TextBox txtNameEN;
        private TextBox txtPassport;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private RadioButton rdoSingle;
        private RadioButton rdoDouble;
        private GroupBox groupBox1;
        private ComboBox cboTravelerType;
        private TextBox txtPrice;
        private Label label2;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private DataGridView dgvBooking;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClear;
        private Label label10;
        private Button btnSearch;
        private TextBox txtSearch;
    }
}