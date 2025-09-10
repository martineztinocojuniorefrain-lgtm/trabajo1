using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjercioPv
{
 
    public partial class Form1 : Form
    {
        static  int intento=0;
        public Form1()
        {
            InitializeComponent();
        }

        private void BtCalcular_Click(object sender, EventArgs e)
        {
            double peso = double.Parse(StPeso.Text);
            double altura = double.Parse(stAltura.Text);
            double imc;
            imc =  peso/(altura* altura);
            if (imc < 16)
            {
                MessageBox.Show("Delgadez Severa");
            }
            else if (imc > 16 && imc < 18.5)
            {
                MessageBox.Show("Delgadez Moderada");
            }
            else if(imc > 18.5 &&  imc <25)  
            {
                MessageBox.Show("Peso Normal");
            }else if(imc >25 &&  imc <= 30)
            {
                MessageBox.Show("Sobre Peso");
            }else if (imc >= 30 && imc <= 35)
            {
                MessageBox.Show("Obesidad Grado I");
            }else if (imc <=35 && imc >= 40)
            {
                MessageBox.Show("Obesidad Grado II");
            }else if (imc > 40)
            {
                MessageBox.Show("Obesidad Grado III");
            }


        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }


        private void stContador_TextChanged(object sender, EventArgs e)
        {
            

                
        }

        private void btClick_Click(object sender, EventArgs e)
        {
            int contador = 0;
            if (!string.IsNullOrEmpty(lbContador.Text))
            {
                contador = int.Parse(lbContador.Text);
            }

            contador++;
            lbContador.Text = contador.ToString();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lbContador.Text = "0";
        }

        private void btConver_Click(object sender, EventArgs e)
        {
            double valor;

            if (!string.IsNullOrEmpty(tbFaren.Text)) 
            {
                if (double.TryParse(tbFaren.Text, out valor))
                {
                    double celsius = (valor - 32) * 5.0 / 9.0;
                    lbCelsisus.Text = celsius.ToString("0.00");
                }
                else
                {
                    MessageBox.Show("Ingrese un valor numerico valido en Fahrenheit");
                }
            }
            else if (!string.IsNullOrEmpty(tbCelsius.Text)) 
            {
                if (double.TryParse(tbCelsius.Text, out valor))
                {
                    double fahrenheit = (valor * 9.0 / 5.0) + 32;
                    lbFaren.Text = fahrenheit.ToString("0.00");
                }
                else
                {
                    MessageBox.Show("Ingrese un valor numerico valido en Celsius");
                }
            }
            else
            {
                MessageBox.Show("Ingrese un valor en una de las casillas");
            }
        }




        private void stFahrenheit_Click(object sender, EventArgs e)
        {

        }

        private void lbCelsisus_Click(object sender, EventArgs e)
        {

        }

        private void tbCelsius_TextChanged(object sender, EventArgs e)
        {

        }

        private void btIniciar_Click(object sender, EventArgs e)
        {
            string usuario = stUsuario.Text;
            string clave = stClave.Text;


            if (usuario == "junior@gmail.com" && clave == "12345")
            {
                MessageBox.Show("Bienvenido " + usuario);
                intento = 0;
            }
            else
            {
                intento++;
                if (intento < 3)
                {
                    MessageBox.Show("Usuario o clave incorrectos. Intento " + intento + " de 3.");

                }
                else
                {
                    MessageBox.Show("Has superado el numero maximo de intentos.");
                    btIniciar.Enabled = false;
                    Close();
                }
            }
        }
    }
}
