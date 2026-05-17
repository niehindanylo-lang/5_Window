using System;
using System.Windows.Forms;

namespace _5_Window
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtWidth.Text, out double widthCm) || !double.TryParse(txtHeight.Text, out double heightCm))
            {
                lblTotalCost.Text = "¬вед≥ть розм≥ри!";
                return;
            }

            double widthM = widthCm / 100.0;
            double heightM = heightCm / 100.0;
            double area = widthM * heightM;

            double pricePerMeter = rbtSingle.Checked ? 250.0 : 300.0;
            double totalCost = area * pricePerMeter;

            if (chkSill.Checked)
            {
                totalCost += 100.0;
            }
            if (chkEbb.Checked)
            {
                totalCost += 70.0;
            }
            if (chkDelivery.Checked)
            {
                totalCost += 50.0;
            }

            lblTotalCost.Text = totalCost.ToString("F2") + " грн.";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}