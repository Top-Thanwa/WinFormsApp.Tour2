namespace WinFormsApp.Tour
{
    partial class FrmTourProgram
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
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnOK = new Button();
            txtProgramName = new TextBox();
            txtTerm = new TextBox();
            txtSearch = new TextBox();
            txtDesc = new TextBox();
            txtProgramID = new TextBox();
            dgvProgram = new DataGridView();
            btnClear = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            label6 = new Label();
            txtFile = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvProgram).BeginInit();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(97, 326);
            label5.Name = "label5";
            label5.Size = new Size(60, 25);
            label5.TabIndex = 31;
            label5.Text = "เงื่อนไข";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(70, 195);
            label4.Name = "label4";
            label4.Size = new Size(87, 25);
            label4.TabIndex = 30;
            label4.Text = "รายละเอียด";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(76, 148);
            label3.Name = "label3";
            label3.Size = new Size(84, 25);
            label3.TabIndex = 29;
            label3.Text = "ชื่อรายการ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 103);
            label2.Name = "label2";
            label2.Size = new Size(144, 25);
            label2.TabIndex = 28;
            label2.Text = "รหัสรายการนำเที่ยว";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(416, 41);
            label1.Name = "label1";
            label1.Size = new Size(61, 25);
            label1.TabIndex = 27;
            label1.Text = "ค้นหา :";
            // 
            // btnOK
            // 
            btnOK.BackColor = SystemColors.ActiveCaption;
            btnOK.Location = new Point(928, 36);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(100, 35);
            btnOK.TabIndex = 26;
            btnOK.Text = "ตกลง";
            btnOK.UseVisualStyleBackColor = false;
            btnOK.Click += btnOK_Click;
            // 
            // txtProgramName
            // 
            txtProgramName.Location = new Point(166, 145);
            txtProgramName.Name = "txtProgramName";
            txtProgramName.Size = new Size(204, 31);
            txtProgramName.TabIndex = 25;
            // 
            // txtTerm
            // 
            txtTerm.Location = new Point(163, 326);
            txtTerm.Multiline = true;
            txtTerm.Name = "txtTerm";
            txtTerm.Size = new Size(220, 108);
            txtTerm.TabIndex = 24;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(483, 38);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(439, 31);
            txtSearch.TabIndex = 23;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // txtDesc
            // 
            txtDesc.Location = new Point(163, 195);
            txtDesc.Multiline = true;
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new Size(220, 122);
            txtDesc.TabIndex = 22;
            // 
            // txtProgramID
            // 
            txtProgramID.Location = new Point(166, 97);
            txtProgramID.Name = "txtProgramID";
            txtProgramID.ReadOnly = true;
            txtProgramID.Size = new Size(80, 31);
            txtProgramID.TabIndex = 21;
            // 
            // dgvProgram
            // 
            dgvProgram.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProgram.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvProgram.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProgram.Location = new Point(406, 97);
            dgvProgram.Name = "dgvProgram";
            dgvProgram.RowHeadersWidth = 51;
            dgvProgram.Size = new Size(663, 492);
            dgvProgram.TabIndex = 20;
            dgvProgram.CellClick += dgvProgram_CellClick;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Silver;
            btnClear.Location = new Point(152, 575);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 38);
            btnClear.TabIndex = 19;
            btnClear.Text = "เคลียร์";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(276, 513);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 38);
            btnDelete.TabIndex = 18;
            btnDelete.Text = "ลบ";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Aqua;
            btnEdit.Location = new Point(152, 513);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 38);
            btnEdit.TabIndex = 17;
            btnEdit.Text = "แก้ไข";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Lime;
            btnAdd.Location = new Point(31, 513);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 38);
            btnAdd.TabIndex = 16;
            btnAdd.Text = "เพิ่มข้อมูล";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(65, 449);
            label6.Name = "label6";
            label6.Size = new Size(92, 25);
            label6.TabIndex = 32;
            label6.Text = "ไฟล์รายการ";
            // 
            // txtFile
            // 
            txtFile.Location = new Point(163, 449);
            txtFile.Name = "txtFile";
            txtFile.Size = new Size(207, 31);
            txtFile.TabIndex = 33;
            // 
            // FrmTourProgram
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1081, 625);
            Controls.Add(txtFile);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnOK);
            Controls.Add(txtProgramName);
            Controls.Add(txtTerm);
            Controls.Add(txtSearch);
            Controls.Add(txtDesc);
            Controls.Add(txtProgramID);
            Controls.Add(dgvProgram);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Font = new Font("Leelawadee UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ControlText;
            Margin = new Padding(4);
            Name = "FrmTourProgram";
            Text = "FrmTourProgram";
            WindowState = FormWindowState.Maximized;
            Load += FrmTourProgram_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProgram).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnOK;
        private TextBox txtProgramName;
        private TextBox txtTerm;
        private TextBox txtSearch;
        private TextBox txtDesc;
        private TextBox txtProgramID;
        private DataGridView dgvProgram;
        private Button btnClear;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private Label label6;
        private TextBox txtFile;
    }
}