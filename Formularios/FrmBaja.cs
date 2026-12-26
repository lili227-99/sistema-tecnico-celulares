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
    public partial class FrmBaja : Form
    {
        public FrmBaja()
        {
            InitializeComponent();
        }

            // BUSCAR CELULAR POR ID
            private void btnBuscar_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    MessageBox.Show("Ingresá el ID del celular.");
                    txtId.Focus();
                    return;
                }

                if (!int.TryParse(txtId.Text, out int id))
                {
                    MessageBox.Show("El ID debe ser un número.");
                    txtId.Focus();
                    return;
                }

                try
                {
                    CConexion conexion = new CConexion();

                    using (MySqlConnection cn = conexion.EstablecerConexion())
                    {
                        cn.Open();

                        string consulta = @"SELECT marca, modelo, falla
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
                                }
                                else
                                {
                                    MessageBox.Show("No se encontró un celular con ese ID.");
                                    LimpiarDatos();
                                    txtId.Focus();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al buscar el celular: " + ex.Message);
                }
            }

            // ELIMINAR CELULAR
            private void btnEliminar_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtId.Text) ||
                    string.IsNullOrWhiteSpace(txtMarca.Text))
                {
                    MessageBox.Show("Primero buscá un celular.");
                    return;
                }

                if (!int.TryParse(txtId.Text, out int id))
                {
                    MessageBox.Show("El ID no es válido.");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Estás segura de que querés eliminar este celular?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta != DialogResult.Yes)
                {
                    return;
                }

                try
                {
                    CConexion conexion = new CConexion();

                    using (MySqlConnection cn = conexion.EstablecerConexion())
                    {
                        cn.Open();

                        string consulta =
                            "DELETE FROM equipos WHERE id_equipo = @id";

                        using (MySqlCommand comando =
                               new MySqlCommand(consulta, cn))
                        {
                            comando.Parameters.AddWithValue("@id", id);

                            int filas = comando.ExecuteNonQuery();

                            if (filas > 0)
                            {
                                MessageBox.Show("Celular eliminado correctamente.");
                                LimpiarDatos();
                            }
                            else
                            {
                                MessageBox.Show("No se encontró el celular para eliminar.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al eliminar el celular: " + ex.Message);
                }
            }

            // LIMPIAR CAMPOS
            private void btnLimpiar_Click(object sender, EventArgs e)
            {
                LimpiarDatos();
            }

            private void LimpiarDatos()
            {
                txtId.Clear();
                txtMarca.Clear();
                txtModelo.Clear();
                txtFalla.Clear();

                txtId.Focus();
            }
        }
    }





