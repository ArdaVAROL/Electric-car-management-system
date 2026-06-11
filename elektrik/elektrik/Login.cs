using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Diagnostics;
using System.Data.SqlTypes;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sql;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Net.Mime.MediaTypeNames;
using System.Security.Policy;


namespace elektrik
{
    public partial class Login : Form
    {
        string connectionString = "Data Source=DESKTOP-QJCE4JH\\SQLEXPRESS;Initial Catalog=Electric_Vehicle;Integrated Security=True; TrustServerCertificate=true";

        public Login()
        {
            InitializeComponent();

        }




        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string loginQuery = "SELECT * FROM Login WHERE Username=@Username AND Password=@Password";



            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(loginQuery, connection);
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            
                            int userId = Convert.ToInt32(reader["ID"]);
                            string departmentQuery = "SELECT Department FROM Employers WHERE ID=@id";

                            
                            reader.Close();

                            using (SqlCommand departmentCommand = new SqlCommand(departmentQuery, connection))
                            {
                                departmentCommand.Parameters.AddWithValue("@id", userId);

                                using (SqlDataReader departmentReader = departmentCommand.ExecuteReader())
                                {
                                    if (departmentReader.Read())
                                    {
                                        string department = departmentReader["Department"].ToString();

                                       
                                        switch (department)
                                        {
                                            case "IT":
                                                IT_Form_Page itForm = new IT_Form_Page();
                                                itForm.Show();
                                                this.Hide();
                                                break;
                                            case "Manager":
                                                Manager_Page manager = new Manager_Page();
                                                manager.Show();
                                                this.Hide();
                                                break;
                                            case "Salesman":
                                                Sales_Page staff = new Sales_Page();
                                                staff.Show();
                                                this.Hide();
                                                break;
                                           
                                            default:
                                                MessageBox.Show("Undefined department!");
                                                break;
                                        }
                                    }
                                    else
                                    {
                                        MessageBox.Show("User's department not found.");
                                    }
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("The user's details are incorrect!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }

                }
            }
        }

            private void Login_Load(object sender, EventArgs e)
            {

            }

            private void button2_Click(object sender, EventArgs e)
            {
                this.Close();
            }
        }
    } 

