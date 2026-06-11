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
    public partial class Customers : Form
    {
        public Customers()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string constring = "Data Source=DESKTOP-QJCE4JH\\SQLEXPRESS;Initial Catalog=Electric_Vehicle;Integrated Security=True; TrustServerCertificate=true";
            SqlConnection conDataBase = new SqlConnection(constring);
            SqlCommand cmdDataBase = new SqlCommand("SELECT ID, NAME, SURNAME, ADDRESS, AGE, NUMBER, [E-MAIL], PI, VehicleID FROM Customers;", conDataBase);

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

        private void button1_Click(object sender, EventArgs e)
        {
            string constring = "Data Source=DESKTOP-QJCE4JH\\SQLEXPRESS;Initial Catalog=Electric_Vehicle;Integrated Security=True; TrustServerCertificate=true";
            string Query = "INSERT INTO Customers(ID, NAME, SURNAME, ADDRESS, AGE, NUMBER, [E-MAIL], PI, VehicleID) " +
                "VALUES (@ID, @Name, @Surname, @Address, @Age, @Number, @Email, @PI, @VehicleID)";

            using (SqlConnection conDataBase = new SqlConnection(constring))
            {
                using (SqlCommand cmd = new SqlCommand(Query, conDataBase))
                {
                    cmd.Parameters.AddWithValue("@ID", this.txtID.Text);
                    cmd.Parameters.AddWithValue("@Name", this.txtname.Text);
                    cmd.Parameters.AddWithValue("@Surname", this.txtsurname.Text);
                    cmd.Parameters.AddWithValue("@Address", this.txtaddress.Text);
                    cmd.Parameters.AddWithValue("@Age", this.txtage.Text);
                    cmd.Parameters.AddWithValue("@Number", this.txtnumber.Text);
                    cmd.Parameters.AddWithValue("@Email", this.txtmail.Text);
                    cmd.Parameters.AddWithValue("@PI", this.txtPI.Text);
                    cmd.Parameters.AddWithValue("@VehicleID", this.txtVID.Text);

                    try
                    {
                        conDataBase.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Saved");
                        }
                        else
                        {
                            MessageBox.Show("Error occurred while saving data.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string constring = "Data Source=DESKTOP-QJCE4JH\\SQLEXPRESS;Initial Catalog=Electric_Vehicle;Integrated Security=True; TrustServerCertificate=true";
            string Query = "DELETE FROM Customers WHERE ID = @ID";

            using (SqlConnection conDataBase = new SqlConnection(constring))
            {
                using (SqlCommand cmd = new SqlCommand(Query, conDataBase))
                {
                    cmd.Parameters.AddWithValue("@ID", this.txtID.Text);

                    try
                    {
                        conDataBase.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Deleted");
                        }
                        else
                        {
                            MessageBox.Show("No rows were affected. Perhaps the specified ID does not exist.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string constring = "Data Source=DESKTOP-QJCE4JH\\SQLEXPRESS;Initial Catalog=Electric_Vehicle;Integrated Security=True; TrustServerCertificate=true";
            string Query = "UPDATE Customers SET NAME = @Name, SURNAME = @Surname, ADDRESS = @Address, AGE = @Age, NUMBER = @Number, [E-MAIL] = @Email, PI = @PI, VehicleID = @VehicleID WHERE ID = @ID";

            using (SqlConnection conDataBase = new SqlConnection(constring))
            {
                using (SqlCommand cmd = new SqlCommand(Query, conDataBase))
                {
                    cmd.Parameters.AddWithValue("@ID", this.txtID.Text);
                    cmd.Parameters.AddWithValue("@Name", this.txtname.Text);
                    cmd.Parameters.AddWithValue("@Surname", this.txtsurname.Text);
                    cmd.Parameters.AddWithValue("@Address", this.txtaddress.Text);
                    cmd.Parameters.AddWithValue("@Age", this.txtage.Text);
                    cmd.Parameters.AddWithValue("@Number", this.txtnumber.Text);
                    cmd.Parameters.AddWithValue("@Email", this.txtmail.Text);
                    cmd.Parameters.AddWithValue("@PI", this.txtPI.Text);
                    cmd.Parameters.AddWithValue("@VehicleID", this.txtVID.Text);

                    try
                    {
                        conDataBase.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Updated");
                        }
                        else
                        {
                            MessageBox.Show("Error occurred while updating data.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            PaymentInformation paymentInformation = new PaymentInformation();

            paymentInformation.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {

            Login login = new Login();
            login.Show();
            this.Hide();

        }
    }
}
