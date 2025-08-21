using PjGestionEmpleados.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PjGestionEmpleados.Presentacion
{
    public partial class FrmEmpleados: Form
    {


        public FrmEmpleados()
            {
                InitializeComponent();
            }

            #region "Metodos"
            private void cargarEmpleados(string cBusqueda)
            {
                D_Empleado Datos = new D_Empleado();
                dgvLista.DataSource = Datos.listar_Empleados(cBusqueda);

                FormatoListaEmpleados();
            }

            private void FormatoListaEmpleados()
            {
                dgvLista.Columns[0].Width = 45;
                dgvLista.Columns[1].Width = 170;
                dgvLista.Columns[2].Width = 170;
                dgvLista.Columns[3].Width = 50;
            }

        private void CargarDepartamentos()
        {
            D_Departamento Datos = new D_Departamento();
            cmbDepartamento.DataSource = Datos.listar_Departamentos();
            cmbDepartamento.ValueMember = "id_departamento";
            cmbDepartamento.DisplayMember = "nombre_departamento";
            cmbDepartamento.SelectedIndex = -1;

        }
        private void CargarCargos()
        {
            D_Cargos Datos = new D_Cargos();
            cmbCargo.DataSource = Datos.listar_Cargos();
            cmbCargo.ValueMember = "id_cargo";
            cmbCargo.DisplayMember = "nombre_cargo";
            cmbCargo.SelectedIndex = -1;

        }


        #endregion



        private void FrmEmpleados_Load(object sender, EventArgs e)
            {
                cargarEmpleados("%");
                CargarCargos();
            }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            cargarEmpleados(txtBuscar.Text);

        }

        private void cmbDepartamento_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbCargo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDireccion_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTelefono_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSalario_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpFechaNacimiento_ValueChanged(object sender, EventArgs e)
        {

        }

        
        
    }

    }


