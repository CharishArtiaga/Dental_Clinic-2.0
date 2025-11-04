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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Dental_Clinic_2._0
{
    public partial class Add_Patients : Form
    {
        public string ConnectionString = "Data Source=LAPTOP-JU8PB4S6\\SQLEXPRESS;Initial Catalog=dental_clinic;Integrated Security=True;";
        public Add_Patients()
        {
            InitializeComponent();

            comboBox1.Items.Clear();
            comboBox1.Items.Add("Male");
            comboBox1.Items.Add("Female");
            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();

            SqlCommand comm = new SqlCommand("Insert into tbl_Patient(FirstName,MiddleName,LastName,Gender,Birthdate,[Contact_No.],Address)" +
                "values (@FirstName,@MiddleName,@LastName,@Gender,@Birthdate,@[Contact_No.])", conn);
            comm.Parameters.AddWithValue("@FirstName", textBox1.Text);
            comm.Parameters.AddWithValue("@MiddleName", textBox2.Text);
            comm.Parameters.AddWithValue("@LastName", textBox3.Text);
            comm.Parameters.AddWithValue("@Gender", comboBox1.Text);
            comm.Parameters.AddWithValue("@Birthdate", dateTimePicker1.Value);
            comm.Parameters.AddWithValue("@[Contact_No.]",textBox6.Text);
            
            
            comm.ExecuteNonQuery();
            MessageBox.Show("Adding Succes");
            conn.Close();
            this.Close();


        }
    }
}
