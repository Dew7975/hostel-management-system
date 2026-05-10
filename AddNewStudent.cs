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
    public partial class AddNewStudent : Form
    {
        private SqlConnection connection;
        private SqlDataAdapter dataAdapter;
        public AddNewStudent()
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
                dataAdapter = new SqlDataAdapter("SELECT * FROM Students", connection);
                DataTable studentsTable = new DataTable();
                dataAdapter.Fill(studentsTable);
                addstuden_grid.DataSource = studentsTable; // Bind data to DataGridView

                // Load room numbers from Rooms table into the ComboBox
                dataAdapter = new SqlDataAdapter("SELECT RoomNo FROM Rooms", connection);
                DataTable roomsTable = new DataTable();
                dataAdapter.Fill(roomsTable);

                RommNo_combo.DataSource = roomsTable; // Bind data to ComboBox
                RommNo_combo.DisplayMember = "RoomNo"; // Display RoomNo in the ComboBox
                RommNo_combo.ValueMember = "RoomNo";   // Set RoomNo as the value for the ComboBox
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Data loading failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void close_btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
        }

        private void clear_btn_Click(object sender, EventArgs e)
        {

        }

        private void save_btn_Click(object sender, EventArgs e)
        {
            try
            {
                // First, check if the room has space (CurrentOccupants < RoomCapacity)
                SqlCommand checkCapacityCmd = new SqlCommand("SELECT CurrentOccupants, RoomCapacity FROM Rooms WHERE RoomNo = @RoomNo", connection);
                checkCapacityCmd.Parameters.AddWithValue("@RoomNo", RommNo_combo.SelectedValue); // Room number

                connection.Open();
                SqlDataReader reader = checkCapacityCmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    // Safely retrieve values as integers (handle possible NULL values)
                    int currentOccupants = reader["CurrentOccupants"] != DBNull.Value ? Convert.ToInt32(reader["CurrentOccupants"]) : 0;
                    int roomCapacity = reader["RoomCapacity"] != DBNull.Value ? Convert.ToInt32(reader["RoomCapacity"]) : 0;

                    // Check if room has space for more students
                    if (currentOccupants < roomCapacity)
                    {
                        reader.Close(); // Close the reader before proceeding with insertion

                        // Insert into Students table
                        SqlCommand cmd = new SqlCommand("INSERT INTO Students (NICNo, FullName, Address, MobileNo, RoomNo, GuardiansName, GuardiansNo, Date) VALUES (@NICNo, @FullName, @Address, @MobileNo, @RoomNo, @GuardiansName, @GuardiansNo, @Date)", connection);

                        // Ensure valid data is being inserted
                        cmd.Parameters.AddWithValue("@FullName", Fullname_txt.Text); // Full name
                        cmd.Parameters.AddWithValue("@Address", Address_txt.Text); // Address
                        cmd.Parameters.AddWithValue("@MobileNo", MobileNo_txt.Text); // Mobile number
                        cmd.Parameters.AddWithValue("@RoomNo", RommNo_combo.SelectedValue); // Selected room number from ComboBox
                        cmd.Parameters.AddWithValue("@GuardiansName", GuardiansName_txt.Text); // Guardian's name
                        cmd.Parameters.AddWithValue("@GuardiansNo", GuardiansNo_txt.Text); // Guardian's contact number
                        cmd.Parameters.AddWithValue("@NICNo", Nicno_txt.Text); // NICNo is numeric
                        cmd.Parameters.AddWithValue("Date", datePicker.Text);

                        cmd.ExecuteNonQuery(); // Execute the SQL query to insert the student

                        // Increment the CurrentOccupants of the selected room
                        SqlCommand updateCmd = new SqlCommand("UPDATE Rooms SET CurrentOccupants = CurrentOccupants + 1 WHERE RoomNo = @RoomNo", connection);
                        updateCmd.Parameters.AddWithValue("@RoomNo", RommNo_combo.SelectedValue); // Room number

                        updateCmd.ExecuteNonQuery(); // Execute the update query

                        // Success message
                        MessageBox.Show("Student added successfully!", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Refresh the DataGridView with updated data
                        LoadData();
                    }
                    else
                    {
                        // If the room is full
                        MessageBox.Show("The selected room is full. Cannot add more students.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Room not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Handle errors and display an error message
                MessageBox.Show("Insert failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void clear_btn_Click_1(object sender, EventArgs e)
        {

            Nicno_txt.Clear();
            Fullname_txt.Clear();
            Address_txt.Clear();
            MobileNo_txt.Clear();
            RommNo_combo.SelectedIndex = -1; // Deselect room number
            GuardiansName_txt.Clear();
            GuardiansNo_txt.Clear();
           


        }

        private void addstuden_grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Load RoomNo into NoTxt
                Nicno_txt.Text = addstuden_grid.Rows[e.RowIndex].Cells["NICNo"].Value?.ToString();
                Fullname_txt.Text = addstuden_grid.Rows[e.RowIndex].Cells["FullName"].Value?.ToString();
                Address_txt.Text = addstuden_grid.Rows[e.RowIndex].Cells["Address"].Value?.ToString();
                MobileNo_txt.Text = addstuden_grid.Rows[e.RowIndex].Cells["MobileNo"].Value?.ToString();
             

                // Load RoomType into typeCombo
                string roomno = addstuden_grid.Rows[e.RowIndex].Cells["RoomNo"].Value?.ToString();
                if (!string.IsNullOrEmpty(roomno))
                {
                    RommNo_combo.SelectedItem = roomno;
                }

                GuardiansName_txt.Text = addstuden_grid.Rows[e.RowIndex].Cells["GuardiansName"].Value?.ToString();
                GuardiansNo_txt.Text = addstuden_grid.Rows[e.RowIndex].Cells["GuardiansNo"].Value?.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (addstuden_grid.SelectedRows.Count > 0)
            {
                try
                {
                    // Get the NICNo value from the selected row
                    string nicNo = addstuden_grid.SelectedRows[0].Cells["NICNo"].Value.ToString();

                    // Ensure the SQL command uses the correct column name and data type
                    SqlCommand cmd = new SqlCommand("DELETE FROM Students WHERE NICNo = @NICNo", connection);
                    cmd.Parameters.AddWithValue("@NICNo", nicNo);

                    // Ask for confirmation
                    DialogResult response = MessageBox.Show("Do you want to delete the record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (response == DialogResult.Yes)
                    {
                        // Open the connection
                        if (connection.State == ConnectionState.Closed)
                        {
                            connection.Open();
                        }

                        // Execute the query
                        int rowsAffected = cmd.ExecuteNonQuery();
                        connection.Close();

                        // Check if the deletion was successful
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student deleted successfully!", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData(); // Refresh data grid
                        }
                        else
                        {
                            MessageBox.Show("No matching record found to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Deletion failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    // Ensure the connection is closed
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("No row selected for deletion.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void selectedDataLoad()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Students WHERE NICNo = @NICNo", connection);
                cmd.Parameters.AddWithValue("@NICNo", Nicno_txt.Text);

                dataAdapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                dataAdapter.Fill(dataTable);
                addstuden_grid.DataSource = dataTable;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading selected data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            selectedDataLoad();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Students SET NICNo = @NICNo, FullName = @FullName, Address = @Address, MobileNo = @MobileNo, RoomNo = @RoomNo, GuardiansName = @GuardiansName, GuardiansNo = @GuardiansNo WHERE NICNo = @NICNo",
                    connection);

                // Add parameters to the command
                cmd.Parameters.AddWithValue("@NICNo", Nicno_txt.Text);
                cmd.Parameters.AddWithValue("@FullName", Fullname_txt.Text);
                cmd.Parameters.AddWithValue("@Address", Address_txt.Text);
                cmd.Parameters.AddWithValue("@MobileNo", MobileNo_txt.Text);
                cmd.Parameters.AddWithValue("@RoomNo", RommNo_combo.Text); // Ensure correct value for RoomNo
                cmd.Parameters.AddWithValue("@GuardiansName", GuardiansName_txt.Text);
                cmd.Parameters.AddWithValue("@GuardiansNo", GuardiansNo_txt.Text);

                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Student Details updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("No Students found with the specified NIC Number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

    }
}

