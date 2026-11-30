namespace LatihanProyek1
{
    partial class ManajemenUser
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
            panel2 = new Panel();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            TambahkanUser = new RoundedButton();
            roundedButton1 = new RoundedButton();
            roundedButton2 = new RoundedButton();
            roundedButton3 = new RoundedButton();
            textBox1 = new TextBox();
            sisiLengkungPanel1 = new SisiLengkungPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            roundedButton4 = new RoundedButton();
            tableLayoutPanel2 = new TableLayoutPanel();
            panel3 = new Panel();
            sisiLengkungPanel3 = new SisiLengkungPanel();
            sisiLengkungPanel2 = new SisiLengkungPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            panel4 = new Panel();
            sisiLengkungPanel4 = new SisiLengkungPanel();
            tableLayoutPanel4 = new TableLayoutPanel();
            panel5 = new Panel();
            sisiLengkungPanel5 = new SisiLengkungPanel();
            tableLayoutPanel5 = new TableLayoutPanel();
            panel6 = new Panel();
            sisiLengkungPanel6 = new SisiLengkungPanel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            sisiLengkungPanel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel3.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            panel4.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            panel5.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightBlue;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1039, 150);
            panel1.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.Location = new Point(690, 152);
            panel2.Name = "panel2";
            panel2.Size = new Size(349, 404);
            panel2.TabIndex = 34;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1039, 150);
            label1.TabIndex = 2;
            label1.Text = "Manajemen User";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(11, 203);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(649, 392);
            dataGridView1.TabIndex = 3;
            // 
            // TambahkanUser
            // 
            TambahkanUser.BackColor = Color.White;
            TambahkanUser.CornerRadius = 10;
            TambahkanUser.Dock = DockStyle.Bottom;
            TambahkanUser.ImageAlign = ContentAlignment.MiddleLeft;
            TambahkanUser.Location = new Point(0, 15);
            TambahkanUser.Name = "TambahkanUser";
            TambahkanUser.RightToLeft = RightToLeft.No;
            TambahkanUser.Size = new Size(218, 38);
            TambahkanUser.TabIndex = 4;
            TambahkanUser.Text = "Tambah User";
            TambahkanUser.UseVisualStyleBackColor = false;
            TambahkanUser.Click += roundedButton1_Click;
            // 
            // roundedButton1
            // 
            roundedButton1.BackColor = Color.White;
            roundedButton1.CornerRadius = 10;
            roundedButton1.Dock = DockStyle.Bottom;
            roundedButton1.Location = new Point(0, 15);
            roundedButton1.Name = "roundedButton1";
            roundedButton1.Size = new Size(218, 38);
            roundedButton1.TabIndex = 5;
            roundedButton1.Text = "Edit User";
            roundedButton1.UseVisualStyleBackColor = false;
            roundedButton1.Click += roundedButton1_Click_1;
            // 
            // roundedButton2
            // 
            roundedButton2.BackColor = Color.White;
            roundedButton2.CornerRadius = 10;
            roundedButton2.Dock = DockStyle.Bottom;
            roundedButton2.Location = new Point(0, 15);
            roundedButton2.Name = "roundedButton2";
            roundedButton2.Size = new Size(218, 38);
            roundedButton2.TabIndex = 6;
            roundedButton2.Text = "Hapus User";
            roundedButton2.UseVisualStyleBackColor = false;
            roundedButton2.Click += roundedButton2_Click;
            // 
            // roundedButton3
            // 
            roundedButton3.BackColor = Color.White;
            roundedButton3.CornerRadius = 10;
            roundedButton3.ForeColor = Color.Red;
            roundedButton3.Location = new Point(901, 562);
            roundedButton3.Name = "roundedButton3";
            roundedButton3.Size = new Size(126, 33);
            roundedButton3.TabIndex = 31;
            roundedButton3.Text = "Kembali";
            roundedButton3.UseVisualStyleBackColor = false;
            roundedButton3.Click += roundedButton3_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 166);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(650, 31);
            textBox1.TabIndex = 32;
            textBox1.TextChanged += textBox1_TextChanged;
            textBox1.Enter += textBox1_Enter;
            // 
            // sisiLengkungPanel1
            // 
            sisiLengkungPanel1.BackColor = SystemColors.ButtonFace;
            sisiLengkungPanel1.Controls.Add(tableLayoutPanel1);
            sisiLengkungPanel1.CornerRadius = 15;
            sisiLengkungPanel1.Location = new Point(719, 213);
            sisiLengkungPanel1.Name = "sisiLengkungPanel1";
            sisiLengkungPanel1.Size = new Size(288, 325);
            sisiLengkungPanel1.TabIndex = 33;
            sisiLengkungPanel1.Paint += sisiLengkungPanel1_Paint;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel5, 1, 4);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel4, 1, 3);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 1, 2);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 1, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.Size = new Size(288, 325);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // roundedButton4
            // 
            roundedButton4.BackColor = Color.White;
            roundedButton4.CornerRadius = 10;
            roundedButton4.Dock = DockStyle.Bottom;
            roundedButton4.ImageAlign = ContentAlignment.MiddleLeft;
            roundedButton4.Location = new Point(0, 15);
            roundedButton4.Name = "roundedButton4";
            roundedButton4.RightToLeft = RightToLeft.No;
            roundedButton4.Size = new Size(218, 38);
            roundedButton4.TabIndex = 8;
            roundedButton4.Text = "Pulihkan User";
            roundedButton4.UseVisualStyleBackColor = false;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(panel3, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(31, 35);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 38.46154F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 61.53846F));
            tableLayoutPanel2.Size = new Size(224, 59);
            tableLayoutPanel2.TabIndex = 9;
            // 
            // panel3
            // 
            panel3.Controls.Add(TambahkanUser);
            panel3.Controls.Add(sisiLengkungPanel3);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(218, 53);
            panel3.TabIndex = 0;
            // 
            // sisiLengkungPanel3
            // 
            sisiLengkungPanel3.BackColor = SystemColors.ActiveCaption;
            sisiLengkungPanel3.CornerRadius = 15;
            sisiLengkungPanel3.Dock = DockStyle.Top;
            sisiLengkungPanel3.Location = new Point(0, 0);
            sisiLengkungPanel3.Name = "sisiLengkungPanel3";
            sisiLengkungPanel3.Size = new Size(218, 30);
            sisiLengkungPanel3.TabIndex = 5;
            // 
            // sisiLengkungPanel2
            // 
            sisiLengkungPanel2.BackColor = Color.Gray;
            sisiLengkungPanel2.CornerRadius = 15;
            sisiLengkungPanel2.Location = new Point(707, 226);
            sisiLengkungPanel2.Name = "sisiLengkungPanel2";
            sisiLengkungPanel2.Size = new Size(300, 327);
            sisiLengkungPanel2.TabIndex = 34;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(panel4, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(31, 100);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new Size(224, 59);
            tableLayoutPanel3.TabIndex = 6;
            // 
            // panel4
            // 
            panel4.Controls.Add(roundedButton1);
            panel4.Controls.Add(sisiLengkungPanel4);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(3, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(218, 53);
            panel4.TabIndex = 1;
            // 
            // sisiLengkungPanel4
            // 
            sisiLengkungPanel4.BackColor = SystemColors.ActiveCaption;
            sisiLengkungPanel4.CornerRadius = 15;
            sisiLengkungPanel4.Dock = DockStyle.Top;
            sisiLengkungPanel4.Location = new Point(0, 0);
            sisiLengkungPanel4.Name = "sisiLengkungPanel4";
            sisiLengkungPanel4.Size = new Size(218, 30);
            sisiLengkungPanel4.TabIndex = 5;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Controls.Add(panel5, 0, 0);
            tableLayoutPanel4.Location = new Point(31, 165);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Size = new Size(224, 59);
            tableLayoutPanel4.TabIndex = 35;
            // 
            // panel5
            // 
            panel5.Controls.Add(roundedButton2);
            panel5.Controls.Add(sisiLengkungPanel5);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(3, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(218, 53);
            panel5.TabIndex = 1;
            // 
            // sisiLengkungPanel5
            // 
            sisiLengkungPanel5.BackColor = SystemColors.ActiveCaption;
            sisiLengkungPanel5.CornerRadius = 15;
            sisiLengkungPanel5.Dock = DockStyle.Top;
            sisiLengkungPanel5.Location = new Point(0, 0);
            sisiLengkungPanel5.Name = "sisiLengkungPanel5";
            sisiLengkungPanel5.Size = new Size(218, 30);
            sisiLengkungPanel5.TabIndex = 5;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 1;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Controls.Add(panel6, 0, 0);
            tableLayoutPanel5.Location = new Point(31, 230);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 1;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Size = new Size(224, 59);
            tableLayoutPanel5.TabIndex = 35;
            // 
            // panel6
            // 
            panel6.Controls.Add(roundedButton4);
            panel6.Controls.Add(sisiLengkungPanel6);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(3, 3);
            panel6.Name = "panel6";
            panel6.Size = new Size(218, 53);
            panel6.TabIndex = 1;
            // 
            // sisiLengkungPanel6
            // 
            sisiLengkungPanel6.BackColor = SystemColors.ActiveCaption;
            sisiLengkungPanel6.CornerRadius = 15;
            sisiLengkungPanel6.Dock = DockStyle.Top;
            sisiLengkungPanel6.Location = new Point(0, 0);
            sisiLengkungPanel6.Name = "sisiLengkungPanel6";
            sisiLengkungPanel6.Size = new Size(218, 30);
            sisiLengkungPanel6.TabIndex = 5;
            // 
            // ManajemenUser
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSlateGray;
            ClientSize = new Size(1039, 607);
            Controls.Add(sisiLengkungPanel1);
            Controls.Add(textBox1);
            Controls.Add(roundedButton3);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(sisiLengkungPanel2);
            MaximizeBox = false;
            Name = "ManajemenUser";
            Text = "ManajemenUser";
            Load += ManajemenUser_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            sisiLengkungPanel1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            panel5.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            panel6.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private DataGridView dataGridView1;
        private LatihanProyek1.RoundedButton TambahkanUser;
        private LatihanProyek1.RoundedButton roundedButton1;
        private LatihanProyek1.RoundedButton roundedButton2;
        private LatihanProyek1.RoundedButton roundedButton3;
        private TextBox textBox1;
        private SisiLengkungPanel sisiLengkungPanel1;
        private Panel panel2;
        private SisiLengkungPanel sisiLengkungPanel2;
        private TableLayoutPanel tableLayoutPanel1;
        private RoundedButton roundedButton4;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel3;
        private SisiLengkungPanel sisiLengkungPanel3;
        private TableLayoutPanel tableLayoutPanel3;
        private Panel panel4;
        private SisiLengkungPanel sisiLengkungPanel4;
        private TableLayoutPanel tableLayoutPanel4;
        private Panel panel5;
        private SisiLengkungPanel sisiLengkungPanel5;
        private TableLayoutPanel tableLayoutPanel5;
        private Panel panel6;
        private SisiLengkungPanel sisiLengkungPanel6;
    }
}