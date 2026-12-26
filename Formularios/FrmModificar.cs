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
    public partial class FrmModificar : Form
    {
        public FrmModificar()
        {
            InitializeComponent();

            cmbEstado.Items.Add("Recibido");
            cmbEstado.Items.Add("En reparación");
            cmbEstado.Items.Add("Reparado");
            cmbEstado.Items.Add("Entregado");

            cmbPrestadora.Items.Add("Personal");
            cmbPrestadora.Items.Add("Claro");
            cmbPrestadora.Items.Add("Movistar");

            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPrestadora.DropDownStyle = ComboBoxStyle.DropDownList;
        }

    




        // BUSCAR CELULAR
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Ingresá un ID válido.");
                txtId.Focus();
                return;
            }

            try
            {
                CConexion conexion = new CConexion();

                using (MySqlConnection cn = conexion.EstablecerConexion())
                {
                    cn.Open();

                    string consulta = @"SELECT *
                                        FROM equipos
                                        WHERE id_equipo = @id";

                    using (MySqlCommand comando =
                           new MySqlCommand(consulta, cn))
                    {
                        comando.Parameters.AddWithValue("@id", id);

                        using (MySqlDataReader lector =
                               comando.ExecuteReader())
                        {
                            if (lector.Read())
                            {
                                txtMarca.Text = lector["marca"].ToString();
                                txtModelo.Text = lector["modelo"].ToString();
                                txtFalla.Text = lector["falla"].ToString();

                                cmbEstado.SelectedItem =
                                    lector["estado"].ToString();

                                cmbPrestadora.SelectedItem =
                                    lector["prestadora"].ToString();

                                if (lector["fecha_recepcion"] != DBNull.Value)
                                {
                                    dtpRecepcion.Value =
                                        Convert.ToDateTime(
                                            lector["fecha_recepcion"]);
                                }

                                chkChip.Checked =
                                    Convert.ToBoolean(lector["tiene_chip"]);
                            }
                            else
                            {
                                MessageBox.Show("No se encontró el celular.");
                                LimpiarCampos();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }

        // GUARDAR MODIFICACIONES
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Primero buscá un celular.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMarca.Text) ||
                string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(txtFalla.Text))
            {
                MessageBox.Show("Completá todos los campos.");
                return;
            }

            if (cmbEstado.SelectedIndex == -1 ||
                cmbPrestadora.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccioná el estado y la prestadora.");
                return;
            }

            try
            {
                CConexion conexion = new CConexion();

                using (MySqlConnection cn = conexion.EstablecerConexion())
                {
                    cn.Open();

                    string consulta = @"UPDATE equipos SET
                                        marca = @marca,
                                        modelo = @modelo,
                                        falla = @falla,
                                        estado = @estado,
                                        fecha_recepcion = @fecha,
                                        tiene_chip = @chip,
                                        prestadora = @prestadora
                                        WHERE id_equipo = @id";

                    using (MySqlCommand comando =
                           new MySqlCommand(consulta, cn))
                    {
                        comando.Parameters.AddWithValue(
                            "@marca", txtMarca.Text.Trim());

                        comando.Parameters.AddWithValue(
                            "@modelo", txtModelo.Text.Trim());

                        comando.Parameters.AddWithValue(
                            "@falla", txtFalla.Text.Trim());

                        comando.Parameters.AddWithValue(
                            "@estado", cmbEstado.Text);

                        comando.Parameters.AddWithValue(
                            "@fecha", dtpRecepcion.Value.Date);

                        comando.Parameters.AddWithValue(
                            "@chip", chkChip.Checked);

                        comando.Parameters.AddWithValue(
                            "@prestadora", cmbPrestadora.Text);

                        comando.Parameters.AddWithValue("@id", id);

                        int filas = comando.ExecuteNonQuery();

                        if (filas > 0)
                        {
                            MessageBox.Show(
                                "Celular modificado correctamente.");

                            LimpiarCampos();
                        }
                        else
                        {
                            MessageBox.Show(
                                "No se encontró el celular para modificar.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al modificar el celular: " + ex.Message);
            }
        }

        // LIMPIAR CAMPOS
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            txtFalla.Clear();

            cmbEstado.SelectedIndex = -1;
            cmbPrestadora.SelectedIndex = -1;

            dtpRecepcion.Value = DateTime.Today;
            chkChip.Checked = false;

            txtId.Focus();
        }
    }
}
