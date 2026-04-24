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
    public partial class FrmCliente : Form
    {
        public FrmCliente()
        {
            InitializeComponent();
        }

        private void txtDNI_Click(object sender, EventArgs e)
        {
            Cliente c = new Cliente();
            c.Cli_DNI = textDNI.Text;
            c.Cli_Nombre = textNombre.Text;

            MessageBox.Show("Cliente guardado: " + c.Cli_Nombre);

            textDNI.Clear();
            textNombre.Clear();
        }
    }
}
