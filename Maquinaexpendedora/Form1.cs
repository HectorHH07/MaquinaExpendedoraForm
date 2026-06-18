using MaquinaExpendedora;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;

namespace Maquinaexpendedora
{
    public partial class Form1 : Form
    {
        Productos p1 = new Productos("Gansito", 20, 30);
        Productos p2 = new Productos("Sabritas", 17, 6);
        Productos p3 = new Productos("Gomitas", 25, 23);
        Productos p4 = new Productos("Galleta", 54, 10);

        public Form1()
        {
            InitializeComponent();
            CmbProductos.Items.Add("Gansitos");
            CmbProductos.Items.Add("Sabritas");
            CmbProductos.Items.Add("Gomitas");
            CmbProductos.Items.Add("Galleta");
            CmbProductos.SelectedIndex = 0;
            ActualizarTodo();

        }
        private void btncomprar_Click(object sender, EventArgs e)
        {
            string seleccion = CmbProductos.SelectedItem.ToString();
            int cantidad = (int)numproductos.Value;
            string resultado = "";


            switch (seleccion)
            {
                case "Gansitos": resultado = p1.CompraProducto(cantidad); break;
                case "Sabritas": resultado = p2.CompraProducto(cantidad); break;
                case "Gomitas": resultado = p3.CompraProducto(cantidad); break;
                case "Galleta": resultado = p4.CompraProducto(cantidad); break;
            }


            MessageBox.Show(resultado);
            ActualizarTodo();
            numproductos.Value = 0;
        }
        private void ActualizarTodo()
        {

            lblstockGansito.Text = "Stock: " + p1.Stock;
            lblstockSabrita.Text = "Stock: " + p2.Stock;
            lblstockGomita.Text = "Stock: " + p3.Stock;
            lblstockgalleta.Text = "Stock: " + p4.Stock;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }


    }
}
