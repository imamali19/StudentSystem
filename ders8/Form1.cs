namespace StudentSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            toolTip1.IsBalloon = true;
            toolTip1.ToolTipTitle = "Daxiletmə qaydası";
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            toolTip1.SetToolTip(maskedTextBox1, "1-10 arası rəqəmlərə icazə verilir");
            toolTip1.SetToolTip(maskedTextBox6, "1-10 arası rəqəmlərə icazə verilir");
            toolTip1.SetToolTip(maskedTextBox3, "1-10 arası rəqəmlərə icazə verilir");
            toolTip1.SetToolTip(maskedTextBox4, "1-10 arası rəqəmlərə icazə verilir");
            toolTip1.SetToolTip(maskedTextBox5, "1-10 arası rəqəmlərə icazə verilir");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (maskedTextBox1.Text == "" || maskedTextBox3.Text == "" || maskedTextBox4.Text == "" ||
               maskedTextBox5.Text == "" || maskedTextBox6.Text == "" ||
               Convert.ToInt16(maskedTextBox1.Text) < 1 || Convert.ToInt16(maskedTextBox1.Text) > 10 ||
               Convert.ToInt16(maskedTextBox6.Text) < 1 || Convert.ToInt16(maskedTextBox6.Text) > 10 ||
               Convert.ToInt16(maskedTextBox3.Text) < 1 || Convert.ToInt16(maskedTextBox3.Text) > 50 ||
               Convert.ToInt16(maskedTextBox4.Text) < 1 || Convert.ToInt16(maskedTextBox4.Text) > 20 ||
               Convert.ToInt16(maskedTextBox5.Text) < 1 || Convert.ToInt16(maskedTextBox5.Text) > 10)
            {
                MessageBox.Show("Zəhmət olmasa düzgün dəyər daxil edin", "Yanlış",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (textBox1.Text == "" || maskedTextBox2.Text == "" || maskedTextBox2.Text.Length != 9 ||
                    !textBox1.Text.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                errorProvider1.SetError(textBox1, "Zəhmət olmasa ad və soyad daxil edin");
                errorProvider2.SetError(maskedTextBox2, "Zəhmət olmasa tələbə kodun daxil edin");
            }
            else
            {
                int result =
                    Convert.ToInt16(maskedTextBox1.Text) +
                    Convert.ToInt16(maskedTextBox6.Text) +
                    Convert.ToInt16(maskedTextBox3.Text) +
                    Convert.ToInt16(maskedTextBox4.Text) +
                    Convert.ToInt16(maskedTextBox5.Text);
                string grade = result switch
                {
                    >= 91 and <= 100 => "A",
                    >= 81 and <= 90 => "B",
                    >= 71 and <= 80 => "C",
                    >= 61 and <= 70 => "D",
                    >= 51 and <= 60 => "E",
                    _ => "F",
                };
                dataGridView1.Rows.Add(textBox1.Text, maskedTextBox2.Text, result + " - " + grade);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            maskedTextBox1.Clear();
            maskedTextBox3.Clear();
            maskedTextBox4.Clear();
            maskedTextBox5.Clear();
            maskedTextBox6.Clear();
            textBox1.Clear();
            maskedTextBox2.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
