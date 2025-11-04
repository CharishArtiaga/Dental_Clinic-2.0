using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dental_Clinic_2._0
{
    public partial class Home_1 : Form
    {
        public string ConnectionString = "Data Source=LAPTOP-JU8PB4S6\\SQLEXPRESS;Initial Catalog=dental_clinic;Integrated Security=True;";
        public Home_1()
        {
            InitializeComponent();
            loadProductInfo();
        }

        private void loadProductInfo()
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();
            SqlCommand comm = new SqlCommand("Select * from tbl_patient", conn);
            SqlDataReader reader = comm.ExecuteReader();
            dataGridView1.Rows.Clear();
            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader["Patient_ID"].ToString(),
                    reader["FisrtName"].ToString(), reader["MiddleName"].ToString(),
                    reader["LastName"].ToString(), reader["Gender"].ToString(),
                    reader["Birthdate"].ToString(),reader["[Contact_No.]    "].ToString(), 
                    reader["Address"].ToString());
            }
            conn.Close();
            textBox2.Text = dataGridView1.Rows.Count.ToString();
        }
        private void button8_Click(object sender, EventArgs e)
        {
            Add_Patients add_Patients = new Add_Patients();
            add_Patients.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            loadProductInfo();
        }
    }
}
