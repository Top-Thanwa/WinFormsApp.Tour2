namespace WinFormsApp.Tour
{
    partial class FrmEmployee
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
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            dgvEmployee = new DataGridView();
            txtEmpID = new TextBox();
            txtEmpPhone = new TextBox();
            txtSearch = new TextBox();
            txtEmpMail = new TextBox();
            txtEmpName = new TextBox();
            btnOK = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEmployee).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Lime;
            btnAdd.Location = new Point(23, 352);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 38);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "เพิ่มข้อมูล";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Aqua;
            btnEdit.Location = new Point(148, 352);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 38);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "แก้ไข";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(273, 352);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 38);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "ลบ";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Silver;
            btnClear.Location = new Point(148, 424);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 38);
            btnClear.TabIndex = 3;
            btnClear.Text = "เคลียร์";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // dgvEmployee
            // 
            dgvEmployee.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEmployee.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvEmployee.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployee.Location = new Point(457, 103);
            dgvEmployee.Name = "dgvEmployee";
            dgvEmployee.RowHeadersWidth = 51;
            dgvEmployee.Size = new Size(622, 429);
            dgvEmployee.TabIndex = 4;
            dgvEmployee.CellClick += dgvEmployee_CellClick;
            // 
            // txtEmpID
            // 
            txtEmpID.Location = new Point(148, 127);
            txtEmpID.Name = "txtEmpID";
            txtEmpID.ReadOnly = true;
            txtEmpID.Size = new Size(76, 31);
            txtEmpID.TabIndex = 5;
            // 
            // txtEmpPhone
            // 
            txtEmpPhone.Location = new Point(148, 224);
            txtEmpPhone.Name = "txtEmpPhone";
            txtEmpPhone.Size = new Size(237, 31);
            txtEmpPhone.TabIndex = 6;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(534, 44);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(439, 31);
            txtSearch.TabIndex = 7;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // txtEmpMail
            // 
            txtEmpMail.Location = new Point(148, 277);
            txtEmpMail.Name = "txtEmpMail";
            txtEmpMail.Size = new Size(237, 31);
            txtEmpMail.TabIndex = 8;
            // 
            // txtEmpName
            // 
            txtEmpName.Location = new Point(148, 174);
            txtEmpName.Name = "txtEmpName";
            txtEmpName.Size = new Size(237, 31);
            txtEmpName.TabIndex = 9;
            // 
            // btnOK
            // 
            btnOK.BackColor = SystemColors.ActiveCaption;
            btnOK.Location = new Point(979, 42);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(100, 35);
            btnOK.TabIndex = 10;
            btnOK.Text = "ตกลง";
            btnOK.UseVisualStyleBackColor = false;
            btnOK.Click += btnOK_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(467, 47);
            label1.Name = "label1";
            label1.Size = new Size(61, 25);
            label1.TabIndex = 11;
            label1.Text = "ค้นหา :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 127);
            label2.Name = "label2";
            label2.Size = new Size(100, 25);
            label2.TabIndex = 12;
            label2.Text = "รหัสพนักงาน";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(67, 174);
            label3.Name = "label3";
            label3.Size = new Size(70, 25);
            label3.TabIndex = 13;
            label3.Text = "ชื่อ-สกุล";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(33, 227);
            label4.Name = "label4";
            label4.Size = new Size(104, 25);
            label4.TabIndex = 14;
            label4.Text = "เบอร์โทรศัพท์";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(80, 277);
            label5.Name = "label5";
            label5.Size = new Size(57, 25);
            label5.TabIndex = 15;
            label5.Text = "อีเมลล์";
            // 
            // FrmEmployee
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1091, 562);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnOK);
            Controls.Add(txtEmpName);
            Controls.Add(txtEmpMail);
            Controls.Add(txtSearch);
            Controls.Add(txtEmpPhone);
            Controls.Add(txtEmpID);
            Controls.Add(dgvEmployee);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Font = new Font("Leelawadee UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "FrmEmployee";
            Text = "FrmEmployee";
            WindowState = FormWindowState.Maximized;
            Load += FrmEmployee_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEmployee).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClear;
        private DataGridView dgvEmployee;
        private TextBox txtEmpID;
        private TextBox txtEmpPhone;
        private TextBox txtSearch;
        private TextBox txtEmpMail;
        private TextBox txtEmpName;
        private Button btnOK;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}