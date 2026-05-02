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
            c.Cli_Nombre = textNombre.Text;
            c.Cli_Apellido = textApellido.Text;
            c.Cli_DNI = textDNI.Text;
            c.Cli_Direccion = textDireccion.Text;
            c.OS_CUIT = textCUIT.Text;
            c.Cli_NroCarnet = textNroCarnet.Text;


            MessageBox.Show("Cliente guardado: " + c.Cli_Nombre + " " + c.Cli_Apellido);

            textDNI.Clear();
            textNombre.Clear();
            textApellido.Clear();
            textDireccion.Clear();
            textCUIT.Clear();
            textNroCarnet.Clear();
        }

        private void FrmCliente_Load(object sender, EventArgs e)
        {

        }
    }
}
