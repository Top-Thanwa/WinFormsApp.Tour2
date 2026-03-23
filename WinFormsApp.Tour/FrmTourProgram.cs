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
    public partial class FrmTourProgram : Form
    {
        public FrmTourProgram()
        {
            InitializeComponent();
        }

        private void InsertProgram()
        {
            if (txtProgramName.Text == "")
            {
                MessageBox.Show("กรุณากรอกชื่อรายการ", "แจ้งเตือน");
            }
            else if (txtDesc.Text == "")
            {
                MessageBox.Show("กรุณากรอกรายละเอียด", "แจ้งเตือน");
            }
            else if (txtTerm.Text == "")
            {
                MessageBox.Show("กรุณากรอกเงื่อนไข", "แจ้งเตือน");
            }
            else if (txtFile.Text == "")
            {
                MessageBox.Show("กรุณากรอกไฟล์รายการ", "แจ้งเตือน");
            }
            else if (txtProgramID.Text != "")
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
                    string sql = "INSERT INTO TourProgram " +
                        "(ProgramName, Description, TermsAndConditions, ItineraryFile) " +
                        "VALUES (@n,@d,@t,@f)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@n", txtProgramName.Text);
                    cmd.Parameters.AddWithValue("@d", txtDesc.Text);
                    cmd.Parameters.AddWithValue("@t", txtTerm.Text);
                    cmd.Parameters.AddWithValue("@f", txtFile.Text);
                    cmd.ExecuteNonQuery();
                    LoadData();
                    ClearProgram();
                }
            }
        }

        private void UpdateProgram()
        {
            if (txtProgramID.Text == "")
            {
                MessageBox.Show("กรุณาเลือกรายการ", "แจ้งเตือน");
            }
            else
            {
                if (txtProgramName.Text == "")
                {
                    MessageBox.Show("กรุณากรอกชื่อรายการ", "แจ้งเตือน");
                }
                else if (txtDesc.Text == "")
                {
                    MessageBox.Show("กรุณากรอกรายละเอียด", "แจ้งเตือน");
                }
                else if (txtTerm.Text == "")
                {
                    MessageBox.Show("กรุณากรอกเงื่อนไข", "แจ้งเตือน");
                }
                else if (txtFile.Text == "")
                {
                    MessageBox.Show("กรุณากรอกไฟล์รายการ", "แจ้งเตือน");
                }
                else
                {
                    using (SqlConnection conn = new connectDB().SqlStrCon())
                    {
                        if (conn.State != ConnectionState.Open)
                        {
                            conn.Open();
                        }
                        string sql = @"UPDATE TourProgram SET ProgramName=@n,Description=@d,TermsAndConditions=@t,ItineraryFile=@f WHERE ProgramID=@id";

                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@id", txtProgramID.Text);
                        cmd.Parameters.AddWithValue("@n", txtProgramName.Text);
                        cmd.Parameters.AddWithValue("@d", txtDesc.Text);
                        cmd.Parameters.AddWithValue("@t", txtTerm.Text);
                        cmd.Parameters.AddWithValue("@f", txtFile.Text);
                        cmd.ExecuteNonQuery();
                        LoadData();
                        ClearProgram();
                    }
                }
            }
        }

        private void DeleteProgram()
        {
            if (txtProgramID.Text == "") return;

            if (MessageBox.Show("ต้องการลบหรือไม่?", "ยืนยัน",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new connectDB().SqlStrCon())
                {
                    if (conn.State != ConnectionState.Open)
                    {
                        conn.Open();
                    }
                    string sql = "DELETE FROM TourProgram WHERE ProgramID=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", txtProgramID.Text);
                    cmd.ExecuteNonQuery();
                    LoadData();
                    ClearProgram();
                }
            }
        }

        private void LoadData()
        {
            using (SqlConnection conn = new connectDB().SqlStrCon())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TourProgram", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProgram.DataSource = dt;
            }
        }

        private void FrmTourProgram_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void ClearProgram()
        {
            txtProgramID.Clear();
            txtProgramName.Clear();
            txtDesc.Clear();
            txtTerm.Clear();
            txtFile.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            InsertProgram();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            UpdateProgram();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteProgram();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearProgram();
        }

        private void SearchProgram(string keyword)
        {
            using (SqlConnection conn = new connectDB().SqlStrCon())
            {
                string sql = "SELECT * FROM TourProgram WHERE ProgramName LIKE @kw";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProgram.DataSource = dt;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SearchProgram(txtSearch.Text);
        }

        private void dgvProgram_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtProgramID.Text = dgvProgram.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtProgramName.Text = dgvProgram.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtDesc.Text = dgvProgram.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtTerm.Text = dgvProgram.Rows[e.RowIndex].Cells[3].Value.ToString();
                txtFile.Text = dgvProgram.Rows[e.RowIndex].Cells[4].Value.ToString();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchProgram(txtSearch.Text);
        }
    }
}
