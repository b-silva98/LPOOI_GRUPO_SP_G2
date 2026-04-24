using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ClassBases;

namespace Vistas
{
    public partial class FrmProducto : Form
    {
        public FrmProducto()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Producto p = new Producto();

            p.Prod_Codigo = textCodigo.Text;
            p.Prod_Categoria = textCategoria.Text;
            p.Prod_Descripcion = textDescripcion.Text;

            //Convertir precio a decimal
            p.Prod_Precio = Convert.ToDecimal(textPrecio.Text);

            MessageBox.Show("Producto guardado:\n" + "Codigo: " + p.Prod_Codigo + "\n" +
                "Descripcion: " + p.Prod_Descripcion + "\n" +
                "Precio: " + p.Prod_Precio);
        }
    }
}
