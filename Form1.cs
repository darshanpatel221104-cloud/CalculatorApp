using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class Form1 : Form
    {
        private TextBox txtDisplay;
        private double resultValue = 0;
        private string operationPerformed = "";
        private bool isOperationPerformed = false;

        public Form1()
        {
            InitializeCalculator();
        }

        private void InitializeCalculator()
        {
            this.Text = "Calculator";
            this.Size = new Size(300, 420);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            txtDisplay = new TextBox();
            txtDisplay.Text = "0";
            txtDisplay.Location = new Point(12, 12);
            txtDisplay.Size = new Size(260, 40);
            txtDisplay.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            txtDisplay.TextAlign = HorizontalAlignment.Right;
            txtDisplay.ReadOnly = true;
            this.Controls.Add(txtDisplay);

            string[] buttons = new string[] 
            {
                "7", "8", "9", "/",
                "4", "5", "6", "*",
                "1", "2", "3", "-",
                "C", "0", "=", "+"
            };

            int x = 12, y = 65;
            for (int i = 0; i < buttons.Length; i++)
            {
                Button btn = new Button();
                btn.Text = buttons[i];
                btn.Size = new Size(60, 60);
                btn.Location = new Point(x, y);
                btn.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

                if (buttons[i] == "C")
                {
                    btn.BackColor = Color.LightCoral;
                    btn.Click += new EventHandler(ButtonClear_Click);
                }
                else if (buttons[i] == "=")
                {
                    btn.BackColor = Color.LightGreen;
                    btn.Click += new EventHandler(ButtonEquals_Click);
                }
                else if (buttons[i] == "+" || buttons[i] == "-" || buttons[i] == "*" || buttons[i] == "/")
                {
                    btn.BackColor = Color.LightGray;
                    btn.Click += new EventHandler(Operator_Click);
                }
                else
                {
                    btn.BackColor = Color.WhiteSmoke;
                    btn.Click += new EventHandler(Button_Click);
                }

                this.Controls.Add(btn);

                x += 66; // Move right by 60 + 6 spacing
                if ((i + 1) % 4 == 0)
                {
                    x = 12; // Reset x to left margin
                    y += 66; // Move down by 60 + 6 spacing
                }
            }
        }

        private void Button_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0" || isOperationPerformed)
                txtDisplay.Clear();

            isOperationPerformed = false;
            Button button = (Button)sender;
            txtDisplay.Text = txtDisplay.Text + button.Text;
        }

        private void Operator_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            // Allow chain operations: e.g. 5 + 5 + ...
            if (resultValue != 0 && !isOperationPerformed)
            {
                ButtonEquals_Click(this, e);
            }

            operationPerformed = button.Text;
            resultValue = double.Parse(txtDisplay.Text);
            isOperationPerformed = true;
        }

        private void ButtonEquals_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(operationPerformed))
                return; // Nothing to do

            switch (operationPerformed)
            {
                case "+":
                    txtDisplay.Text = (resultValue + double.Parse(txtDisplay.Text)).ToString();
                    break;
                case "-":
                    txtDisplay.Text = (resultValue - double.Parse(txtDisplay.Text)).ToString();
                    break;
                case "*":
                    txtDisplay.Text = (resultValue * double.Parse(txtDisplay.Text)).ToString();
                    break;
                case "/":
                    double divisor = double.Parse(txtDisplay.Text);
                    if (divisor == 0)
                    {
                        MessageBox.Show("Cannot divide by zero!", "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtDisplay.Text = "0";
                        resultValue = 0;
                        operationPerformed = "";
                        return;
                    }
                    else
                    {
                        txtDisplay.Text = (resultValue / divisor).ToString();
                    }
                    break;
            }
            
            // Set for sequential operations, reset result so it takes new input properly
            resultValue = double.Parse(txtDisplay.Text);
            operationPerformed = ""; // Reset operation so we don't re-apply on immediate "=" repeatedly
            isOperationPerformed = true;
        }

        private void ButtonClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            resultValue = 0;
            operationPerformed = "";
            isOperationPerformed = false;
        }
    }
}
