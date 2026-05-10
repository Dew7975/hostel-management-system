namespace HostelManagementSystem
{
    partial class AdminMsg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminMsg));
            panel1 = new Panel();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            close_btn = new Button();
            Msg_lble = new Label();
            writeMsg_btn = new Button();
            panel2 = new Panel();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 192, 255);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(close_btn);
            panel1.Controls.Add(Msg_lble);
            panel1.Controls.Add(writeMsg_btn);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(-12, -14);
            panel1.Name = "panel1";
            panel1.Size = new Size(868, 622);
            panel1.TabIndex = 0;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(34, 270);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(44, 41);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 8;
            pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Hostel;
            pictureBox1.Location = new Point(320, 220);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(526, 314);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // close_btn
            // 
            close_btn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            close_btn.Location = new Point(725, 139);
            close_btn.Name = "close_btn";
            close_btn.Size = new Size(94, 37);
            close_btn.TabIndex = 5;
            close_btn.Text = "Back";
            close_btn.UseVisualStyleBackColor = true;
            close_btn.Click += close_btn_Click;
            // 
            // Msg_lble
            // 
            Msg_lble.AutoSize = true;
            Msg_lble.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Msg_lble.Location = new Point(56, 122);
            Msg_lble.Name = "Msg_lble";
            Msg_lble.Size = new Size(206, 54);
            Msg_lble.TabIndex = 4;
            Msg_lble.Text = "Messages";
            // 
            // writeMsg_btn
            // 
            writeMsg_btn.BackColor = Color.FromArgb(224, 224, 224);
            writeMsg_btn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            writeMsg_btn.Location = new Point(97, 270);
            writeMsg_btn.Name = "writeMsg_btn";
            writeMsg_btn.Size = new Size(196, 45);
            writeMsg_btn.TabIndex = 1;
            writeMsg_btn.Text = "Write Message";
            writeMsg_btn.UseVisualStyleBackColor = false;
            writeMsg_btn.Click += writeMsg_btn_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(865, 87);
            panel2.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Cornsilk;
            label2.Location = new Point(335, 15);
            label2.Name = "label2";
            label2.Size = new Size(243, 54);
            label2.TabIndex = 1;
            label2.Text = "HostelMate";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // AdminMsg
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(868, 620);
            Controls.Add(panel1);
            Name = "AdminMsg";
            Text = "AdminMsg";
            Load += AdminMsg_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button writeMsg_btn;
        private Panel panel2;
        private Label label2;
        private Label label1;
        private Button close_btn;
        private Label Msg_lble;
        private PictureBox pictureBox1;
        private PictureBox pictureBox3;
    }
}