using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Calculator
{
    public partial class Form1 : Form
    {
        double num1;
        double num2;
        string dzialanie;
        double value;
        double valuepercent;

        private const string numFormat = "0.#######";

        //System.Globalization.CultureInfo.InvariantCulture

        
        public Form1()
        {
            InitializeComponent();
        }


        private void Allbutton_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error" || textBox1.Text == "NaN")
            {
                textBox1.Clear();
            }

            textBox1.Text += ((System.Windows.Forms.Button)sender).Text;
        }

        private double ReadNumber()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
                return 0;

            if (!double.TryParse(textBox1.Text, NumberStyles.Float,
                CultureInfo.InvariantCulture, out double number))
            {
                textBox1.Text = "Error";
                return 0;
            }

            return number;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }


        private double Count(double a, double b, string op)    //Counting method
        {
            switch (op)
            {
                case "+": return a + b;
                case "-": return a - b;                                                            
                case "*": return a * b;
                case "/": return b == 0 ? double.NaN : a / b;
                case "x": return Math.Pow(a, b);
                default: return double.NaN;

            }
        }

        private double PercentCount(double a, double b, string op)      //counting Percent method
        {
            switch (op)
            {
                case "+": return a + (a * b / 100);
                case "-": return a - (a * b / 100);
                case "*": return a * (b / 100);
                case "/":
                    if (b == 0)
                        return double.NaN;   

                    return a / (b / 100);
                default: return double.NaN;
            }
        }


        private void BtnCzyscyc_Click(object sender, EventArgs e)   //clear
        {

            {
                textBox1.Clear();                                                                           
                num1 = 0;
                dzialanie = "";
            }

        }

        private void BtnDodac_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                textBox1.Text == "Error" ||
                textBox1.Text == "NaN")
            {
                return;
            }

            num1 = ReadNumber();

            textBox1.Clear();

            dzialanie = "+";
        }


        private void BtnMinus_Click(object sender, EventArgs e)     //minus 
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                textBox1.Text = "-";
            }
            else if (textBox1.Text == "-")
            {                                                  
                return;
            }
            else
            {

                num1 = ReadNumber(); 

                textBox1.Clear();

                dzialanie = "-";
            }

        }

        private void BtnMultiply_Click(object sender, EventArgs e)      // mnozenie
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                return;
            }
            else
            {
                num1 = ReadNumber();                               

                textBox1.Clear();

                dzialanie = "*";
            }
        }

        private void BtnDivided_Click(object sender, EventArgs e)     //divided
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                return;
            }
            else
            {
                                                    
                num1 = ReadNumber();

                textBox1.Clear();

                dzialanie = "/";
            }
        }

        private void percentBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                textBox1.Text == "Error" ||
                textBox1.Text == "NaN")
            {
                return;
            }

            num2 = ReadNumber();

            // percent from one number
            if (string.IsNullOrEmpty(dzialanie))
            {
                double selfPercent = num2 / 100.0;
                textBox1.Text = selfPercent.ToString(numFormat, CultureInfo.InvariantCulture);
                return;
            }

            // if operator is chosen 
            double result = PercentCount(num1, num2, dzialanie);

            if (double.IsNaN(result) || double.IsInfinity(result))
            {
                textBox1.Text = "Error";
            }
            else
            {
                textBox1.Text = result.ToString(numFormat, CultureInfo.InvariantCulture);
            }

            dzialanie = "";
        }

        private void BtnSqrt_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, NumberStyles.Float,
                CultureInfo.InvariantCulture, out num1))
            {
                textBox1.Text = "Error";
                return;
            }

            value = Math.Sqrt(num1);

            if (double.IsNaN(value))
            {
                textBox1.Text = "Error";
                return;
            }

            textBox1.Text = value.ToString(numFormat, CultureInfo.InvariantCulture);
        }

        private void pow2Btn_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, NumberStyles.Float,
                CultureInfo.InvariantCulture, out num1))
            {
                textBox1.Text = "Error";
                return;
            }

            value = Math.Pow(num1, 2);
            textBox1.Text = value.ToString(numFormat, CultureInfo.InvariantCulture);
        }

        private void Pow3Btn_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, NumberStyles.Float,
                CultureInfo.InvariantCulture, out num1))
            {
                textBox1.Text = "Error";
                return;
            }

            value = Math.Pow(num1, 3);
            textBox1.Text = value.ToString(numFormat, CultureInfo.InvariantCulture);
        }

        private void PowxBtn_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, NumberStyles.Float,
                CultureInfo.InvariantCulture, out num1))
            {
                textBox1.Text = "Error";
                return;
            }

            dzialanie = "x";
            textBox1.Clear();
        }

        private void BtnEquals_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) ||
                string.IsNullOrEmpty(dzialanie))
            {
                return;
            }

            num2 = ReadNumber();
            value = Count(num1, num2, dzialanie);

            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                textBox1.Text = "Error";
            }
            else
            {
                textBox1.Text = value.ToString(numFormat, CultureInfo.InvariantCulture);
            }

            dzialanie = "";
        }

        private void ComaBtn_Click(object sender, EventArgs e)    // adds ","
        {                                                                   
            if (!textBox1.Text.Contains("."))
            {
                textBox1.Text = textBox1.Text + ".";
            }
        }

        private void BckspcBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) ||
                textBox1.Text == "Error" ||
                textBox1.Text == "NaN")
                return;

            textBox1.Text = textBox1.Text.Remove(textBox1.Text.Length - 1);
        }

        private void changeBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) ||
                textBox1.Text == "Error" ||
                textBox1.Text == "NaN")
                return;

            if (textBox1.Text[0] == '-')
                textBox1.Text = textBox1.Text.Remove(0, 1);
            else
                textBox1.Text = "-" + textBox1.Text;
        }

        private void divided2btn_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, NumberStyles.Float,
                CultureInfo.InvariantCulture, out num1))
            {
                textBox1.Text = "Error";
                return;
            }

            double value = num1 / 2;
            textBox1.Text = value.ToString(numFormat, CultureInfo.InvariantCulture);
        }

        private void SqrtBtn3_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, NumberStyles.Float,
                CultureInfo.InvariantCulture, out num1))
            {
                textBox1.Text = "Error";
                return;
            }

            value = Math.Cbrt(num1);

            textBox1.Text = value.ToString(numFormat, CultureInfo.InvariantCulture);
        }

        private void BtnPi_Click(object sender, EventArgs e)      // pi
        {
            double pinum = Math.PI;

            textBox1.Text = pinum.ToString(numFormat, System.Globalization.CultureInfo.InvariantCulture);           
        }
    }
}
