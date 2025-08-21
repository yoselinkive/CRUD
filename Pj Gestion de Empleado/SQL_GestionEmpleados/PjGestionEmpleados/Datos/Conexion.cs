using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PjGestionEmpleados.Datos
{
    public class Conexion
    {
        private string Base;
        private string servidor;
        private string Usuario;
        private string Clave;
        private static Conexion con = null;

        //Constructor de la clase
        private Conexion()
        {
            this.servidor = "Tatiana\\SQLEXPRESS";
            this.Base = "bd_gestion_empleados";
            this.Usuario = "Yos";
            this.Clave = "namu21222";
        }

        public SqlConnection crearConexion()
        {
            SqlConnection cadena = new SqlConnection();

            try
            {
                cadena.ConnectionString = "server=" + this.servidor +
                                          "; DataBase= " + this.Base +
                                          ";user id= " + this.Usuario +
                                          "; password= " + this.Clave;
            }
            catch (Exception ex)
            {
                cadena = null;
                throw ex;
            }

            return cadena;
        }
        public static Conexion crearInstancia()
        {
            if (con == null)
            {
                con = new Conexion();
            }

            return con;
        }
    }
}