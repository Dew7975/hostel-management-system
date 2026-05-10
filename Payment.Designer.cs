namespace HostelManagementSystem
{
    partial class Payment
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
            panel1 = new Panel();
            TotalTxt = new TextBox();
            LateText = new TextBox();
            label10 = new Label();
            label9 = new Label();
            dataGridView2 = new DataGridView();
            amountTxt = new TextBox();
            NameTxt = new TextBox();
            nicTxt = new TextBox();
            RoomTxt = new TextBox();
            payDatePicker = new DateTimePicker();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            panel2 = new Panel();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 192, 255);
            panel1.Controls.Add(TotalTxt);
            panel1.Controls.Add(LateText);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(dataGridView2);
            panel1.Controls.Add(amountTxt);
            panel1.Controls.Add(NameTxt);
            panel1.Controls.Add(nicTxt);
            panel1.Controls.Add(RoomTxt);
            panel1.Controls.Add(payDatePicker);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(panel2);
            panel1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panel1.ForeColor = Color.Black;
            panel1.Location = new Point(0, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1183, 815);
            panel1.TabIndex = 0;
            // 
            // TotalTxt
            // 
            TotalTxt.Location = new Point(200, 527);
            TotalTxt.Name = "TotalTxt";
            TotalTxt.Size = new Size(258, 34);
            TotalTxt.TabIndex = 28;
            // 
            // LateText
            // 
            LateText.Location = new Point(200, 476);
            LateText.Name = "LateText";
            LateText.Size = new Size(258, 34);
            LateText.TabIndex = 27;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(47, 527);
            label10.Name = "label10";
            label10.Size = new Size(70, 28);
            label10.TabIndex = 26;
            label10.Text = "Total :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(47, 476);
            label9.Name = "label9";
            label9.Size = new Size(104, 28);
            label9.TabIndex = 25;
            label9.Text = "Late Fees:";
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(87, 598);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(942, 188);
            dataGridView2.TabIndex = 24;
            dataGridView2.CellContentClick += dataGridView2_CellContentClick;
            // 
            // amountTxt
            // 
            amountTxt.Location = new Point(200, 421);
            amountTxt.Name = "amountTxt";
            amountTxt.Size = new Size(258, 34);
            amountTxt.TabIndex = 23;
            // 
            // NameTxt
            // 
            NameTxt.Location = new Point(200, 246);
            NameTxt.Name = "NameTxt";
            NameTxt.Size = new Size(379, 34);
            NameTxt.TabIndex = 22;
            // 
            // nicTxt
            // 
            nicTxt.Location = new Point(200, 202);
            nicTxt.Name = "nicTxt";
            nicTxt.Size = new Size(379, 34);
            nicTxt.TabIndex = 21;
            // 
            // RoomTxt
            // 
            RoomTxt.Location = new Point(200, 300);
            RoomTxt.Name = "RoomTxt";
            RoomTxt.Size = new Size(379, 34);
            RoomTxt.TabIndex = 20;
            // 
            // payDatePicker
            // 
            payDatePicker.Location = new Point(200, 361);
            payDatePicker.Name = "payDatePicker";
            payDatePicker.Size = new Size(235, 34);
            payDatePicker.TabIndex = 19;
            // 
            // button4
            // 
            button4.Location = new Point(985, 309);
            button4.Name = "button4";
            button4.Size = new Size(107, 41);
            button4.TabIndex = 11;
            button4.Text = "Pay";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Location = new Point(984, 249);
            button3.Name = "button3";
            button3.Size = new Size(108, 41);
            button3.TabIndex = 10;
            button3.Text = "Clear";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(984, 195);
            button2.Name = "button2";
            button2.Size = new Size(108, 41);
            button2.TabIndex = 9;
            button2.Text = "Search";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // button1
            // 
            button1.Location = new Point(985, 138);
            button1.Name = "button1";
            button1.Size = new Size(107, 41);
            button1.TabIndex = 8;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(47, 421);
            label8.Name = "label8";
            label8.Size = new Size(147, 28);
            label8.TabIndex = 7;
            label8.Text = "Monthly Rent:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(47, 366);
            label7.Name = "label7";
            label7.Size = new Size(62, 28);
            label7.TabIndex = 6;
            label7.Text = "Date:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(47, 300);
            label6.Name = "label6";
            label6.Size = new Size(112, 28);
            label6.TabIndex = 5;
            label6.Text = "Room No :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(47, 249);
            label4.Name = "label4";
            label4.Size = new Size(79, 28);
            label4.TabIndex = 3;
            label4.Text = "Name :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(47, 202);
            label3.Name = "label3";
            label3.Size = new Size(91, 28);
            label3.TabIndex = 2;
            label3.Text = "NIC No :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(47, 129);
            label2.Name = "label2";
            label2.Size = new Size(110, 31);
            label2.TabIndex = 1;
            label2.Text = "Payment";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(label1);
            panel2.Location = new Point(0, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(1127, 107);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(445, 26);
            label1.Name = "label1";
            label1.Size = new Size(243, 54);
            label1.TabIndex = 0;
            label1.Text = "HostelMate";
            // 
            // Payment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1195, 816);
            Controls.Add(panel1);
            Name = "Payment";
            Text = "Payment";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBox4;
        private ComboBox comboBox1;
        private TextBox textBox3;
        private TextBox TotalTxt;
        private TextBox LateText;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private DataGridView dataGridView1;
        private DateTimePicker payDatePicker;
        private TextBox RoomTxt;
        private DataGridView dataGridView2;
        private TextBox amountTxt;
        private TextBox NameTxt;
        private TextBox nicTxt;
        private Label label10;
        private Label label9;
    }
}