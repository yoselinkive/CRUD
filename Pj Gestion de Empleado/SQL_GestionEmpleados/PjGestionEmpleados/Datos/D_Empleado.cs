using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PjGestionEmpleados.Datos
{
    public class D_Empleado
    {
public DataTable listar_Empleados(string cBusqueda){
            SqlDataReader resultado;
            DataTable tabla = new DataTable();
            SqlConnection sqlcon = new SqlConnection();

            try
            {
                sqlcon = Conexion.crearInstancia().crearConexion();
                SqlCommand comando = new SqlCommand("SP_LISTAR_EMPLEADOS", sqlcon);
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("cBusqueda", SqlDbType.VarChar).Value = cBusqueda;
                sqlcon.Open();

                resultado = comando.ExecuteReader();
                tabla.Load(resultado);

                return tabla; 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw ex;
            }
            finally
            {
                if (sqlcon.State== ConnectionState.Open) sqlcon.Close();               
            }
        }        
        
    }
}
