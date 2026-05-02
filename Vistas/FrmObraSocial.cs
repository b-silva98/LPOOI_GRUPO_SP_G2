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
    public partial class FrmObraSocial : Form
    {
        public FrmObraSocial()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            ObraSocial os = new ObraSocial();

            os.OS_CUIT = textCUIT.Text;
            os.OS_RazonSocial = textRazonSocial.Text;
            os.OS_Direccion = textDireccion.Text;
            os.OS_Telefono = textTelefono.Text;

            MessageBox.Show("Obra Social guardada:\n" +
                "CUIT: " + os.OS_CUIT + "\n" +
                "Nombre: " + os.OS_RazonSocial);

        }
    }
}
       
