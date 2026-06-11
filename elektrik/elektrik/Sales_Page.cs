using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace elektrik
{
    public partial class Sales_Page : Form
    {
        public Sales_Page()
        {
            InitializeComponent();
        }

        private void Sales_Page_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            IT_Page page = new IT_Page();
            page.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            VehiclePage vehicle = new VehiclePage();
            vehicle.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Customers customers = new Customers(); 
            customers.Show();
            this.Hide();
        }
    }
}
