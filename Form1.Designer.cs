namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            groupBox1 = new GroupBox();
            button2 = new Button();
            button1 = new Button();
            comboBox2 = new ComboBox();
            label7 = new Label();
            maskedTextBox1 = new MaskedTextBox();
            label6 = new Label();
            textBox3 = new TextBox();
            label5 = new Label();
            textBox2 = new TextBox();
            label4 = new Label();
            comboBox1 = new ComboBox();
            label3 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            lblEnCoxMenfeet = new Label();
            lblUmumiMenfeet = new Label();
            lblUmumiSatis = new Label();
            label1 = new Label();
            errorProvider1 = new ErrorProvider(components);
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.LavenderBlush;
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(maskedTextBox1);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(25, 50);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(390, 780);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Yeni Sifariş və Məhsul Girişi";
            // 
            // button2
            // 
            button2.BackColor = Color.IndianRed;
            button2.ForeColor = Color.White;
            button2.Location = new Point(25, 630);
            button2.Name = "button2";
            button2.Size = new Size(330, 50);
            button2.TabIndex = 16;
            button2.Text = "Seçiləni Sil";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // button1
            // 
            button1.BackColor = Color.MediumSeaGreen;
            button1.ForeColor = Color.White;
            button1.Location = new Point(25, 574);
            button1.Name = "button1";
            button1.Size = new Size(330, 50);
            button1.TabIndex = 15;
            button1.Text = "Əlavə et və Hesabla";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Çatdırıldı", "Gözləmədə", "Ləğv edilib" });
            comboBox2.Location = new Point(25, 495);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(330, 40);
            comboBox2.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(25, 465);
            label7.Name = "label7";
            label7.Size = new Size(167, 32);
            label7.TabIndex = 13;
            label7.Text = "Sifariş Statusu:";
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(25, 410);
            maskedTextBox1.Mask = "0000";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(330, 39);
            maskedTextBox1.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(25, 380);
            label6.Name = "label6";
            label6.Size = new Size(131, 32);
            label6.TabIndex = 11;
            label6.Text = "Say (ədəd):";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(25, 325);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(330, 39);
            textBox3.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(25, 295);
            label5.Name = "label5";
            label5.Size = new Size(224, 32);
            label5.TabIndex = 9;
            label5.Text = "Satış qiyməti (AZN):";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(25, 240);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(330, 39);
            textBox2.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 210);
            label4.Name = "label4";
            label4.Size = new Size(212, 32);
            label4.TabIndex = 8;
            label4.Text = "Alış qiyməti (AZN):";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Qızılgü", "Orxideya", "Pion", "Lalə", "Çobanyastığı" });
            comboBox1.Location = new Point(25, 165);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(330, 40);
            comboBox1.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 135);
            label3.Name = "label3";
            label3.Size = new Size(122, 32);
            label3.TabIndex = 6;
            label3.Text = "Gülün adı:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(25, 85);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(330, 39);
            textBox1.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 55);
            label2.Name = "label2";
            label2.Size = new Size(139, 32);
            label2.TabIndex = 4;
            label2.Text = "Müştəri adı:";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.LavenderBlush;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8 });
            dataGridView1.Location = new Point(440, 55);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(820, 520);
            dataGridView1.TabIndex = 1;
            // 
            // Column1
            // 
            Column1.HeaderText = "Müştəri";
            Column1.MinimumWidth = 10;
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Gül adı";
            Column2.MinimumWidth = 10;
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Alış Qiyməti";
            Column3.MinimumWidth = 10;
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Satış Qiyməti";
            Column4.MinimumWidth = 10;
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "Say";
            Column5.MinimumWidth = 10;
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.HeaderText = "Ümumi Satış";
            Column6.MinimumWidth = 10;
            Column6.Name = "Column6";
            // 
            // Column7
            // 
            Column7.HeaderText = "Xalis Mənfəət";
            Column7.MinimumWidth = 10;
            Column7.Name = "Column7";
            // 
            // Column8
            // 
            Column8.HeaderText = "Status";
            Column8.MinimumWidth = 10;
            Column8.Name = "Column8";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.LavenderBlush;
            groupBox2.Controls.Add(lblEnCoxMenfeet);
            groupBox2.Controls.Add(lblUmumiMenfeet);
            groupBox2.Controls.Add(lblUmumiSatis);
            groupBox2.Location = new Point(440, 595);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(820, 235);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Satış və Mənfəət Hesabatı";
            // 
            // lblEnCoxMenfeet
            // 
            lblEnCoxMenfeet.AutoSize = true;
            lblEnCoxMenfeet.Location = new Point(30, 155);
            lblEnCoxMenfeet.Name = "lblEnCoxMenfeet";
            lblEnCoxMenfeet.Size = new Size(459, 32);
            lblEnCoxMenfeet.TabIndex = 2;
            lblEnCoxMenfeet.Text = "Ən Çox Mənfəət Gətirən Gül: Hələ yoxdur";
            // 
            // lblUmumiMenfeet
            // 
            lblUmumiMenfeet.AutoSize = true;
            lblUmumiMenfeet.Location = new Point(30, 100);
            lblUmumiMenfeet.Name = "lblUmumiMenfeet";
            lblUmumiMenfeet.Size = new Size(356, 32);
            lblUmumiMenfeet.TabIndex = 1;
            lblUmumiMenfeet.Text = "Ümumi Xalis Mənfəət: 0.00 AZN";
            // 
            // lblUmumiSatis
            // 
            lblUmumiSatis.AutoSize = true;
            lblUmumiSatis.Location = new Point(30, 45);
            lblUmumiSatis.Name = "lblUmumiSatis";
            lblUmumiSatis.Size = new Size(321, 32);
            lblUmumiSatis.TabIndex = 0;
            lblUmumiSatis.Text = "Ümumi Satış Gəliri: 0.00 AZN";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(1140, 9);
            label1.Name = "label1";
            label1.Size = new Size(120, 45);
            label1.TabIndex = 0;
            label1.Text = "X Çıxış";
            label1.Click += label1_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(1274, 829);
            Controls.Add(label1);
            Controls.Add(groupBox2);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GülSatışSistemi";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView dataGridView1;
        private GroupBox groupBox2;
        private Label label1;
        private ComboBox comboBox1;
        private Label label3;
        private TextBox textBox1;
        private Label label2;
        private Label label6;
        private TextBox textBox3;
        private Label label5;
        private TextBox textBox2;
        private Label label4;
        private Button button2;
        private Button button1;
        private ComboBox comboBox2;
        private Label label7;
        private MaskedTextBox maskedTextBox1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private Label lblEnCoxMenfeet;
        private Label lblUmumiMenfeet;
        private Label lblUmumiSatis;
        private ErrorProvider errorProvider1;
    }
}
