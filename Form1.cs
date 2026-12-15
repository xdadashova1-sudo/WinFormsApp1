using System.Globalization;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        const string LEGV = "Ləğv edilib";

        public Form1()
        {
            InitializeComponent();

            // Rəqəm sütunlarının cədvəldə 2 onluq kəsrlə (0.00) görünməsi üçün format
            dataGridView1.Columns[2].DefaultCellStyle.Format = "F2";
            dataGridView1.Columns[3].DefaultCellStyle.Format = "F2";
            dataGridView1.Columns[5].DefaultCellStyle.Format = "F2";
            dataGridView1.Columns[6].DefaultCellStyle.Format = "F2";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool xetaVar = false;

            if (textBox1.Text.Trim() == "")
            {
                errorProvider1.SetError(textBox1, "Müştəri adını daxil edin!");
                xetaVar = true;
            }

            if (comboBox1.Text == "")
            {
                errorProvider1.SetError(comboBox1, "Gül növünü seçin!");
                xetaVar = true;
            }

            string alisMetn = textBox2.Text.Replace(',', '.');
            if (!double.TryParse(alisMetn, NumberStyles.Float, CultureInfo.InvariantCulture, out double alis) || alis <= 0)
            {
                errorProvider1.SetError(textBox2, "Alış qiyməti 0-dan böyük rəqəm olmalıdır!");
                xetaVar = true;
            }

            string satisMetn = textBox3.Text.Replace(',', '.');
            if (!double.TryParse(satisMetn, NumberStyles.Float, CultureInfo.InvariantCulture, out double satis) || satis <= 0)
            {
                errorProvider1.SetError(textBox3, "Satış qiyməti 0-dan böyük rəqəm olmalıdır!");
                xetaVar = true;
            }

            if (!int.TryParse(maskedTextBox1.Text.Trim(), out int say) || say <= 0)
            {
                errorProvider1.SetError(maskedTextBox1, "Sayı 0-dan böyük daxil edin!");
                xetaVar = true;
            }

            if (comboBox2.Text == "")
            {
                errorProvider1.SetError(comboBox2, "Sifariş statusunu seçin!");
                xetaVar = true;
            }

            if (xetaVar) return;

            double umumiSatis = satis * say;
            double menfeet = (satis - alis) * say;

            // Rəqəmləri mətn kimi yox, birbaşa double kimi cədvələ yazırıq
            dataGridView1.Rows.Add(
                textBox1.Text.Trim(),
                comboBox1.Text,
                alis,
                satis,
                say,
                umumiSatis,
                menfeet,
                comboBox2.Text
            );

            Hesabla();

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            maskedTextBox1.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
        }

        private void Hesabla()
        {
            double cemSatis = 0;
            double cemMenfeet = 0;
            Dictionary<string, double> gulMenfeetleri = new Dictionary<string, double>();

            // Tək bir dövrlə həm cəmləri hesablayırıq, həm də güllər üzrə mənfəəti toplayırıq
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (dataGridView1.Rows[i].IsNewRow) continue;

                string status = dataGridView1.Rows[i].Cells[7].Value?.ToString() ?? "";
                if (status == LEGV) continue;

                string gul = dataGridView1.Rows[i].Cells[1].Value?.ToString() ?? "";
                double setirSatis = Convert.ToDouble(dataGridView1.Rows[i].Cells[5].Value);
                double setirMenfeet = Convert.ToDouble(dataGridView1.Rows[i].Cells[6].Value);

                cemSatis += setirSatis;
                cemMenfeet += setirMenfeet;

                if (gulMenfeetleri.ContainsKey(gul))
                    gulMenfeetleri[gul] += setirMenfeet;
                else
                    gulMenfeetleri[gul] = setirMenfeet;
            }

            // Ən çox mənfəət gətirən gülü tapırıq
            double enCoxMenfeet = double.MinValue;
            string enYaxsiGul = "Hələ yoxdur";

            foreach (var item in gulMenfeetleri)
            {
                if (item.Value > enCoxMenfeet)
                {
                    enCoxMenfeet = item.Value;
                    enYaxsiGul = $"{item.Key} ({item.Value:F2} AZN)";
                }
            }

            lblUmumiSatis.Text = $"Ümumi Satış Gəliri: {cemSatis:F2} AZN";
            lblUmumiMenfeet.Text = $"Ümumi Xalis Mənfəət: {cemMenfeet:F2} AZN";
            lblEnCoxMenfeet.Text = $"Ən Çox Mənfəət Gətirən Gül: {enYaxsiGul}";
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
                Hesabla();
            }
            else
            {
                MessageBox.Show("Silmək üçün cədvəldən bir sətir seçin!");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            DialogResult cavab = MessageBox.Show("Proqramdan çıxmaq istəyirsiniz?", "Çıxış", MessageBoxButtons.YesNo);

            if (cavab == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}