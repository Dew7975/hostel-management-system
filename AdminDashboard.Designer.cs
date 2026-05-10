namespace HostelManagementSystem
{
    partial class AdminDashboard : Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboard));
            panel1 = new Panel();
            panel3 = new Panel();
            pictureBox7 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            Warden_Btn = new Button();
            Payment_Btn = new Button();
            NewStudent_Btn = new Button();
            Room_Btn = new Button();
            label2 = new Label();
            Logout_btn = new Button();
            panel2 = new Panel();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 192, 255);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(pictureBox7);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(Warden_Btn);
            panel1.Controls.Add(Payment_Btn);
            panel1.Controls.Add(NewStudent_Btn);
            panel1.Controls.Add(Room_Btn);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(Logout_btn);
            panel1.Controls.Add(panel2);
            panel1.ForeColor = Color.Black;
            panel1.Location = new Point(2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(962, 623);
            panel1.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Black;
            panel3.Location = new Point(0, 578);
            panel3.Name = "panel3";
            panel3.Size = new Size(962, 41);
            panel3.TabIndex = 17;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(74, 383);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(32, 29);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 15;
            pictureBox7.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(74, 329);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(32, 29);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 12;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(74, 269);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(32, 29);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 11;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Home;
            pictureBox2.Location = new Point(74, 210);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(32, 29);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Hostel2;
            pictureBox1.Location = new Point(365, 210);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(578, 344);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // Warden_Btn
            // 
            Warden_Btn.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Warden_Btn.Location = new Point(127, 383);
            Warden_Btn.Name = "Warden_Btn";
            Warden_Btn.Size = new Size(173, 29);
            Warden_Btn.TabIndex = 8;
            Warden_Btn.Text = "Warden Message";
            Warden_Btn.UseVisualStyleBackColor = true;
            Warden_Btn.Click += Warden_Btn_Click;
            // 
            // Payment_Btn
            // 
            Payment_Btn.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Payment_Btn.Location = new Point(127, 329);
            Payment_Btn.Name = "Payment_Btn";
            Payment_Btn.Size = new Size(173, 29);
            Payment_Btn.TabIndex = 5;
            Payment_Btn.Text = "Student Payment";
            Payment_Btn.UseVisualStyleBackColor = true;
            Payment_Btn.Click += Payment_Btn_Click;
            // 
            // NewStudent_Btn
            // 
            NewStudent_Btn.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            NewStudent_Btn.Location = new Point(127, 269);
            NewStudent_Btn.Name = "NewStudent_Btn";
            NewStudent_Btn.Size = new Size(173, 29);
            NewStudent_Btn.TabIndex = 4;
            NewStudent_Btn.Text = "Manage Student";
            NewStudent_Btn.UseVisualStyleBackColor = true;
            NewStudent_Btn.Click += NewStudent_Btn_Click;
            // 
            // Room_Btn
            // 
            Room_Btn.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Room_Btn.Location = new Point(127, 210);
            Room_Btn.Name = "Room_Btn";
            Room_Btn.Size = new Size(173, 29);
            Room_Btn.TabIndex = 3;
            Room_Btn.Text = "Manage Rooms";
            Room_Btn.UseVisualStyleBackColor = true;
            Room_Btn.Click += button1_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(57, 115);
            label2.Name = "label2";
            label2.Size = new Size(490, 46);
            label2.TabIndex = 2;
            label2.Text = "Welcome to Admin DashBoard";
            // 
            // Logout_btn
            // 
            Logout_btn.BackColor = Color.Black;
            Logout_btn.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Logout_btn.ForeColor = SystemColors.ButtonHighlight;
            Logout_btn.Location = new Point(802, 115);
            Logout_btn.Name = "Logout_btn";
            Logout_btn.Size = new Size(141, 49);
            Logout_btn.TabIndex = 1;
            Logout_btn.Text = "Logout";
            Logout_btn.UseVisualStyleBackColor = false;
            Logout_btn.Click += Logout_btn_Click;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveCaptionText;
            panel2.Controls.Add(label1);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(956, 94);
            panel2.TabIndex = 0;
            panel2.Paint += panel2_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaptionText;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(337, 14);
            label1.Name = "label1";
            label1.Size = new Size(243, 54);
            label1.TabIndex = 0;
            label1.Text = "HostelMate";
            label1.Click += label1_Click;
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(966, 621);
            Controls.Add(panel1);
            Name = "AdminDashboard";
            Text = "AdminDashboard";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Button Logout_btn;
        private Label label2;
        private Button Warden_Btn;
        private Button Payment_Btn;
        private Button NewStudent_Btn;
        private Button Room_Btn;
        private PictureBox pictureBox1;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox7;
        private Panel panel3;
    }
}