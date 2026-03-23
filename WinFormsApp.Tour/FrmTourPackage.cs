using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp.Tour
{
    public partial class FrmTourPackage : Form
    {
        public FrmTourPackage()
        {
            InitializeComponent();
        }

        private void FrmTourPackage_Load(object sender, EventArgs e)
        {
            LoadProgram();
            LoadEmployee();
            LoadData();
            cboProgram.SelectedValue = -1;
            cboEmployee.SelectedValue = -1;
        }

        private void LoadData()
        {
            using (SqlConnection conn = new connectDB().SqlStrCon())
            {
                string sql = @"SELECT tp.PackageID, p.ProgramName, e.FullName,
                      tp.DepartureDate, tp.ReturnDate,
                      tp.SinglePrice, tp.DoublePrice, tp.ChildPrice,
                      tp.SeatCapacity,
                      tp.SaleStartDate, tp.SaleEndDate
               FROM TourPackage tp
               JOIN TourProgram p ON tp.ProgramID = p.ProgramID
               JOIN Employee e ON tp.EmployeeID = e.EmployeeID";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPackage.DataSource = dt;
            }
        }

        private void LoadProgram()
        {
            using (SqlConnection conn = new connectDB().SqlStrCon())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT ProgramID, ProgramName FROM TourProgram", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboProgram.DataSource = dt;
                cboProgram.DisplayMember = "ProgramName";
                cboProgram.ValueMember = "ProgramID";
            }
        }

        private void LoadEmployee()
        {
            using (SqlConnection conn = new connectDB().SqlStrCon())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT EmployeeID, FullName FROM Employee", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboEmployee.DataSource = dt;
                cboEmployee.DisplayMember = "FullName";
                cboEmployee.ValueMember = "EmployeeID";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtSingle.Text == "")
            {
                MessageBox.Show("กรุณากรอกราคาห้องเดี่ยว", "แจ้งเตือน");
            }
            else if (txtDouble.Text == "")
            {
                MessageBox.Show("กรุณากรอกราคาห้องคู่", "แจ้งเตือน");
            }
            else if (txtChild.Text == "")
            {
                MessageBox.Show("กรุณากรอกราคาเด็ก", "แจ้งเตือน");
            }
            else if (txtSeat.Text == "")
            {
                MessageBox.Show("กรุณากรอกจำนวนที่นั่ง", "แจ้งเตือน");
            }
            else if (cboProgram.Text == "")
            {
                MessageBox.Show("กรุณาเลือกรายการนำเที่ยว", "แจ้งเตือน");
            }
            else if (cboEmployee.Text == "")
            {
                MessageBox.Show("กรุณาเลือกหัวหน้าทัวร์", "แจ้งเตือน");
            }
            else if (txtPackageID.Text != "")
            {
                MessageBox.Show("ข้อมูลซ้ำ", "แจ้งเตือน");
            }
            else
            {
                using (SqlConnection conn = new connectDB().SqlStrCon())
                {
                    if (conn.State != ConnectionState.Open)
                    {
                        conn.Open();
                    }
                    string sql = @"INSERT INTO TourPackage
                (DepartureDate, ReturnDate, SinglePrice, DoublePrice, ChildPrice,
                 SeatCapacity, SaleStartDate, SaleEndDate, ProgramID, EmployeeID)
                VALUES (@d1,@d2,@s,@d,@c,@seat,@ss,@se,@pid,@eid)";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@d1", dtpStart.Value);
                    cmd.Parameters.AddWithValue("@d2", dtpEnd.Value);
                    cmd.Parameters.AddWithValue("@s", txtSingle.Text);
                    cmd.Parameters.AddWithValue("@d", txtDouble.Text);
                    cmd.Parameters.AddWithValue("@c", txtChild.Text);
                    cmd.Parameters.AddWithValue("@seat", txtSeat.Text);
                    cmd.Parameters.AddWithValue("@ss", dtpSaleStart.Value);
                    cmd.Parameters.AddWithValue("@se", dtpSaleEnd.Value);
                    cmd.Parameters.AddWithValue("@pid", cboProgram.SelectedValue);
                    cmd.Parameters.AddWithValue("@eid", cboEmployee.SelectedValue);

                    cmd.ExecuteNonQuery();
                }

                LoadData();
                ClearForm();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (txtPackageID.Text == "")
            {
                MessageBox.Show("กรุณาเลือกแพคเกจ", "แจ้งเตือน");
            }
            else
            {
                if (txtSingle.Text == "")
                {
                    MessageBox.Show("กรุณากรอกราคาห้องเดี่ยว", "แจ้งเตือน");
                }
                else if (txtDouble.Text == "")
                {
                    MessageBox.Show("กรุณากรอกราคาห้องคู่", "แจ้งเตือน");
                }
                else if (txtChild.Text == "")
                {
                    MessageBox.Show("กรุณากรอกราคาเด็ก", "แจ้งเตือน");
                }
                else if (txtSeat.Text == "")
                {
                    MessageBox.Show("กรุณากรอกจำนวนที่นั่ง", "แจ้งเตือน");
                }
                else if (cboProgram.Text == "")
                {
                    MessageBox.Show("กรุณาเลือกรายการนำเที่ยว", "แจ้งเตือน");
                }
                else if (cboEmployee.Text == "")
                {
                    MessageBox.Show("กรุณาเลือกหัวหน้าทัวร์", "แจ้งเตือน");
                }
                else
                {
                    using (SqlConnection conn = new connectDB().SqlStrCon())
                    {
                        if (conn.State != ConnectionState.Open)
                        {
                            conn.Open();
                        }
                        string sql = @"UPDATE TourPackage SET
                        DepartureDate=@d1,
                        ReturnDate=@d2,
                        SinglePrice=@s,
                        DoublePrice=@d,
                        ChildPrice=@c,
                        SeatCapacity=@seat,
                        SaleStartDate=@ss,
                        SaleEndDate=@se,
                        ProgramID=@pid,
                        EmployeeID=@eid
                        WHERE PackageID=@id";

                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@id", txtPackageID.Text);
                        cmd.Parameters.AddWithValue("@d1", dtpStart.Value);
                        cmd.Parameters.AddWithValue("@d2", dtpEnd.Value);
                        cmd.Parameters.AddWithValue("@s", txtSingle.Text);
                        cmd.Parameters.AddWithValue("@d", txtDouble.Text);
                        cmd.Parameters.AddWithValue("@c", txtChild.Text);
                        cmd.Parameters.AddWithValue("@seat", txtSeat.Text);
                        cmd.Parameters.AddWithValue("@ss", dtpSaleStart.Value);
                        cmd.Parameters.AddWithValue("@se", dtpSaleEnd.Value);
                        cmd.Parameters.AddWithValue("@pid", cboProgram.SelectedValue);
                        cmd.Parameters.AddWithValue("@eid", cboEmployee.SelectedValue);

                        cmd.ExecuteNonQuery();
                    }
                    LoadData();
                    ClearForm();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtPackageID.Text == "") return;

            if (MessageBox.Show("ต้องการลบหรือไม่?", "ยืนยัน",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new connectDB().SqlStrCon())
                {
                    if (conn.State != ConnectionState.Open)
                    {
                        conn.Open();
                    }
                    string sql = "DELETE FROM TourPackage WHERE PackageID=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", txtPackageID.Text);
                    cmd.ExecuteNonQuery();
                }

                LoadData();
                ClearForm();
            }
        }

        private void dgvPackage_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.RowIndex < 0) return;

                DataGridViewRow row = dgvPackage.Rows[e.RowIndex];

                txtPackageID.Text = row.Cells[0].Value.ToString();
                cboProgram.Text = row.Cells[1].Value.ToString();
                cboEmployee.Text = row.Cells[2].Value.ToString();

                // ต้องแก้ LoadData ให้ SELECT ฟิลด์พวกนี้ด้วยก่อน
                dtpStart.Value = Convert.ToDateTime(row.Cells[3].Value);
                dtpEnd.Value = Convert.ToDateTime(row.Cells[4].Value);

                txtSingle.Text = row.Cells[5].Value.ToString();
                txtDouble.Text = row.Cells[6].Value.ToString();
                txtChild.Text = row.Cells[7].Value.ToString();
                txtSeat.Text = row.Cells[8].Value.ToString();

                dtpSaleStart.Value = Convert.ToDateTime(row.Cells[9].Value);
                dtpSaleEnd.Value = Convert.ToDateTime(row.Cells[10].Value);
            }
        }

        private void SearchPackage(string keyword)
        {
            using (SqlConnection conn = new connectDB().SqlStrCon())
            {
                string sql = @"SELECT tp.PackageID, p.ProgramName, e.FullName,
                      tp.DepartureDate, tp.ReturnDate,
                      tp.SinglePrice, tp.DoublePrice, tp.ChildPrice,
                      tp.SeatCapacity,
                      tp.SaleStartDate, tp.SaleEndDate
               FROM TourPackage tp
               JOIN TourProgram p ON tp.ProgramID = p.ProgramID
               JOIN Employee e ON tp.EmployeeID = e.EmployeeID
                WHERE p.ProgramName LIKE @kw";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPackage.DataSource = dt;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchPackage(txtSearch.Text);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtPackageID.Clear();
            txtSingle.Clear();
            txtDouble.Clear();
            txtChild.Clear();
            txtSeat.Clear();
            cboProgram.SelectedValue = -1;
            cboEmployee.SelectedValue = -1;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchPackage(txtSearch.Text);
        }
    }
}
