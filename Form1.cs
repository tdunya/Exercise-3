using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace ComplexCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void CE_Click(object sender, EventArgs e)
        {
            box.Text = "0";
        }

        private void C_Click(object sender, EventArgs e)
        {
            if (box.Text.Length > 1)
                box.Text = box.Text.Substring(0, box.Text.Length - 1);
            else
                box.Text = "0";
        }

        private void num0_Click(object sender, EventArgs e) => AppendNumber("0");
        private void num1_Click(object sender, EventArgs e) => AppendNumber("1");
        private void num2_Click(object sender, EventArgs e) => AppendNumber("2");
        private void num3_Click(object sender, EventArgs e) => AppendNumber("3");
        private void num4_Click(object sender, EventArgs e) => AppendNumber("4");
        private void num5_Click(object sender, EventArgs e) => AppendNumber("5");
        private void num6_Click(object sender, EventArgs e) => AppendNumber("6");
        private void num7_Click(object sender, EventArgs e) => AppendNumber("7");
        private void num8_Click(object sender, EventArgs e) => AppendNumber("8");
        private void num9_Click(object sender, EventArgs e) => AppendNumber("9");

        private void AppendNumber(string number)
        {
            if (box.Text == "0")
                box.Text = number;
            else
                box.Text += number;
        }

        private void dota_Click(object sender, EventArgs e)
        {
            if (!box.Text.EndsWith(".") && !GetLastNumber().Contains("."))
                box.Text += ".";
        }

        private void sum_Click(object sender, EventArgs e) => AppendOperator("+");
        private void diff_Click(object sender, EventArgs e) => AppendOperator("-");
        private void multi_Click(object sender, EventArgs e) => AppendOperator("*");
        private void div_Click(object sender, EventArgs e) => AppendOperator("/");
        private void mood_Click(object sender, EventArgs e) => AppendOperator("%");

        private void AppendOperator(string op)
        {
            if (box.Text.Length == 0) return;
            char lastChar = box.Text.Last();
            if (char.IsDigit(lastChar) || lastChar == '.')
                box.Text += op;
        }

        private string GetLastNumber()
        {
            string text = box.Text;
            int i = text.Length - 1;
            while (i >= 0 && (char.IsDigit(text[i]) || text[i] == '.')) i--;
            return text.Substring(i + 1);
        }

        private void sqrt_Click(object sender, EventArgs e)
        {
            try
            {
                double number = double.Parse(box.Text);
                if (number < 0)
                {
                    MessageBox.Show("Mənfi ədədin kvadrat kökü alınmır!", "Error");
                    return;
                }
                box.Text = Math.Sqrt(number).ToString();
            }
            catch
            {
                MessageBox.Show("Düzgün ədəd daxil edin.", "Error");
            }
        }

        private void equals_Click(object sender, EventArgs e)
        {
            try
            {
                string expression = box.Text.Replace("*", "*").Replace("%", "/100").Replace(",", ".");
                if (expression.Contains("/0"))
                {
                    MessageBox.Show("0-a bölmək mümkün deyil!", "Error");
                    return;
                }
                var result = new DataTable().Compute(expression, null);
                box.Text = result.ToString();
            }
            catch
            {
                MessageBox.Show("Daxil edilmiş ifadə düzgün deyil.", "Error");
            }
        }
    }
}
