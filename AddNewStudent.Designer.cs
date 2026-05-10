namespace HostelManagementSystem
{
    partial class AddNewStudent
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
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            addstuden_grid = new DataGridView();
            RommNo_combo = new ComboBox();
            GuardiansNo_txt = new TextBox();
            GuardiansName_txt = new TextBox();
            Nicno_txt = new TextBox();
            MobileNo_txt = new TextBox();
            Address_txt = new TextBox();
            Fullname_txt = new TextBox();
            label10 = new Label();
            label9 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            addSt_lbl = new Label();
            save_btn = new Button();
            clear_btn = new Button();
            close_btn = new Button();
            panel2 = new Panel();
            label1 = new Label();
            datePicker = new DateTimePicker();
            label7 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)addstuden_grid).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 192, 255);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(datePicker);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(addstuden_grid);
            panel1.Controls.Add(RommNo_combo);
            panel1.Controls.Add(GuardiansNo_txt);
            panel1.Controls.Add(GuardiansName_txt);
            panel1.Controls.Add(Nicno_txt);
            panel1.Controls.Add(MobileNo_txt);
            panel1.Controls.Add(Address_txt);
            panel1.Controls.Add(Fullname_txt);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(addSt_lbl);
            panel1.Controls.Add(save_btn);
            panel1.Controls.Add(clear_btn);
            panel1.Controls.Add(close_btn);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(1, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1253, 945);
            panel1.TabIndex = 0;
            // 
            // button3
            // 
            button3.Location = new Point(1094, 371);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 28;
            button3.Text = "Search";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(1094, 327);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 27;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(1094, 292);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 26;
            button1.Text = "Update";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // addstuden_grid
            // 
            addstuden_grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            addstuden_grid.Location = new Point(32, 678);
            addstuden_grid.Name = "addstuden_grid";
            addstuden_grid.RowHeadersWidth = 51;
            addstuden_grid.Size = new Size(1098, 256);
            addstuden_grid.TabIndex = 24;
            addstuden_grid.CellContentClick += addstuden_grid_CellContentClick;
            // 
            // RommNo_combo
            // 
            RommNo_combo.FormattingEnabled = true;
            RommNo_combo.Location = new Point(215, 448);
            RommNo_combo.Name = "RommNo_combo";
            RommNo_combo.Size = new Size(151, 28);
            RommNo_combo.TabIndex = 20;
            // 
            // GuardiansNo_txt
            // 
            GuardiansNo_txt.Location = new Point(215, 561);
            GuardiansNo_txt.Name = "GuardiansNo_txt";
            GuardiansNo_txt.Size = new Size(580, 27);
            GuardiansNo_txt.TabIndex = 19;
            // 
            // GuardiansName_txt
            // 
            GuardiansName_txt.Location = new Point(215, 502);
            GuardiansName_txt.Name = "GuardiansName_txt";
            GuardiansName_txt.Size = new Size(580, 27);
            GuardiansName_txt.TabIndex = 18;
            // 
            // Nicno_txt
            // 
            Nicno_txt.Location = new Point(215, 236);
            Nicno_txt.Name = "Nicno_txt";
            Nicno_txt.Size = new Size(580, 27);
            Nicno_txt.TabIndex = 17;
            // 
            // MobileNo_txt
            // 
            MobileNo_txt.Location = new Point(215, 393);
            MobileNo_txt.Name = "MobileNo_txt";
            MobileNo_txt.Size = new Size(580, 27);
            MobileNo_txt.TabIndex = 16;
            // 
            // Address_txt
            // 
            Address_txt.Location = new Point(215, 352);
            Address_txt.Name = "Address_txt";
            Address_txt.Size = new Size(580, 27);
            Address_txt.TabIndex = 15;
            // 
            // Fullname_txt
            // 
            Fullname_txt.Location = new Point(215, 287);
            Fullname_txt.Name = "Fullname_txt";
            Fullname_txt.Size = new Size(580, 27);
            Fullname_txt.TabIndex = 14;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(32, 557);
            label10.Name = "label10";
            label10.Size = new Size(152, 28);
            label10.TabIndex = 13;
            label10.Text = "Guardians No :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(32, 498);
            label9.Name = "label9";
            label9.Size = new Size(180, 28);
            label9.TabIndex = 12;
            label9.Text = "Guardians Name :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(32, 444);
            label6.Name = "label6";
            label6.Size = new Size(112, 28);
            label6.TabIndex = 9;
            label6.Text = "Room No :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(32, 236);
            label5.Name = "label5";
            label5.Size = new Size(91, 28);
            label5.TabIndex = 8;
            label5.Text = "NIC No :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(32, 393);
            label4.Name = "label4";
            label4.Size = new Size(123, 28);
            label4.TabIndex = 7;
            label4.Text = "Mobile No :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(32, 352);
            label3.Name = "label3";
            label3.Size = new Size(98, 28);
            label3.TabIndex = 6;
            label3.Text = "Address :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(32, 289);
            label2.Name = "label2";
            label2.Size = new Size(119, 28);
            label2.TabIndex = 5;
            label2.Text = "Full Name :";
            // 
            // addSt_lbl
            // 
            addSt_lbl.AutoSize = true;
            addSt_lbl.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            addSt_lbl.Location = new Point(21, 132);
            addSt_lbl.Name = "addSt_lbl";
            addSt_lbl.Size = new Size(192, 31);
            addSt_lbl.TabIndex = 4;
            addSt_lbl.Text = "Manage Students";
            // 
            // save_btn
            // 
            save_btn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            save_btn.Location = new Point(1094, 236);
            save_btn.Name = "save_btn";
            save_btn.Size = new Size(104, 40);
            save_btn.TabIndex = 3;
            save_btn.Text = "Add";
            save_btn.UseVisualStyleBackColor = true;
            save_btn.Click += save_btn_Click;
            // 
            // clear_btn
            // 
            clear_btn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            clear_btn.Location = new Point(1094, 177);
            clear_btn.Name = "clear_btn";
            clear_btn.Size = new Size(104, 44);
            clear_btn.TabIndex = 2;
            clear_btn.Text = "Clear";
            clear_btn.UseVisualStyleBackColor = true;
            clear_btn.Click += clear_btn_Click_1;
            // 
            // close_btn
            // 
            close_btn.BackColor = Color.Red;
            close_btn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            close_btn.ForeColor = SystemColors.ButtonHighlight;
            close_btn.Location = new Point(1094, 112);
            close_btn.Name = "close_btn";
            close_btn.Size = new Size(104, 41);
            close_btn.TabIndex = 1;
            close_btn.Text = "Back";
            close_btn.UseVisualStyleBackColor = false;
            close_btn.Click += close_btn_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Controls.Add(label1);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(1250, 94);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(537, 25);
            label1.Name = "label1";
            label1.Size = new Size(243, 54);
            label1.TabIndex = 0;
            label1.Text = "HostelMate";
            // 
            // datePicker
            // 
            datePicker.Location = new Point(217, 610);
            datePicker.Name = "datePicker";
            datePicker.Size = new Size(250, 27);
            datePicker.TabIndex = 29;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(32, 608);
            label7.Name = "label7";
            label7.Size = new Size(62, 28);
            label7.TabIndex = 30;
            label7.Text = "Date:";
            // 
            // AddNewStudent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1251, 949);
            Controls.Add(panel1);
            Name = "AddNewStudent";
            Text = "AddNewStudent";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)addstuden_grid).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Label addSt_lbl;
        private Button save_btn;
        private Button clear_btn;
        private Button close_btn;
        private Label label10;
        private Label label9;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox RommNo_combo;
        private TextBox GuardiansNo_txt;
        private TextBox GuardiansName_txt;
        private TextBox Nicno_txt;
        private TextBox MobileNo_txt;
        private TextBox Address_txt;
        private TextBox Fullname_txt;
        private DataGridView addstuden_grid;
        private Button button2;
        private Button button1;
        private Button button3;
        private DateTimePicker datePicker;
        private Label label7;
    }
}