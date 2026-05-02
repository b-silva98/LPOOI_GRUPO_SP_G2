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

        List<Roles> listaRoles = new List<Roles>()
        {
            new Roles{Rol_Codigo = 1, Rol_Descripcion = "Administrador"},
            new Roles{Rol_Codigo = 2, Rol_Descripcion = "Operador"},
            new Roles{Rol_Codigo = 3, Rol_Descripcion = "Auditor"}
        };
        List<Usuario> listaUsuarios = new List<Usuario>()
        {
            new Usuario{Usu_ID = 1, Usu_ApellidoNombre = "Silva Brian", Usu_NombreUsuario = "brian", Usu_Contrasenia =  "123", 
                Rol_Codigo= 1},
            new Usuario{Usu_ID = 2, Usu_ApellidoNombre = "Gareca Ana", Usu_NombreUsuario = "ana", Usu_Contrasenia = "123", Rol_Codigo = 2},
            new Usuario{Usu_ID = 3, Usu_ApellidoNombre = "Aleman Victor", Usu_NombreUsuario = "victor", Usu_Contrasenia = "123", Rol_Codigo = 3}
        };

        private void btnIngresar_Click(object sender, EventArgs e)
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
            }
        }
        private void FrmLogin_Load(object sender, EventArgs e)
        {
        }

        private void btnIngresar_MouseHover(object sender, EventArgs e)
        {
            btnIngresar.BackColor = System.Drawing.Color.LightBlue;
        }

        private void btnIngresar_MouseLeave(object sender, EventArgs e)
        {
            btnIngresar.BackColor = System.Drawing.SystemColors.Control;
        }


    }
}