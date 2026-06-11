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
    public partial class PaymentInformation : Form
    {
        public PaymentInformation()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string constring = "Data Source=DESKTOP-QJCE4JH\\SQLEXPRESS;Initial Catalog=Electric_Vehicle;Integrated Security=True; TrustServerCertificate=true";
            SqlConnection conDataBase = new SqlConnection(constring);
            SqlCommand cmdDataBase = new SqlCommand("Select * from PaymentInformation;", conDataBase);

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
            string Query = "INSERT INTO PaymentInformation(ID, CustomerID, Name, CCN, ED, Cvv) " +
                           "VALUES (@ID, @CustomerID, @Name, @CCN, @ED, @Cvv)";

            using (SqlConnection conDataBase = new SqlConnection(constring))
            {
                using (SqlCommand cmd = new SqlCommand(Query, conDataBase))
                {
                    cmd.Parameters.AddWithValue("@ID", this.txtID.Text);
                    cmd.Parameters.AddWithValue("@CustomerID", this.txtCustomerID.Text);
                    cmd.Parameters.AddWithValue("@Name", this.txtname.Text);
                    cmd.Parameters.AddWithValue("@CCN", this.txtCCN.Text);
                    cmd.Parameters.AddWithValue("@ED", this.txtED.Text);
                    cmd.Parameters.AddWithValue("@Cvv", this.txtCVV.Text);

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
            string Query = "DELETE FROM PaymentInformation WHERE ID = @ID";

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
            string Query = "UPDATE PaymentInformation SET CustomerID = @CustomerID, Name = @Name, CCN = @CCN, ED = @ED, Cvv = @Cvv WHERE ID = @ID";

            using (SqlConnection conDataBase = new SqlConnection(constring))
            {
                using (SqlCommand cmd = new SqlCommand(Query, conDataBase))
                {
                    cmd.Parameters.AddWithValue("@ID", this.txtID.Text);
                    cmd.Parameters.AddWithValue("@CustomerID", this.txtCustomerID.Text);
                    cmd.Parameters.AddWithValue("@Name", this.txtname.Text);
                    cmd.Parameters.AddWithValue("@CCN", this.txtCCN.Text);
                    cmd.Parameters.AddWithValue("@ED", this.txtED.Text);
                    cmd.Parameters.AddWithValue("@Cvv", this.txtCVV.Text);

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
            Customers login = new Customers();
            login.Show();
            this.Hide();
        }
    }
}
