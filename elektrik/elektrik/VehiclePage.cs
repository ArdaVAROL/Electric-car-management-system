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

namespace elektrik
{
    public partial class VehiclePage : Form
    {
        public VehiclePage()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Vehicle vehicle = new Vehicle
            {
                HP = txtHP.Text,
                Range = txtRange.Text,
                TTC = txtTTC.Text,
                Acceleration = txtAcceleration.Text,
                TS = txtTS.Text,
                EM = txtEM.Text,
                BT = txtBT.Text,
                Length = txtLength.Text,
                Height = txtHeight.Text,
                Drivetrain = txtDrivetrain.Text,
                Battery = txtBattery.Text,
                Voltage = txtVoltage.Text,
                Model = txtmodel.Text
            };

            VehicleRepository repository = new VehicleRepository();
            repository.SaveVehicle(vehicle);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string ID = txtID.Text;

            VehicleRepository repository = new VehicleRepository();
            repository.DeleteVehicle(ID);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Vehicle vehicle = new Vehicle
            {
                HP = txtHP.Text,
                Range = txtRange.Text,
                TTC = txtTTC.Text,
                Acceleration = txtAcceleration.Text,
                TS = txtTS.Text,
                EM = txtEM.Text,
                BT = txtBT.Text,
                Length = txtLength.Text,
                Height = txtHeight.Text,
                Drivetrain = txtDrivetrain.Text,
                Battery = txtBattery.Text,
                Voltage = txtVoltage.Text,
                Model = txtmodel.Text
            };

            VehicleRepository repository = new VehicleRepository();
            repository.UpdateVehicle(vehicle);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string constring = "Data Source=DESKTOP-QJCE4JH\\SQLEXPRESS;Initial Catalog=Electric_Vehicle;Integrated Security=True; TrustServerCertificate=true";
            SqlConnection conDataBase = new SqlConnection(constring);
            SqlCommand cmdDataBase = new SqlCommand("Select * from Vehicles;", conDataBase);

            try
            {
                SqlDataAdapter sda = new SqlDataAdapter();
                sda.SelectCommand = cmdDataBase;
                DataTable dbdataset = new DataTable();
                sda.Fill(dbdataset);
                BindingSource bSource = new BindingSource();
                bSource.DataSource = dbdataset;
                dataGridView1.DataSource = bSource;
                sda.Update(dbdataset);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void txtmodel_TextChanged(object sender, EventArgs e)
        {

        }
    }
}