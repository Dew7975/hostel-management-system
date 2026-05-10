namespace HostelManagementSystem
{
    partial class MenageRoom : Form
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
            label6 = new Label();
            floorNoTxt = new TextBox();
            occupantsTxt = new TextBox();
            label5 = new Label();
            rentCombo = new ComboBox();
            label4 = new Label();
            statusCombo = new ComboBox();
            label3 = new Label();
            panel5 = new Panel();
            typeCombo = new ComboBox();
            NoTxt = new TextBox();
            dataGridView1 = new DataGridView();
            delete_btn = new Button();
            update_btn = new Button();
            search_btn = new Button();
            button1 = new Button();
            label2 = new Label();
            roomType_lbl = new Label();
            roomNo_lbl = new Label();
            close_btn = new Button();
            panel2 = new Panel();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(label6);
            panel1.Controls.Add(floorNoTxt);
            panel1.Controls.Add(occupantsTxt);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(rentCombo);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(statusCombo);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(typeCombo);
            panel1.Controls.Add(NoTxt);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(delete_btn);
            panel1.Controls.Add(update_btn);
            panel1.Controls.Add(search_btn);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(roomType_lbl);
            panel1.Controls.Add(roomNo_lbl);
            panel1.Controls.Add(close_btn);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(2, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(2000, 1200);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(468, 346);
            label6.Name = "label6";
            label6.Size = new Size(135, 25);
            label6.TabIndex = 51;
            label6.Text = "Floor Number:";
            // 
            // floorNoTxt
            // 
            floorNoTxt.Location = new Point(656, 344);
            floorNoTxt.Name = "floorNoTxt";
            floorNoTxt.Size = new Size(168, 27);
            floorNoTxt.TabIndex = 50;
            // 
            // occupantsTxt
            // 
            occupantsTxt.Location = new Point(242, 344);
            occupantsTxt.Name = "occupantsTxt";
            occupantsTxt.Size = new Size(151, 27);
            occupantsTxt.TabIndex = 49;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(60, 346);
            label5.Name = "label5";
            label5.Size = new Size(176, 25);
            label5.TabIndex = 48;
            label5.Text = "Current Occupants:";
            // 
            // rentCombo
            // 
            rentCombo.FormattingEnabled = true;
            rentCombo.Items.AddRange(new object[] { "12500", "10000", "5000" });
            rentCombo.Location = new Point(656, 292);
            rentCombo.Name = "rentCombo";
            rentCombo.Size = new Size(168, 28);
            rentCombo.TabIndex = 47;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(468, 297);
            label4.Name = "label4";
            label4.Size = new Size(159, 23);
            label4.TabIndex = 46;
            label4.Text = "Monthly Rent (Rs):";
            label4.Click += label4_Click;
            // 
            // statusCombo
            // 
            statusCombo.FormattingEnabled = true;
            statusCombo.Items.AddRange(new object[] { "Available", "Unavailable" });
            statusCombo.Location = new Point(242, 292);
            statusCombo.Name = "statusCombo";
            statusCombo.Size = new Size(151, 28);
            statusCombo.TabIndex = 45;
            statusCombo.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Symbol", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(21, 138);
            label3.Name = "label3";
            label3.Size = new Size(240, 41);
            label3.TabIndex = 44;
            label3.Text = "Menage Rooms";
            label3.Click += label3_Click;
            // 
            // panel5
            // 
            panel5.BackColor = Color.Black;
            panel5.Location = new Point(0, 815);
            panel5.Name = "panel5";
            panel5.Size = new Size(1184, 54);
            panel5.TabIndex = 43;
            // 
            // typeCombo
            // 
            typeCombo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            typeCombo.FormattingEnabled = true;
            typeCombo.Items.AddRange(new object[] { "4   ", "8   ", "12 " });
            typeCombo.Location = new Point(656, 236);
            typeCombo.Name = "typeCombo";
            typeCombo.Size = new Size(168, 28);
            typeCombo.TabIndex = 37;
            typeCombo.SelectedIndexChanged += typeCombo_SelectedIndexChanged;
            // 
            // NoTxt
            // 
            NoTxt.Location = new Point(242, 237);
            NoTxt.Name = "NoTxt";
            NoTxt.Size = new Size(151, 27);
            NoTxt.TabIndex = 36;
            NoTxt.TextChanged += NoTxt_TextChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(60, 424);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(905, 342);
            dataGridView1.TabIndex = 34;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // delete_btn
            // 
            delete_btn.BackColor = Color.AliceBlue;
            delete_btn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            delete_btn.Location = new Point(1041, 435);
            delete_btn.Name = "delete_btn";
            delete_btn.Size = new Size(133, 43);
            delete_btn.TabIndex = 33;
            delete_btn.Text = "Delete";
            delete_btn.UseVisualStyleBackColor = false;
            delete_btn.Click += delete_btn_Click;
            // 
            // update_btn
            // 
            update_btn.BackColor = Color.AliceBlue;
            update_btn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            update_btn.Location = new Point(1041, 235);
            update_btn.Name = "update_btn";
            update_btn.Size = new Size(133, 43);
            update_btn.TabIndex = 32;
            update_btn.Text = "Update";
            update_btn.UseVisualStyleBackColor = false;
            update_btn.Click += update_btn_Click;
            // 
            // search_btn
            // 
            search_btn.BackColor = Color.AliceBlue;
            search_btn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            search_btn.Location = new Point(1041, 361);
            search_btn.Name = "search_btn";
            search_btn.Size = new Size(133, 43);
            search_btn.TabIndex = 31;
            search_btn.Text = "Search";
            search_btn.UseVisualStyleBackColor = false;
            search_btn.Click += search_btn_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.AliceBlue;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(1041, 295);
            button1.Name = "button1";
            button1.Size = new Size(130, 43);
            button1.TabIndex = 24;
            button1.Text = "Add ";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(60, 295);
            label2.Name = "label2";
            label2.Size = new Size(125, 25);
            label2.TabIndex = 22;
            label2.Text = "Room Status:";
            // 
            // roomType_lbl
            // 
            roomType_lbl.AutoSize = true;
            roomType_lbl.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            roomType_lbl.Location = new Point(468, 236);
            roomType_lbl.Name = "roomType_lbl";
            roomType_lbl.Size = new Size(150, 25);
            roomType_lbl.TabIndex = 20;
            roomType_lbl.Text = "Room Capacity: ";
            // 
            // roomNo_lbl
            // 
            roomNo_lbl.AutoSize = true;
            roomNo_lbl.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            roomNo_lbl.Location = new Point(60, 235);
            roomNo_lbl.Name = "roomNo_lbl";
            roomNo_lbl.Size = new Size(97, 25);
            roomNo_lbl.TabIndex = 18;
            roomNo_lbl.Text = "Room No:";
            // 
            // close_btn
            // 
            close_btn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            close_btn.Location = new Point(1041, 119);
            close_btn.Name = "close_btn";
            close_btn.Size = new Size(133, 43);
            close_btn.TabIndex = 17;
            close_btn.Text = "Back";
            close_btn.UseVisualStyleBackColor = true;
            close_btn.Click += close_btn_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(label1);
            panel2.Location = new Point(0, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(1184, 99);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(468, 18);
            label1.Name = "label1";
            label1.Size = new Size(243, 54);
            label1.TabIndex = 0;
            label1.Text = "HostelMate";
            // 
            // MenageRoom
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1188, 872);
            Controls.Add(panel1);
            Name = "MenageRoom";
            Text = "MenageRoom";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Button button6;
        private Button button5;
        private Label label2;
        private Label roomType_lbl;
        private Label roomNo_lbl;
        private Button close_btn;
        private Button button1;
        private Button delete_btn;
        private Button update_btn;
        private Button search_btn;
        private DataGridView dataGridView1;
        private TextBox NoTxt;
        private ComboBox typeCombo;
        private Panel panel5;
        private Label label3;
        private ComboBox statusCombo;
        private Label label4;
        private ComboBox rentCombo;
        private Label label5;
        private TextBox occupantsTxt;
        private Label label6;
        private TextBox floorNoTxt;
    }
}