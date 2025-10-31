using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SomaNumeros
{
    public partial class Soma : Form
    {
        public Soma()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num1 = int.Parse(txtnum1.Text);
            int num2 = int.Parse(txt2.Text);

            int soma = num1 + num2;

            MessageBox.Show("A soma é:" + soma);
        }

        private void btnSubtracao_Click(object sender, EventArgs e)
        {

            float num1 = float.Parse(txtnum1.Text);
            float num2 = float.Parse(txt2.Text);

            float sub = num1 - num2;

            MessageBox.Show("" + sub);
        }

        private void btndiv_Click(object sender, EventArgs e)
        {

            float num1 = float.Parse(txtnum1.Text);
            float num2 = float.Parse(txt2.Text);

            float div = num1 / num2;

            MessageBox.Show("" + div);
        }

        private void btnmulti_Click(object sender, EventArgs e)
        {



        }
    }
    }

