using System;
using System.Windows.Forms;

namespace Lab17_Variant5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            comboTriangleType.SelectedIndex = 0;
        }

        private void comboTriangleType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = comboTriangleType.SelectedItem.ToString();

            if (selected == "Прямокутний")
            {
                lblA.Text = "Катет 1:";
                lblB.Text = "Катет 2:";
                lblAngle.Text = "Кут:";
                txtAngle.Text = "90";
                txtAngle.Enabled = false;
            }
            else if (selected == "Рівнобедрений")
            {
                lblA.Text = "Бічна сторона:";
                lblB.Text = "Основа:";
                lblAngle.Text = "Кут між ними:";
                txtAngle.Enabled = true;
                txtAngle.Text = "";
            }
            else if (selected == "Рівносторонній")
            {
                lblA.Text = "Сторона:";
                lblB.Text = "Сторона:";
                lblAngle.Text = "Кут:";
                txtB.Text = "";
                txtAngle.Text = "60";
                txtAngle.Enabled = false;
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                Triangle triangle;
                string selected = comboTriangleType.SelectedItem.ToString();

                if (selected == "Прямокутний")
                {
                    double a = double.Parse(txtA.Text);
                    double b = double.Parse(txtB.Text);

                    triangle = new RightTriangle(a, b);
                }
                else if (selected == "Рівнобедрений")
                {
                    double side = double.Parse(txtA.Text);
                    double baseSide = double.Parse(txtB.Text);
                    double angle = double.Parse(txtAngle.Text);

                    triangle = new IsoscelesTriangle(side, baseSide, angle);
                }
                else
                {
                    double side = double.Parse(txtA.Text);

                    triangle = new EquilateralTriangle(side);
                }

                double area = triangle.CalculateArea();
                double perimeter = triangle.CalculatePerimeter();

                txtResult.Text =
                    triangle.GetInfo() + Environment.NewLine +
                    "Площа = " + area.ToString("F2") + Environment.NewLine +
                    "Периметр = " + perimeter.ToString("F2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message, "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}