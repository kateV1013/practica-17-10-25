using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EstructuraDinamica
{
    public partial class Form1 : Form
    {
        Stack <int> pila = new Stack<int>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btNum_Click(object sender, EventArgs e)
        {
            int edad = int.Parse(txtNum.Text);
            pila .Push(edad);
            Mostrar();
        }
        private void Mostrar()
        {
           string msn = "";
            foreach (int edad in pila)
                {
                    msn += " " + edad + " |";
                }
            lblEdades.Text = msn;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (pila.Count > 0)
            {
                pila.Pop();
                Mostrar();
            }
            else
            {
                MessageBox.Show("La pila está vacía.");
            }
        }

        private void BtnMostrar_Click(object sender, EventArgs e)
        {
            if (pila.Count == 0)
            {
                MessageBox.Show($"{pila.Peek()}");
            }
            else
            { 
                MessageBox.Show("La pila está vacía.");
            }
            
        }
        //Ordenar de mayor a menor
        private void BtnOrdenar_Click(object sender, EventArgs e)
        {
            ordenar();
        }
            
            
        
        private void ordenar()
        { 
            Stack<int> pilaAux = new Stack<int>();

            while (pila.Count > 0)
            {
                int temp = pila.Pop();
                while (pilaAux.Count > 0 && pilaAux.Peek() > temp)
                {
                    pila.Push(pilaAux.Pop());
                }
                pilaAux.Push(temp);
            }
            pila = pilaAux;

            string msn = "";
            foreach (int edad in pila)
            {
                msn += " " + edad + " |";
            }
            lblEdades.Text = msn;
        }
        
       

    }
}
