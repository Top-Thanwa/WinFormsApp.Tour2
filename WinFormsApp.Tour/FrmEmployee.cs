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
using System.Xml.Linq;

namespace WinFormsApp.Tour
{
    public partial class FrmEmployee : Form
    {
        public FrmEmployee()
        {
            InitializeComponent();
        }

        private void InsertEmployee()
        {
            if (txtEmpName.Text == "")
            {
                MessageBox.Show("กรุณากรอกข้อมูลชื่อพนักงาน", "แจ้งเตือน");
            }
            else if (txtEmpPhone.Text == "")
            {
                MessageBox.Show("กรุณากรอกเบอร์โทรศัพท์", "แจ้งเตือน");
            }
            else if (txtEmpMail.Text == "")
            {
                MessageBox.Show("กรุณากรอกอีเมลล์", "แจ้งเตือน");
            }
            else if (txtEmpID.Text != "")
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
                    string sql = "INSERT INTO Employee (FullName, PhoneNumber, Email) VALUES (@name,@phone,@email)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", txtEmpName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtEmpPhone.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmpMail.Text);
                    cmd.ExecuteNonQuery();
                    ClearEmp();
                    LoadData();
                }
            }
        }

        private void UpdateEmployee()
        {
            if (txtEmpID.Text == "")
            {
                MessageBox.Show("กรุณาเลือกพนักงาน", "แจ้งเตือน");
            }
            else
            {
                if (txtEmpName.Text == "")
                {
                    MessageBox.Show("กรุณากรอกข้อมูลชื่อพนักงาน", "แจ้งเตือน");
                }
                else if (txtEmpPhone.Text == "")
                {
                    MessageBox.Show("กรุณากรอกเบอร์โทรศัพท์", "แจ้งเตือน");
                }
                else if (txtEmpMail.Text == "")
                {
                    MessageBox.Show("กรุณากรอกอีเมลล์", "แจ้งเตือน");
                }
                else
                {
                    using (SqlConnection conn = new connectDB().SqlStrCon())
                    {
                        if (conn.State != ConnectionState.Open)
                        {
                            conn.Open();
                        }
                        string sql = "UPDATE Employee SET FullName=@name, PhoneNumber=@phone, Email=@email WHERE EmployeeID=@id";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@id", txtEmpID.Text);
                        cmd.Parameters.AddWithValue("@name", txtEmpName.Text);
                        cmd.Parameters.AddWithValue("@phone", txtEmpPhone.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmpMail.Text);
                        cmd.ExecuteNonQuery();
                        ClearEmp();
                        LoadData();
                    }
                }
            }
        }

        private void DeleteEmployee()
        {
            if (txtEmpID.Text == "") return;

            if (MessageBox.Show("ต้องการลบหรือไม่?", "ยืนยัน",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new connectDB().SqlStrCon())
                {
                    if (conn.State != ConnectionState.Open)
                    {
                        conn.Open();
                    }
                    string sql = "DELETE FROM Employee WHERE EmployeeID=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", txtEmpID.Text);
                    cmd.ExecuteNonQuery();
                    ClearEmp();
                    LoadData();
                }
            }
        }

        private void LoadData()
        {
            using (SqlConnection conn = new connectDB().SqlStrCon())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Employee", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvEmployee.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            InsertEmployee();
        }

        private void dgvEmployee_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtEmpID.Text = dgvEmployee.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtEmpName.Text = dgvEmployee.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtEmpPhone.Text = dgvEmployee.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtEmpMail.Text = dgvEmployee.Rows[e.RowIndex].Cells[3].Value.ToString();
        }

        private void FrmEmployee_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void SearchEmployee(string keyword)
        {
            using (SqlConnection conn = new connectDB().SqlStrCon())
            {
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }
                string sql = "SELECT * FROM Employee WHERE FullName LIKE @name";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@name", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvEmployee.DataSource = dt;
            }
        }

        private void ClearEmp()
        {
            txtEmpID.Clear();
            txtEmpName.Clear();
            txtEmpPhone.Clear();
            txtEmpMail.Clear();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SearchEmployee(txtSearch.Text);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            UpdateEmployee();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteEmployee();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearEmp();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchEmployee(txtSearch.Text);
        }
    }
}
