using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace WinFormsApp.Tour
{
    public partial class FrmBooking : Form
    {
        public FrmBooking()
        {
            InitializeComponent();
        }

        private void FrmBooking_Load(object sender, EventArgs e)
        {
            dgvBooking.AutoGenerateColumns = true;

            LoadPackage();
            LoadBooking();

            cboPackage.SelectedIndex = -1;
            cboTravelerType.Items.Add("Adult");
            cboTravelerType.Items.Add("Child");
            cboTravelerType.SelectedIndex = -1;

            rdoDouble.Checked = true;

            txtPrice.ReadOnly = true;
        }

        // ================= โหลด Package =================
        private void LoadPackage()
        {
            using (SqlConnection conn = new connectDB().SqlStrCon())
            {
                string sql = @"SELECT tp.PackageID,
                    p.ProgramName + ' (' + CONVERT(varchar, tp.DepartureDate, 103) + ')' AS PackageName
                    FROM TourPackage tp
                    JOIN TourProgram p ON tp.ProgramID = p.ProgramID";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboPackage.DataSource = dt;
                cboPackage.DisplayMember = "PackageID";
                cboPackage.ValueMember = "PackageID";
            }
        }

        // ================= โหลด Booking =================
        private void LoadBooking()
        {
            using (SqlConnection conn = new connectDB().SqlStrCon())
            {
                string sql = @"SELECT 
                        b.BookingID,
                        b.PackageID,
                        p.ProgramName,
                        b.FullNameTH,
                        b.FullNameEN,
                        b.PassportNumber,
                        b.PhoneNumber,
                        b.Email,
                        b.BookingDate,
                        b.SingleRoom,
                        b.TravelerType,
                        b.ActualPrice
                    FROM PackageBooking b
                    LEFT JOIN TourPackage tp ON b.PackageID = tp.PackageID
                    LEFT JOIN TourProgram p ON tp.ProgramID = p.ProgramID";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBooking.DataSource = dt;


                ConfigureGridColumns();
            }
        }

        // new helper method to tune column sizes
        private void ConfigureGridColumns()
        {
            if (dgvBooking.Columns.Count == 0) return;

            //Option B(alternative): make all columns fill the grid and control relative sizes

            dgvBooking.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooking.Columns["ProgramName"].FillWeight = 200;
            dgvBooking.Columns["FullNameTH"].FillWeight = 150;
            dgvBooking.Columns["FullNameEN"].FillWeight = 150;
            dgvBooking.Columns["Email"].FillWeight = 150;
            dgvBooking.Columns["BookingID"].FillWeight = 80;
        }

        // ================= คำนวณราคา =================
        private void CalculatePrice()
        {
            if (cboPackage.SelectedValue == null || cboTravelerType.Text == "") return;

            using (SqlConnection conn = new connectDB().SqlStrCon())
            {

                string sql = @"SELECT SinglePrice, DoublePrice, ChildPrice 
                               FROM TourPackage WHERE PackageID=@id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", cboPackage.SelectedValue);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    decimal price = 0;

                    if (cboTravelerType.Text == "Adult")
                    {
                        if (rdoSingle.Checked)
                            price = Convert.ToDecimal(dr["SinglePrice"]);
                        else
                            price = Convert.ToDecimal(dr["DoublePrice"]);
                    }
                    else
                    {
                        price = Convert.ToDecimal(dr["ChildPrice"]);
                    }

                    txtPrice.Text = price.ToString();
                }
            }
        }

        // ================= เพิ่ม =================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("กรุณาเลือกแพคเกจและประเภทผู้เดินทางก่อน");
                return;
            }
            using (SqlConnection conn = new connectDB().SqlStrCon())
            {
                

                string sql = @"INSERT INTO PackageBooking
                (PackageID, FullNameTH, FullNameEN, PassportNumber,
                 PhoneNumber, Email, SingleRoom, TravelerType, ActualPrice)
                VALUES (@pid,@th,@en,@pass,@phone,@email,@room,@type,@price)";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@pid", cboPackage.SelectedValue);
                cmd.Parameters.AddWithValue("@th", txtNameTH.Text);
                cmd.Parameters.AddWithValue("@en", txtNameEN.Text);
                cmd.Parameters.AddWithValue("@pass", txtPassport.Text);
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@room", rdoSingle.Checked);
                cmd.Parameters.AddWithValue("@type", cboTravelerType.Text);
                cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(txtPrice.Text));

                cmd.ExecuteNonQuery();
            }

            LoadBooking();
            ClearForm();
        }

        // ================= แก้ไข =================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (txtBookingID.Text == "") return;

            using (SqlConnection conn = new connectDB().SqlStrCon())
            {
                

                string sql = @"UPDATE PackageBooking SET
                    PackageID=@pid,
                    FullNameTH=@th,
                    FullNameEN=@en,
                    PassportNumber=@pass,
                    PhoneNumber=@phone,
                    Email=@email,
                    SingleRoom=@room,
                    TravelerType=@type,
                    ActualPrice=@price
                WHERE BookingID=@id";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", txtBookingID.Text);
                cmd.Parameters.AddWithValue("@pid", cboPackage.SelectedValue);
                cmd.Parameters.AddWithValue("@th", txtNameTH.Text);
                cmd.Parameters.AddWithValue("@en", txtNameEN.Text);
                cmd.Parameters.AddWithValue("@pass", txtPassport.Text);
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@room", rdoSingle.Checked);
                cmd.Parameters.AddWithValue("@type", cboTravelerType.Text);
                cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(txtPrice.Text));

                cmd.ExecuteNonQuery();
            }

            LoadBooking();
            ClearForm();
        }

        // ================= ลบ =================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtBookingID.Text == "") return;

            if (MessageBox.Show("ต้องการลบหรือไม่?", "ยืนยัน",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new connectDB().SqlStrCon())
                {
                    

                    string sql = "DELETE FROM PackageBooking WHERE BookingID=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", txtBookingID.Text);

                    cmd.ExecuteNonQuery();
                }

                LoadBooking();
                ClearForm();
            }
        }

        // ================= คลิกตาราง =================
        private void dgvBooking_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvBooking.Rows[e.RowIndex];

            txtBookingID.Text = row.Cells["BookingID"].Value.ToString();
            cboPackage.SelectedValue = row.Cells["PackageID"].Value;

            txtNameTH.Text = row.Cells["FullNameTH"].Value.ToString();
            txtNameEN.Text = row.Cells["FullNameEN"].Value.ToString();
            txtPassport.Text = row.Cells["PassportNumber"].Value.ToString();
            txtPhone.Text = row.Cells["PhoneNumber"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();

            cboTravelerType.Text = row.Cells["TravelerType"].Value.ToString();
            txtPrice.Text = row.Cells["ActualPrice"].Value.ToString();

            bool isSingle = Convert.ToBoolean(row.Cells["SingleRoom"].Value);
            rdoSingle.Checked = isSingle;
            rdoDouble.Checked = !isSingle;
        }

        // ================= Clear =================
        private void ClearForm()
        {
            txtBookingID.Clear();
            txtNameTH.Clear();
            txtNameEN.Clear();
            txtPassport.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtPrice.Clear();

            cboPackage.SelectedIndex = -1;
            cboTravelerType.SelectedIndex = -1;
            rdoDouble.Checked = true;
        }

        // ================= Event =================
        private void cboPackage_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculatePrice();
        }

        private void cboTravelerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculatePrice();
        }

        private void rdoSingle_CheckedChanged(object sender, EventArgs e)
        {
            CalculatePrice();
        }

        private void rdoDouble_CheckedChanged(object sender, EventArgs e)
        {
            CalculatePrice();
        }

        // ================= Search =================
        private void Search(string keyword)
        {
            using (SqlConnection conn = new connectDB().SqlStrCon())
            {
                string sql = @"SELECT 
                        b.BookingID,
                        b.PackageID,
                        p.ProgramName,
                        b.FullNameTH,
                        b.FullNameEN,
                        b.PassportNumber,
                        b.PhoneNumber,
                        b.Email,
                        b.BookingDate,
                        b.SingleRoom,
                        b.TravelerType,
                        b.ActualPrice
                    FROM PackageBooking b
                    LEFT JOIN TourPackage tp ON b.PackageID = tp.PackageID
                    LEFT JOIN TourProgram p ON tp.ProgramID = p.ProgramID
                    WHERE p.ProgramName LIKE @kw OR @kw = ''";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBooking.DataSource = dt;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Search(txtSearch.Text);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            Search(txtSearch.Text);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            txtSearch.Clear();
            LoadBooking();
        }
    }
}