using System;
using System.Drawing;
using System.Windows.Forms;

namespace ComplexCalculator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private RichTextBox box;
        private Button num0, num1, num2, num3, num4, num5, num6, num7, num8, num9;
        private Button sum, diff, multi, div, equals, dota, mood, sqrt, C, CE;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            box = new RichTextBox();
            num1 = new Button(); num2 = new Button(); num3 = new Button();
            num4 = new Button(); num5 = new Button(); num6 = new Button();
            num7 = new Button(); num8 = new Button(); num9 = new Button(); num0 = new Button();
            sum = new Button(); diff = new Button(); multi = new Button(); div = new Button();
            equals = new Button(); dota = new Button(); mood = new Button(); sqrt = new Button();
            C = new Button(); CE = new Button();

            SuspendLayout();

            box.Location = new Point(12, 12);
            box.Size = new Size(281, 100);
            box.Text = "";

            
            num1.Text = "1"; num1.Size = new Size(55, 45); num1.Location = new Point(12, 203); num1.Click += num1_Click;
            num2.Text = "2"; num2.Size = new Size(55, 45); num2.Location = new Point(85, 203); num2.Click += num2_Click;
            num3.Text = "3"; num3.Size = new Size(55, 45); num3.Location = new Point(160, 203); num3.Click += num3_Click;
            num4.Text = "4"; num4.Size = new Size(55, 45); num4.Location = new Point(12, 277); num4.Click += num4_Click;
            num5.Text = "5"; num5.Size = new Size(55, 45); num5.Location = new Point(85, 277); num5.Click += num5_Click;
            num6.Text = "6"; num6.Size = new Size(55, 45); num6.Location = new Point(160, 277); num6.Click += num6_Click;
            num7.Text = "7"; num7.Size = new Size(55, 45); num7.Location = new Point(12, 352); num7.Click += num7_Click;
            num8.Text = "8"; num8.Size = new Size(55, 45); num8.Location = new Point(85, 352); num8.Click += num8_Click;
            num9.Text = "9"; num9.Size = new Size(55, 45); num9.Location = new Point(160, 352); num9.Click += num9_Click;
            num0.Text = "0"; num0.Size = new Size(55, 45); num0.Location = new Point(85, 429); num0.Click += num0_Click;

            
            sum.Text = "+"; sum.Size = new Size(55, 45); sum.Location = new Point(237, 203); sum.Click += sum_Click;
            diff.Text = "-"; diff.Size = new Size(55, 45); diff.Location = new Point(237, 277); diff.Click += diff_Click;
            multi.Text = "*"; multi.Size = new Size(55, 45); multi.Location = new Point(237, 352); multi.Click += multi_Click;
            div.Text = "/"; div.Size = new Size(55, 45); div.Location = new Point(237, 429); div.Click += div_Click;
            equals.Text = "="; equals.Size = new Size(55, 45); equals.Location = new Point(160, 429); equals.Click += equals_Click;
            dota.Text = "."; dota.Size = new Size(55, 45); dota.Location = new Point(12, 429); dota.Click += dota_Click;
            mood.Text = "%"; mood.Size = new Size(55, 45); mood.Location = new Point(238, 137); mood.Click += mood_Click;
            sqrt.Text = "Sqrt"; sqrt.Size = new Size(55, 45); sqrt.Location = new Point(161, 137); sqrt.Click += sqrt_Click;
            C.Text = "C"; C.Size = new Size(55, 45); C.Location = new Point(86, 137); C.Click += C_Click;
            CE.Text = "CE"; CE.Size = new Size(55, 45); CE.Location = new Point(12, 137); CE.Click += CE_Click;

            Controls.AddRange(new Control[] { box, num0, num1, num2, num3, num4, num5, num6, num7, num8, num9,
                                              sum, diff, multi, div, equals, dota, mood, sqrt, C, CE });

            ClientSize = new Size(307, 488);
            Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculator";

            ResumeLayout(false);
        }
    }
}
