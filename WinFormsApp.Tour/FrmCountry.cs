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
    public partial class FrmCountry : Form
    {
        public FrmCountry()
        {
            InitializeComponent();
        }

        private void InsertCountry()
        {
            if (txtCountryName.Text == "")
            {
                MessageBox.Show("กรุณากรอกข้อมูลชื่อประเทศ", "แจ้งเตือน");
            }
            else if (txtCountryID.Text != "")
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
                    string sql = "INSERT INTO Country (CountryName) VALUES (@name)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", txtCountryName.Text);
                    cmd.ExecuteNonQuery();
                    txtCountryID.Clear();
                    txtCountryName.Clear();
                    LoadData();
                }
            }
        }

        private void UpdateCountry()
        {
            if (txtCountryName.Text != "")
            {
                using (SqlConnection conn = new connectDB().SqlStrCon())
                {
                    if (conn.State != ConnectionState.Open)
                    {
                        conn.Open();
                    }
                    string sql = "UPDATE Country SET CountryName=@name WHERE CountryID=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", txtCountryID.Text);
                    cmd.Parameters.AddWithValue("@name", txtCountryName.Text);
                    cmd.ExecuteNonQuery();
                    txtCountryID.Clear();
                    txtCountryName.Clear();
                    LoadData();
                }
            }
            else if (txtCountryID.Text == "") 
            { 
                MessageBox.Show("กรุณาเลือกประเทศ", "แจ้งเตือน"); 
            }
            else MessageBox.Show("กรุณากรอกข้อมูลชื่อประเทศ", "แจ้งเตือน");
        }

        private void DeleteCountry()
        {
            if (txtCountryID.Text == "") return;

            if (MessageBox.Show("ต้องการลบหรือไม่?", "ยืนยัน",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new connectDB().SqlStrCon())
                {
                    if (conn.State != ConnectionState.Open)
                    {
                        conn.Open();
                    }
                    string sql = "DELETE FROM Country WHERE CountryID=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", txtCountryID.Text);
                    cmd.ExecuteNonQuery();
                    txtCountryID.Clear();
                    txtCountryName.Clear();
                    LoadData();
                }
            }
        }

        private void LoadData()
        {
            using (SqlConnection conn = new connectDB().SqlStrCon())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Country", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvCountry.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            InsertCountry();
        }

        private void dgvCountry_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCountryID.Text = dgvCountry.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtCountryName.Text = dgvCountry.Rows[e.RowIndex].Cells[1].Value.ToString();
        }

        private void FrmCountry_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void SearchCountry(string keyword)
        {
            using (SqlConnection conn = new connectDB().SqlStrCon())
            {
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }
                string sql = "SELECT * FROM Country WHERE CountryName LIKE @name";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@name", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvCountry.DataSource = dt;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SearchCountry(txtSearch.Text);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteCountry();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCountryID.Clear();
            txtCountryName.Clear();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            UpdateCountry();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchCountry(txtSearch.Text);
        }
    }
}
