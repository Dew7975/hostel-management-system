namespace HostelManagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }



        private void button2_Click(object sender, EventArgs e)
        {
            username_txt.Focus();
            if (username_txt.Text == "11" && pw_txt.Text == "11")
            {
                DialogResult dialogResult = MessageBox.Show(
                    "Login successful! Do you want to proceed?", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                if (dialogResult == DialogResult.OK)
                {
                    AdminDashboard ds = new AdminDashboard();
                    ds.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("You canceled the login process.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Invalid Username or Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                username_txt.Clear();
                pw_txt.Clear();
                username_txt.Focus();
            }
        }

        private void pw_txt_TextChanged(object sender, EventArgs e)
        {
            // Set the password character to hide input
            pw_txt.PasswordChar = '*';

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show(
                   "Contact the Owner of this System", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            if (dialogResult == DialogResult.OK)
            {
                Form1 log = new Form1();
                log.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("You canceled the login process.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized; // Maximize the window
        }
    }
    }

