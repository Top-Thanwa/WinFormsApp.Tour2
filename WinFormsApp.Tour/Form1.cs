namespace WinFormsApp.Tour
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void FrmEmployee_Click(object sender, EventArgs e)
        {
            FrmEmployee frm = new FrmEmployee();
            frm.MdiParent = this;
            frm.Show();
        }

        private void FrmCountry_Click(object sender, EventArgs e)
        {
            FrmCountry frm = new FrmCountry();
            frm.MdiParent = this;
            frm.Show();
        }

        private void FrmTourProgram_Click(object sender, EventArgs e)
        {
            FrmTourProgram frm = new FrmTourProgram();
            frm.MdiParent = this;
            frm.Show();
        }

        private void FrmTourPackage_Click(object sender, EventArgs e)
        {
            FrmTourPackage frm = new FrmTourPackage();
            frm.MdiParent = this;
            frm.Show();
        }

        private void FrmBooking_Click(object sender, EventArgs e)
        {
            FrmBooking frm = new FrmBooking();
            frm.MdiParent = this;
            frm.Show();
        }
    }
}
