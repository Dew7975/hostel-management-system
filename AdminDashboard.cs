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
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            MenageRoom room = new MenageRoom();
            room.Show();
        }

        private void NewStudent_Btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddNewStudent addNewStudent = new AddNewStudent();
            addNewStudent.Show();
        }

        private void Logout_btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void Payment_Btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            Payment payment = new Payment();
            payment.Show();
        }

        private void LivingSt_Btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            AllStudent allStudent = new AllStudent();
            allStudent.Show();
        }

        private void Leavedst_Btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            LeavedStudents leavedStudents = new LeavedStudents();
            leavedStudents.Show();
        }

        private void Warden_Btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminMsg adminMsg = new AdminMsg();
            adminMsg.Show();
        }
    }
}
