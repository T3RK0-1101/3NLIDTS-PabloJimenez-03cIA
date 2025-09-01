using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_PabloJimenez_03cIA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Ocultar el MessageBox para una experiencia más fluida.
            txtCelcius.Clear();
            txtFahrenheit.Clear();
            txtKelvin.Clear();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            float inputValue;

            if (float.TryParse(txtCelcius.Text, out inputValue))
            {
                // Conversión de Celsius
                CalculateFromCelsius(inputValue);
            }
            else if (float.TryParse(txtFahrenheit.Text, out inputValue))
            {
                // Conversión de Fahrenheit
                CalculateFromFahrenheit(inputValue);
            }
            else if (float.TryParse(txtKelvin.Text, out inputValue))
            {
                // Conversión de Kelvin
                CalculateFromKelvin(inputValue);
            }
            else
            {
                MessageBox.Show("Por favor, ingrese un valor numérico válido en un solo campo.", "Error de entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateFromCelsius(float celsius)
        {
            float fahrenheit = (celsius * 9 / 5) + 32;
            float kelvin = celsius + 273.15f; // Usar 273.15 para mayor precisión.

            txtFahrenheit.Text = fahrenheit.ToString("F2"); // Formato a 2 decimales
            txtKelvin.Text = kelvin.ToString("F2");
        }

        private void CalculateFromFahrenheit(float fahrenheit)
        {
            float celsius = (fahrenheit - 32) * 5 / 9;
            float kelvin = ((fahrenheit - 32) * 5 / 9) + 273.15f;

            txtCelcius.Text = celsius.ToString("F2");
            txtKelvin.Text = kelvin.ToString("F2");
        }

        private void CalculateFromKelvin(float kelvin)
        {
            float celsius = kelvin - 273.15f;
            float fahrenheit = ((kelvin - 273.15f) * 9 / 5) + 32;

            txtCelcius.Text = celsius.ToString("F2");
            txtFahrenheit.Text = fahrenheit.ToString("F2");
        }

    }
}
