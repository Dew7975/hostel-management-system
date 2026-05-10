using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HostelManagementSystem
{
    public partial class MenageRoom : Form
    {
        private SqlConnection connection;
        private SqlDataAdapter dataAdapter;
        public MenageRoom()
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
                dataAdapter = new SqlDataAdapter("SELECT * FROM Rooms", connection);
                DataTable dataTable = new DataTable();
                dataAdapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Data loading failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void close_btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Insert into database
                SqlCommand cmd = new SqlCommand("INSERT INTO Rooms (RoomNo, RoomCapacity, RoomStatus, MonthlyRent, FloorNo ) VALUES (@RoomNo, @RoomCapacity, @RoomStatus, @MonthlyRent, @FloorNo)",
                    connection);

                // Make sure RoomNo is a valid integer if it is supposed to be numeric
                cmd.Parameters.AddWithValue("@RoomNo", int.Parse(NoTxt.Text)); // Convert to int if needed
                cmd.Parameters.AddWithValue("@RoomCapacity", typeCombo.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@RoomStatus", statusCombo.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@MonthlyRent", rentCombo.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@FloorNo", floorNoTxt.Text);

                connection.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Room added successfully!", "Result",MessageBoxButtons.OK, MessageBoxIcon.Information);
              
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }
        }
        private void selectedDataLoad()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Rooms WHERE RoomNo = @RoomNo", connection);
                cmd.Parameters.AddWithValue("@RoomNo", NoTxt.Text);

                dataAdapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                dataAdapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading selected data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void search_btn_Click(object sender, EventArgs e)
        {
            selectedDataLoad();
        }

        private void delete_btn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    // Convert RoomNo to INT
                    int roomNumber = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["RoomNo"].Value);

                    // Check for dependent records before deletion
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Students WHERE RoomNo = @RoomNo", connection);
                    checkCmd.Parameters.AddWithValue("@RoomNo", roomNumber);

                    connection.Open();
                    int count = (int)checkCmd.ExecuteScalar();
                    connection.Close();

                    if (count > 0)
                    {
                        MessageBox.Show("Cannot delete this room as it is assigned to students.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Confirm deletion
                    DialogResult response = MessageBox.Show("Do you want to delete the record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (response == DialogResult.Yes)
                    {
                        // Delete the room
                        SqlCommand cmd = new SqlCommand("DELETE FROM Rooms WHERE RoomNo = @RoomNo", connection);
                        cmd.Parameters.AddWithValue("@RoomNo", roomNumber);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        connection.Close();

                        MessageBox.Show("Room deleted successfully!", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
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
                MessageBox.Show("No row selected for deletion.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void update_btn_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Rooms SET RoomCapacity = @RoomCapacity, RoomStatus = @RoomStatus, MonthlyRent = @MonthlyRent WHERE RoomNo = @RoomNo",
                    connection);

                cmd.Parameters.AddWithValue("@RoomCapacity", typeCombo.Text);
                cmd.Parameters.AddWithValue("@RoomStatus", statusCombo.Text);
                cmd.Parameters.AddWithValue("@MonthlyRent", rentCombo.Text);
                cmd.Parameters.AddWithValue("@RoomNo", NoTxt.Text); // Condition parameter

                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Room updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("No room found with the specified Room No.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }
        }


        private void ManageRoom_btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            MenageRoom room = new MenageRoom();
            room.Show();
        }

        private void AddStd_btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddNewStudent addNewStudent = new AddNewStudent();
            addNewStudent.Show();
        }

        private void StdPayment_btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            Payment payment = new Payment();
            payment.Show();
        }

        private void AllStd_btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            AllStudent allStudent = new AllStudent();
            allStudent.Show();
        }

        private void leaveStd_Btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            LeavedStudents leavedStudents = new LeavedStudents();
            leavedStudents.Show();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void NoTxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void typeCombo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Load RoomNo into NoTxt
                NoTxt.Text = dataGridView1.Rows[e.RowIndex].Cells["RoomNo"].Value?.ToString();

                // Load RoomType into typeCombo
                string roomType = dataGridView1.Rows[e.RowIndex].Cells["RoomCapacity"].Value?.ToString();
                if (!string.IsNullOrEmpty(roomType))
                {
                    typeCombo.SelectedItem = roomType;
                }

                // Set the Checked state for RoomStatus
                string roomStatus = dataGridView1.Rows[e.RowIndex].Cells["RoomStatus"].Value?.ToString();
                if (!string.IsNullOrEmpty(roomStatus))
                {
                    statusCombo.SelectedItem = roomStatus;
                }
                string monthlyRent = dataGridView1.Rows[e.RowIndex].Cells["MonthlyRent"].Value?.ToString();
                if (!string.IsNullOrEmpty(monthlyRent))
                {
                    rentCombo.SelectedItem = monthlyRent;
                }
                occupantsTxt.Text = dataGridView1.Rows[e.RowIndex].Cells["CurrentOccupants"].Value?.ToString();

                floorNoTxt.Text = dataGridView1.Rows[e.RowIndex].Cells["FloorNo"].Value?.ToString();
            }
        }
    }
}
