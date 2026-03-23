namespace WinFormsApp.Tour
{
    partial class FrmCountry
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
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnOK = new Button();
            txtCountryName = new TextBox();
            txtSearch = new TextBox();
            txtCountryID = new TextBox();
            dgvCountry = new DataGridView();
            btnClear = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCountry).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 183);
            label3.Name = "label3";
            label3.Size = new Size(83, 25);
            label3.TabIndex = 29;
            label3.Text = "ชื่อประเทศ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 136);
            label2.Name = "label2";
            label2.Size = new Size(91, 25);
            label2.TabIndex = 28;
            label2.Text = "รหัสประเทศ";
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
            // txtCountryName
            // 
            txtCountryName.Location = new Point(123, 183);
            txtCountryName.Name = "txtCountryName";
            txtCountryName.Size = new Size(237, 31);
            txtCountryName.TabIndex = 25;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(483, 38);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(439, 31);
            txtSearch.TabIndex = 23;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // txtCountryID
            // 
            txtCountryID.Location = new Point(123, 136);
            txtCountryID.Name = "txtCountryID";
            txtCountryID.ReadOnly = true;
            txtCountryID.Size = new Size(76, 31);
            txtCountryID.TabIndex = 21;
            // 
            // dgvCountry
            // 
            dgvCountry.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCountry.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvCountry.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCountry.Location = new Point(416, 112);
            dgvCountry.Name = "dgvCountry";
            dgvCountry.RowHeadersWidth = 51;
            dgvCountry.Size = new Size(713, 469);
            dgvCountry.TabIndex = 20;
            dgvCountry.CellClick += dgvCountry_CellClick;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Silver;
            btnClear.Location = new Point(151, 328);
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
            btnDelete.Location = new Point(269, 256);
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
            btnEdit.Location = new Point(151, 256);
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
            btnAdd.Location = new Point(26, 256);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 38);
            btnAdd.TabIndex = 16;
            btnAdd.Text = "เพิ่มข้อมูล";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // FrmCountry
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1141, 602);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnOK);
            Controls.Add(txtCountryName);
            Controls.Add(txtSearch);
            Controls.Add(txtCountryID);
            Controls.Add(dgvCountry);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Font = new Font("Leelawadee UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "FrmCountry";
            Text = "FrmCountry";
            WindowState = FormWindowState.Maximized;
            Load += FrmCountry_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCountry).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnOK;
        private TextBox txtCountryName;
        private TextBox txtSearch;
        private TextBox txtCountryID;
        private DataGridView dgvCountry;
        private Button btnClear;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
    }
}