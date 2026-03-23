namespace WinFormsApp.Tour
{
    partial class FrmTourPackage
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
            txtSeat = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnSearch = new Button();
            txtSingle = new TextBox();
            txtChild = new TextBox();
            txtSearch = new TextBox();
            txtDouble = new TextBox();
            txtPackageID = new TextBox();
            dgvPackage = new DataGridView();
            btnClear = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            cboProgram = new ComboBox();
            cboEmployee = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            dtpStart = new DateTimePicker();
            dtpEnd = new DateTimePicker();
            dtpSaleStart = new DateTimePicker();
            dtpSaleEnd = new DateTimePicker();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPackage).BeginInit();
            SuspendLayout();
            // 
            // txtSeat
            // 
            txtSeat.Location = new Point(192, 238);
            txtSeat.Name = "txtSeat";
            txtSeat.Size = new Size(69, 31);
            txtSeat.TabIndex = 51;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(82, 238);
            label6.Name = "label6";
            label6.Size = new Size(93, 25);
            label6.TabIndex = 50;
            label6.Text = "จํานวนที่นั่ง ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(104, 196);
            label5.Name = "label5";
            label5.Size = new Size(71, 25);
            label5.TabIndex = 49;
            label5.Text = "ราคาเด็ก";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(91, 146);
            label4.Name = "label4";
            label4.Size = new Size(84, 25);
            label4.TabIndex = 48;
            label4.Text = "ราคาห้องคู่";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(69, 102);
            label3.Name = "label3";
            label3.Size = new Size(106, 25);
            label3.TabIndex = 47;
            label3.Text = "ราคาห้องเดี่ยว";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(85, 50);
            label2.Name = "label2";
            label2.Size = new Size(101, 25);
            label2.TabIndex = 46;
            label2.Text = "รหัสแพคเกจ ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(506, 46);
            label1.Name = "label1";
            label1.Size = new Size(61, 25);
            label1.TabIndex = 45;
            label1.Text = "ค้นหา :";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ActiveCaption;
            btnSearch.Location = new Point(960, 44);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 35);
            btnSearch.TabIndex = 44;
            btnSearch.Text = "ตกลง";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSingle
            // 
            txtSingle.Location = new Point(192, 102);
            txtSingle.Name = "txtSingle";
            txtSingle.Size = new Size(127, 31);
            txtSingle.TabIndex = 43;
            // 
            // txtChild
            // 
            txtChild.Location = new Point(192, 196);
            txtChild.Name = "txtChild";
            txtChild.Size = new Size(127, 31);
            txtChild.TabIndex = 42;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(583, 46);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(371, 31);
            txtSearch.TabIndex = 41;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // txtDouble
            // 
            txtDouble.Location = new Point(192, 146);
            txtDouble.Name = "txtDouble";
            txtDouble.Size = new Size(127, 31);
            txtDouble.TabIndex = 40;
            // 
            // txtPackageID
            // 
            txtPackageID.Location = new Point(192, 49);
            txtPackageID.Name = "txtPackageID";
            txtPackageID.ReadOnly = true;
            txtPackageID.Size = new Size(80, 31);
            txtPackageID.TabIndex = 39;
            // 
            // dgvPackage
            // 
            dgvPackage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPackage.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvPackage.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPackage.Location = new Point(506, 91);
            dgvPackage.Name = "dgvPackage";
            dgvPackage.RowHeadersWidth = 51;
            dgvPackage.Size = new Size(569, 573);
            dgvPackage.TabIndex = 38;
            dgvPackage.CellClick += dgvPackage_CellClick;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Silver;
            btnClear.Location = new Point(192, 656);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 38);
            btnClear.TabIndex = 37;
            btnClear.Text = "เคลียร์";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(322, 595);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 38);
            btnDelete.TabIndex = 36;
            btnDelete.Text = "ลบ";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Aqua;
            btnEdit.Location = new Point(192, 595);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 38);
            btnEdit.TabIndex = 35;
            btnEdit.Text = "แก้ไข";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Lime;
            btnAdd.Location = new Point(69, 595);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 38);
            btnAdd.TabIndex = 34;
            btnAdd.Text = "เพิ่มข้อมูล";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // cboProgram
            // 
            cboProgram.FormattingEnabled = true;
            cboProgram.Location = new Point(192, 289);
            cboProgram.Name = "cboProgram";
            cboProgram.Size = new Size(208, 33);
            cboProgram.TabIndex = 52;
            // 
            // cboEmployee
            // 
            cboEmployee.FormattingEnabled = true;
            cboEmployee.Location = new Point(192, 339);
            cboEmployee.Name = "cboEmployee";
            cboEmployee.Size = new Size(208, 33);
            cboEmployee.TabIndex = 53;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(60, 289);
            label7.Name = "label7";
            label7.Size = new Size(115, 25);
            label7.TabIndex = 54;
            label7.Text = "รายการนําเที่ยว";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(82, 339);
            label8.Name = "label8";
            label8.Size = new Size(93, 25);
            label8.TabIndex = 55;
            label8.Text = "หัวหน้าทัวร์ ";
            // 
            // dtpStart
            // 
            dtpStart.Location = new Point(192, 389);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(250, 31);
            dtpStart.TabIndex = 56;
            // 
            // dtpEnd
            // 
            dtpEnd.Location = new Point(192, 435);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(250, 31);
            dtpEnd.TabIndex = 57;
            // 
            // dtpSaleStart
            // 
            dtpSaleStart.Location = new Point(192, 487);
            dtpSaleStart.Name = "dtpSaleStart";
            dtpSaleStart.Size = new Size(250, 31);
            dtpSaleStart.TabIndex = 58;
            // 
            // dtpSaleEnd
            // 
            dtpSaleEnd.Location = new Point(192, 534);
            dtpSaleEnd.Name = "dtpSaleEnd";
            dtpSaleEnd.Size = new Size(250, 31);
            dtpSaleEnd.TabIndex = 59;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(53, 395);
            label9.Name = "label9";
            label9.Size = new Size(122, 25);
            label9.TabIndex = 60;
            label9.Text = "วันที่เริ่มเดินทาง ";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(103, 441);
            label10.Name = "label10";
            label10.Size = new Size(72, 25);
            label10.TabIndex = 61;
            label10.Text = "วันที่กลับ";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(56, 492);
            label11.Name = "label11";
            label11.Size = new Size(119, 25);
            label11.TabIndex = 62;
            label11.Text = "วันที่เริ่มเปิดขาบ";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(85, 539);
            label12.Name = "label12";
            label12.Size = new Size(90, 25);
            label12.TabIndex = 63;
            label12.Text = "วันที่ปิดขาย";
            // 
            // FrmTourPackage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1098, 715);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(dtpSaleEnd);
            Controls.Add(dtpSaleStart);
            Controls.Add(dtpEnd);
            Controls.Add(dtpStart);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(cboEmployee);
            Controls.Add(cboProgram);
            Controls.Add(txtSeat);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSearch);
            Controls.Add(txtSingle);
            Controls.Add(txtChild);
            Controls.Add(txtSearch);
            Controls.Add(txtDouble);
            Controls.Add(txtPackageID);
            Controls.Add(dgvPackage);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Font = new Font("Leelawadee UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "FrmTourPackage";
            Text = "FrmTourPackage";
            WindowState = FormWindowState.Maximized;
            Load += FrmTourPackage_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPackage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSeat;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnSearch;
        private TextBox txtSingle;
        private TextBox txtChild;
        private TextBox txtSearch;
        private TextBox txtDouble;
        private TextBox txtPackageID;
        private DataGridView dgvPackage;
        private Button btnClear;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private ComboBox cboProgram;
        private ComboBox cboEmployee;
        private Label label7;
        private Label label8;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private DateTimePicker dtpSaleStart;
        private DateTimePicker dtpSaleEnd;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
    }
}