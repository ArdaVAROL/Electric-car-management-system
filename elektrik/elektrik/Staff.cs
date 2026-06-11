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
    public partial class Staff : Form
    {

        public Staff()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string constring = "Data Source=DESKTOP-QJCE4JH\\SQLEXPRESS;Initial Catalog=Electric_Vehicle;Integrated Security=True; TrustServerCertificate=true";
            SqlConnection conDataBase = new SqlConnection(constring);
            SqlCommand cmdDataBase = new SqlCommand("Select * from Employers;", conDataBase);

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

        private void Staff_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string constring = "Data Source=DESKTOP-QJCE4JH\\SQLEXPRESS;Initial Catalog=Electric_Vehicle;Integrated Security=True; TrustServerCertificate=true";
            string Query = "INSERT INTO Employers(ID, NAME, SURNAME, AGE, BP, BD, EDUCATION, EXPERIENCE, PHONE, DEPARTMENT, [E-MAIL], ADDRESS) " +
               "VALUES (@ID, @Name, @Surname, @Age, @BP, @BD, @Education, @Experience, @Phone, @Department, @Email, @Address)";

            using (SqlConnection conDataBase = new SqlConnection(constring))
            {
                using (SqlCommand cmd = new SqlCommand(Query, conDataBase))
                {
                    DateTime birthDate = dtdate.Value;
                    cmd.Parameters.AddWithValue("@ID", this.txtID.Text);
                    cmd.Parameters.AddWithValue("@Name", this.txtname.Text);
                    cmd.Parameters.AddWithValue("@Surname", this.txtsurname.Text);
                    cmd.Parameters.AddWithValue("@Age", this.txtage.Text);
                    cmd.Parameters.AddWithValue("@BP", this.txtpb.Text);
                    cmd.Parameters.AddWithValue("@BD", birthDate);
                    cmd.Parameters.AddWithValue("@Education", this.txtedu.Text);
                    cmd.Parameters.AddWithValue("@Experience", this.txtexp.Text);
                    cmd.Parameters.AddWithValue("@Phone", this.txtphone.Text);
                    cmd.Parameters.AddWithValue("@Department", this.txtdep.Text);
                    cmd.Parameters.AddWithValue("@Email", this.txtemail.Text);
                    cmd.Parameters.AddWithValue("@Address", this.txtaddress.Text);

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

        private void button3_Click(object sender, EventArgs e)
        {
            string constring = "Data Source=DESKTOP-QJCE4JH\\SQLEXPRESS;Initial Catalog=Electric_Vehicle;Integrated Security=True; TrustServerCertificate=true";
            string Query = "UPDATE Employers SET NAME = @Name, SURNAME = @Surname, AGE = @Age, BP = @BP, BD = @BD, EDUCATION = @Education, EXPERIENCE = @Experience, PHONE = @Phone, DEPARTMENT = @Department, [E-MAIL] = @Email, ADDRESS = @Address WHERE ID = @ID";

            using (SqlConnection conDataBase = new SqlConnection(constring))
            {
                using (SqlCommand cmd = new SqlCommand(Query, conDataBase))
                {
                    DateTime birthDate = dtdate.Value;
                    cmd.Parameters.AddWithValue("@ID", this.txtID.Text);
                    cmd.Parameters.AddWithValue("@Name", this.txtname.Text);
                    cmd.Parameters.AddWithValue("@Surname", this.txtsurname.Text);
                    cmd.Parameters.AddWithValue("@Age", this.txtage.Text);
                    cmd.Parameters.AddWithValue("@BP", this.txtpb.Text);
                    cmd.Parameters.AddWithValue("@BD", birthDate);
                    cmd.Parameters.AddWithValue("@Education", this.txtedu.Text);
                    cmd.Parameters.AddWithValue("@Experience", this.txtexp.Text);
                    cmd.Parameters.AddWithValue("@Phone", this.txtphone.Text);
                    cmd.Parameters.AddWithValue("@Department", this.txtdep.Text);
                    cmd.Parameters.AddWithValue("@Email", this.txtemail.Text);
                    cmd.Parameters.AddWithValue("@Address", this.txtaddress.Text);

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

        private void button2_Click(object sender, EventArgs e)
        {
            string constring = "Data Source=DESKTOP-QJCE4JH\\SQLEXPRESS;Initial Catalog=Electric_Vehicle;Integrated Security=True; TrustServerCertificate=true";
            string Query = "DELETE FROM Employers WHERE ID = @ID";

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

        private void button5_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }
    }
}