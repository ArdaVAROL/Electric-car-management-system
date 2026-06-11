using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace elektrik
{
    
    public class VehicleRepository
    {
        private string constring = "Data Source=DESKTOP-QJCE4JH\\SQLEXPRESS;Initial Catalog=Electric_Vehicle;Integrated Security=True; TrustServerCertificate=true";

        public void SaveVehicle(Vehicle vehicle)
        {
            string Query = "INSERT INTO Vehicles(HP, Range, TTC, ACCELERATION, TS, EM, BT, LENGTH, HEIGHT, DRIVETRAIN, BATTERY, VOLTAGE, Model) " +
                           "VALUES (@HP, @Range, @TTC, @Acceleration, @TS, @EM, @BT, @Length, @Height, @Drivetrain, @Battery, @Voltage, @Model)";

            using (SqlConnection conDataBase = new SqlConnection(constring))
            {
                using (SqlCommand cmd = new SqlCommand(Query, conDataBase))
                {
                    cmd.Parameters.AddWithValue("@HP", vehicle.HP);
                    cmd.Parameters.AddWithValue("@Range", vehicle.Range);
                    cmd.Parameters.AddWithValue("@TTC", vehicle.TTC);
                    cmd.Parameters.AddWithValue("@Acceleration", vehicle.Acceleration);
                    cmd.Parameters.AddWithValue("@TS", vehicle.TS);
                    cmd.Parameters.AddWithValue("@EM", vehicle.EM);
                    cmd.Parameters.AddWithValue("@BT", vehicle.BT);
                    cmd.Parameters.AddWithValue("@Length", vehicle.Length);
                    cmd.Parameters.AddWithValue("@Height", vehicle.Height);
                    cmd.Parameters.AddWithValue("@Drivetrain", vehicle.Drivetrain);
                    cmd.Parameters.AddWithValue("@Battery", vehicle.Battery);
                    cmd.Parameters.AddWithValue("@Voltage", vehicle.Voltage);
                    cmd.Parameters.AddWithValue("@Model", vehicle.Model);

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
        public void DeleteVehicle(string ID)
        {
            string Query = "DELETE FROM Vehicles WHERE ID = @ID";

            using (SqlConnection conDataBase = new SqlConnection(constring))
            {
                using (SqlCommand cmd = new SqlCommand(Query, conDataBase))
                {
                    cmd.Parameters.AddWithValue("@ID", ID);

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
                            MessageBox.Show("Error occurred while deleting data.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }
        public void UpdateVehicle(Vehicle vehicle)
    {
        string Query = "UPDATE Vehicles SET HP = @HP, Range = @Range, TTC = @TTC, ACCELERATION = @Acceleration, TS = @TS, EM = @EM, BT = @BT, LENGTH = @Length, HEIGHT = @Height, DRIVETRAIN = @Drivetrain, BATTERY = @Battery, VOLTAGE = @Voltage WHERE Model = @Model";

        using (SqlConnection conDataBase = new SqlConnection(constring))
        {
            using (SqlCommand cmd = new SqlCommand(Query, conDataBase))
            {
                cmd.Parameters.AddWithValue("@HP", vehicle.HP);
                cmd.Parameters.AddWithValue("@Range", vehicle.Range);
                cmd.Parameters.AddWithValue("@TTC", vehicle.TTC);
                cmd.Parameters.AddWithValue("@Acceleration", vehicle.Acceleration);
                cmd.Parameters.AddWithValue("@TS", vehicle.TS);
                cmd.Parameters.AddWithValue("@EM", vehicle.EM);
                cmd.Parameters.AddWithValue("@BT", vehicle.BT);
                cmd.Parameters.AddWithValue("@Length", vehicle.Length);
                cmd.Parameters.AddWithValue("@Height", vehicle.Height);
                cmd.Parameters.AddWithValue("@Drivetrain", vehicle.Drivetrain);
                cmd.Parameters.AddWithValue("@Battery", vehicle.Battery);
                cmd.Parameters.AddWithValue("@Voltage", vehicle.Voltage);
                cmd.Parameters.AddWithValue("@Model", vehicle.Model);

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
    }



}
