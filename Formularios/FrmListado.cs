using MySql.Data.MySqlClient;
using PRUEBA.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRUEBA.Formularios
{
    public partial class FrmListado : Form
    {
        public FrmListado()
        {
            InitializeComponent();
       

            // Configuración del DataGridView
            dgvEquipos.ReadOnly = true;
            dgvEquipos.AllowUserToAddRows = false;
            dgvEquipos.AllowUserToDeleteRows = false;
            dgvEquipos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvEquipos.MultiSelect = false;
            dgvEquipos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Cargar los registros al abrir el formulario
            CargarListado();
        }

        // CARGAR TODOS LOS CELULARES
        private void CargarListado()
        {
            try
            {
                CConexion conexion = new CConexion();

                using (MySqlConnection cn = conexion.EstablecerConexion())
                {
                    cn.Open();

                    string consulta = @"SELECT
                                        id_equipo,
                                        marca,
                                        modelo,
                                        falla,
                                        estado,
                                        fecha_recepcion,
                                        tiene_chip,
                                        prestadora
                                        FROM equipos
                                        ORDER BY id_equipo DESC";

                    using (MySqlDataAdapter adaptador =
                           new MySqlDataAdapter(consulta, cn))
                    {
                        DataTable tabla = new DataTable();

                        adaptador.Fill(tabla);

                        dgvEquipos.DataSource = tabla;
                    }
                }

                // Cambiar los títulos de las columnas
                if (dgvEquipos.Columns.Count > 0)
                {
                    dgvEquipos.Columns["id_equipo"].HeaderText = "ID";
                    dgvEquipos.Columns["marca"].HeaderText = "Marca";
                    dgvEquipos.Columns["modelo"].HeaderText = "Modelo";
                    dgvEquipos.Columns["falla"].HeaderText = "Falla";
                    dgvEquipos.Columns["estado"].HeaderText = "Estado";
                    dgvEquipos.Columns["fecha_recepcion"].HeaderText =
                        "Fecha de recepción";
                    dgvEquipos.Columns["tiene_chip"].HeaderText = "Tiene chip";
                    dgvEquipos.Columns["prestadora"].HeaderText = "Prestadora";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar el listado: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ACTUALIZAR LISTADO
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarListado();
            MessageBox.Show("Listado actualizado correctamente.");
        }

        // CERRAR FORMULARIO
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        // ABRIR FORMULARIO ALTA
        private void btnAlta_Click(object sender, EventArgs e)
        {
            FrmAlta ventana = new FrmAlta();
            ventana.ShowDialog();

            CargarListado();
        }

        // ABRIR FORMULARIO BAJA
        private void btnBaja_Click(object sender, EventArgs e)
        {
            FrmBaja ventana = new FrmBaja();
            ventana.ShowDialog();

            CargarListado();
        }

        // ABRIR FORMULARIO MODIFICAR
        private void btnModificar_Click(object sender, EventArgs e)
        {
            FrmModificar ventana = new FrmModificar();
            ventana.ShowDialog();

            CargarListado();
        }

    }
}
