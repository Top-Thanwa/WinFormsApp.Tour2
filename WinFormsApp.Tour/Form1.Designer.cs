namespace WinFormsApp.Tour
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            จดการขอลพนกงานToolStripMenuItem = new ToolStripMenuItem();
            FrmEmployee = new ToolStripMenuItem();
            FrmCountry = new ToolStripMenuItem();
            FrmTourProgram = new ToolStripMenuItem();
            FrmTourPackage = new ToolStripMenuItem();
            FrmBooking = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { จดการขอลพนกงานToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(992, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // จดการขอลพนกงานToolStripMenuItem
            // 
            จดการขอลพนกงานToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { FrmEmployee, FrmCountry, FrmTourProgram, FrmTourPackage, FrmBooking });
            จดการขอลพนกงานToolStripMenuItem.Name = "จดการขอลพนกงานToolStripMenuItem";
            จดการขอลพนกงานToolStripMenuItem.Size = new Size(87, 24);
            จดการขอลพนกงานToolStripMenuItem.Text = "จัดการข้อูล";
            // 
            // FrmEmployee
            // 
            FrmEmployee.Name = "FrmEmployee";
            FrmEmployee.Size = new Size(255, 26);
            FrmEmployee.Text = "ข้อมูลพนักงาน";
            FrmEmployee.Click += FrmEmployee_Click;
            // 
            // FrmCountry
            // 
            FrmCountry.Name = "FrmCountry";
            FrmCountry.Size = new Size(255, 26);
            FrmCountry.Text = "ข้อมูลประเทศ";
            FrmCountry.Click += FrmCountry_Click;
            // 
            // FrmTourProgram
            // 
            FrmTourProgram.Name = "FrmTourProgram";
            FrmTourProgram.Size = new Size(255, 26);
            FrmTourProgram.Text = "ข้อมูลรายการนำเที่ยว";
            FrmTourProgram.Click += FrmTourProgram_Click;
            // 
            // FrmTourPackage
            // 
            FrmTourPackage.Name = "FrmTourPackage";
            FrmTourPackage.Size = new Size(255, 26);
            FrmTourPackage.Text = "ข้อมูลแพคเกจทัวร์";
            FrmTourPackage.Click += FrmTourPackage_Click;
            // 
            // FrmBooking
            // 
            FrmBooking.Name = "FrmBooking";
            FrmBooking.Size = new Size(255, 26);
            FrmBooking.Text = "ข้อมูลการซื้อแพคเกจนำเที่ยว";
            FrmBooking.Click += FrmBooking_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(992, 525);
            Controls.Add(menuStrip1);
            Font = new Font("Leelawadee UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Main";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem จดการขอลพนกงานToolStripMenuItem;
        private ToolStripMenuItem FrmEmployee;
        private ToolStripMenuItem FrmCountry;
        private ToolStripMenuItem FrmTourProgram;
        private ToolStripMenuItem FrmTourPackage;
        private ToolStripMenuItem FrmBooking;
    }
}
