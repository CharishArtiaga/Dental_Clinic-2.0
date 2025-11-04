using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dental_Clinic_2._0
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }
        public void loadform(object Form)
        {
            if (this.panel1.Controls.Count > 0)
                this.panel1.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.panel1.Controls.Add(f);
            this.panel1.Tag = f;
            f.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            loadform(new Home_1());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            loadform(new Schedule());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            loadform(new Services());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            loadform(new Patients());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            loadform(new Dentist());
        }

        private void button6_Click(object sender, EventArgs e)
        {
            loadform(new Inventory());
        }
    }
}
