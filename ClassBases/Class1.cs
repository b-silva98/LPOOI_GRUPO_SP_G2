using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClassBases
{
    public class Cliente
    {
        public string Cli_DNI { get; set; }
        public string Cli_Apellido { get; set; }
        public string Cli_Nombre { get; set; }
        public string Cli_Direccion { get; set; }
        public string OS_CUIT { get; set; }
        public string Cli_NroCarnet { get; set; }
    }

    public class Producto
    {
        public string Prod_Codigo { get; set; }
        public string Prod_Categoria { get; set; }
        public string Prod_Descripcion { get; set; }
        public decimal Prod_Precio { get; set; }
    }

    public class ObraSocial
    {
        public string OS_CUIT { get; set; }
        public string OS_RazonSocial { get; set; }
        public string OS_Direccion { get; set; }
        public string OS_Telefono { get; set; }
    }

    public class Usuario
    {
        public int Usu_ID { get; set; }
        public string Usu_NombreUsuario { get; set; }
        public string Usu_Contrasenia { get; set; }
        public string Usu_ApellidoNombre { get; set; }
        public string Rol_Codigo { get; set; }
    }

    public class Roles
    {
        public int Rol_Codigo { get; set; }
        public string Rol_Descripcion { get; set; }
    }
}
