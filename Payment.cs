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

namespace HostelManagementSystem
{
    public partial class Payment : Form
    {
        private SqlConnection connection;
        private SqlDataAdapter dataAdapter;
        public Payment()
        {
            InitializeComponent();
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\sheha\source\repos\HostelManagementSystem\HostelManagementSystem\HMS.mdf;Integrated Security=True;";
            connection = new SqlConnection(connectionString);
            this.Load += new System.EventHandler(this.Form1_Load);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            try
            {
                // Load Students table data into the DataGridView
                dataAdapter = new SqlDataAdapter("SELECT * FROM Payment", connection);
                DataTable paymentTable = new DataTable();
                dataAdapter.Fill(paymentTable);
                dataGridView2.DataSource = paymentTable; // Bind data to DataGridView

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Data loading failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void selectedDataLoad()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nicTxt.Text))
                {
                    MessageBox.Show("Please enter an NIC number.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (connection.State == ConnectionState.Closed)
                {
                    connection.Open();
                }

                string query = @"
    SELECT s.FullName, s.RoomNo, r.MonthlyRent, 
           (SELECT MAX(p.PaymentDate) FROM Payment p WHERE p.NICno = s.NICNo) AS LastPaymentDate
    FROM Students s
    INNER JOIN Rooms r ON s.RoomNo = r.RoomNo
    WHERE s.NICNo = @NICNo";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@NICNo", nicTxt.Text.Trim());

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    NameTxt.Text = reader["FullName"].ToString();
                    RoomTxt.Text = reader["RoomNo"].ToString();

                    // Convert Monthly Rent
                    decimal monthlyRent = 0;
                    if (reader["MonthlyRent"] != DBNull.Value)
                    {
                        monthlyRent = Convert.ToDecimal(reader["MonthlyRent"]);
                    }
                    amountTxt.Text = monthlyRent.ToString("0.00");

                    object lastPaymentObj = reader["LastPaymentDate"];
                    decimal lateFee = 0;

                    if (lastPaymentObj != DBNull.Value && DateTime.TryParse(lastPaymentObj.ToString(), out DateTime lastPaymentDate))
                    {
                        DateTime currentDate = payDatePicker.Value; // Get selected date

                        int daysDifference = (currentDate - lastPaymentDate).Days;

                

                        if (daysDifference > 30)
                        {
                            int extraDays = daysDifference - 30;
                            lateFee = extraDays * 100; // Rs. 100 per extra day

                        
                        }
                    }


                    // Display Late Fee
                    LateText.Text = lateFee > 0 ? lateFee.ToString("0.00") : "0.00";

                    // Calculate Total Amount
                    decimal totalAmount = monthlyRent + lateFee;


                    // Display Total Amount
                    TotalTxt.Text = totalAmount > 0 ? totalAmount.ToString("0.00") : "0.00";


                }
                else
                {
                    MessageBox.Show("No student found with this NIC number.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading selected data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }




        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
        }

        

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                nicTxt.Text = dataGridView2.Rows[e.RowIndex].Cells["NICno"].Value?.ToString();
                NameTxt.Text = dataGridView2.Rows[e.RowIndex].Cells["Name"].Value?.ToString();
                RoomTxt.Text = dataGridView2.Rows[e.RowIndex].Cells["RoomNo"].Value?.ToString();
                payDatePicker.Text = dataGridView2.Rows[e.RowIndex].Cells["PaymentDate"].Value?.ToString();
                amountTxt.Text = dataGridView2.Rows[e.RowIndex].Cells["Amount"].Value?.ToString();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                // Parse Amount as float to avoid conversion error
                float amount = 0;
                if (!float.TryParse(TotalTxt.Text, out amount))
                {
                    MessageBox.Show("Please enter a valid amount.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Exit if the amount is invalid
                }

                // Insert into Payment table
                SqlCommand cmd = new SqlCommand("INSERT INTO Payment (NICno, Name, RoomNo, PaymentDate, Amount) VALUES (@NICno, @Name, @RoomNo, @PaymentDate, @Amount)",
                    connection);

                // Add parameters for SQL query
                cmd.Parameters.AddWithValue("@NICno", nicTxt.Text);
                cmd.Parameters.AddWithValue("@Name", NameTxt.Text); // Full name
                cmd.Parameters.AddWithValue("@RoomNo", RoomTxt.Text); // Room number
                cmd.Parameters.AddWithValue("@PaymentDate", payDatePicker.Text); // Payment date
                cmd.Parameters.AddWithValue("@Amount", amount); // Converted amount

                connection.Open();
                cmd.ExecuteNonQuery(); // Execute the SQL query

                // Success message
                MessageBox.Show("Payment paid successfully!", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh the DataGridView with updated data
                LoadData();
            }
            catch (Exception ex)
            {
                // Handle errors and display an error message
                MessageBox.Show("Payment failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Ensure connection is closed
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            selectedDataLoad();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0) // Check if a row is selected
            {
                try
                {
                    // Get the NIC number from the selected row
                    string nicNo = dataGridView2.SelectedRows[0].Cells["NICno"].Value.ToString();

                    // Confirm deletion
                    DialogResult response = MessageBox.Show("Do you want to delete this payment record?",
                                                            "Confirmation",
                                                            MessageBoxButtons.YesNo,
                                                            MessageBoxIcon.Question);
                    if (response == DialogResult.Yes)
                    {
                        // Delete the selected payment record
                        SqlCommand cmd = new SqlCommand("DELETE FROM Payment WHERE NICno = @NICno", connection);
                        cmd.Parameters.AddWithValue("@NICno", nicNo);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        connection.Close();

                        MessageBox.Show("Payment record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadData(); // Refresh the DataGridView after deletion
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Deletion failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (connection.State == ConnectionState.Open)
                        connection.Close();
                }
            }
            else
            {
                MessageBox.Show("No row selected for deletion.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
