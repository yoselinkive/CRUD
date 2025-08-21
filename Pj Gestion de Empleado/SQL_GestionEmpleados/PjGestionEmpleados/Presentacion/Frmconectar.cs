using PjGestionEmpleados.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PjGestionEmpleados.Presentacion
{
    public partial class Frmconectar: Form
    {
        public Frmconectar()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection sqlcon = new SqlConnection();

            sqlcon = Conexion.crearInstancia().crearConexion();

            try
            {
                sqlcon.Open();
                MessageBox.Show("Conexion exitosa");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Conexion fallida");
                MessageBox.Show(ex.Message);

            
            }
        }
    }
}
