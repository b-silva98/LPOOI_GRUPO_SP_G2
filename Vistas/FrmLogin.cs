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
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        List<Usuario> listaUsuarios = new List<Usuario>()
        {
            new Usuario{Usu_NombreUsuario="admin", Usu_Contrasenia="123"},
            new Usuario{Usu_NombreUsuario="operador", Usu_Contrasenia="123"},
            new Usuario{Usu_NombreUsuario="auditor", Usu_Contrasenia="123"}
        };

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                var user = listaUsuarios.FirstOrDefault(u =>
                    u.Usu_NombreUsuario == textUsuario.Text &&
                    u.Usu_Contrasenia == textPasword.Text);

                if (user != null)
                {
                    MessageBox.Show("Bienvenido " + user.Usu_NombreUsuario);

                    FrmPrincipal f = new FrmPrincipal();
                    f.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraña incorrectos");

                    textUsuario.Clear();
                    textPasword.Clear();

                    textPasword.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        

        private void btnIngresar_MouseHover(object sender, EventArgs e)
        {
            btnIngresar.BackColor = Color.Green;
        }

        private void btnIngresar_MauseLeave(object sender, EventArgs e)
        {
            btnIngresar.BackColor = SystemColors.Control;
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        { 
        }
    }
}
