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
    public partial class FrmAlta : Form
    {

        //private object cmbPrestadora;

        public FrmAlta()
        {
            InitializeComponent();
            cmdEstado.Items.Add("Recibido");
            cmdEstado.Items.Add("En reparación");
            cmdEstado.Items.Add("Reparado");
            cmdEstado.Items.Add("Entregado");

            cmdPrestadora.Items.Add("Personal");
            cmdPrestadora.Items.Add("Claro");
            cmdPrestadora.Items.Add("Movistar");

        }






        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar los campos obligatorios
            if (string.IsNullOrWhiteSpace(txtMarca.Text) ||
                string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(txtFalla.Text))
            {
                MessageBox.Show(
                    "Completá la marca, el modelo y la falla."
                );
                return;
            }

            try
            {
                CConexion conexion = new CConexion();

                using (MySqlConnection cn = conexion.EstablecerConexion())
                {
                    cn.Open();

                    string consulta = @"INSERT INTO equipos
                (marca, modelo, falla, estado,
                 fecha_recepcion, tiene_chip, prestadora)
                VALUES
                (@marca, @modelo, @falla, @estado,
                 @fecha, @chip, @prestadora)";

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
                            "@estado", cmdEstado.Text);

                        comando.Parameters.AddWithValue(
                            "@fecha", dtpRecepcion.Value.Date);

                        comando.Parameters.AddWithValue(
                            "@chip", chkChip.Checked);

                        comando.Parameters.AddWithValue(
                            "@prestadora", cmdPrestadora.Text);

                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "¡Celular registrado correctamente!",
                    "Registro exitoso"
                );

            }

            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo registrar el celular: " + ex.Message,
                    "Error"
                );
            }
        }






        private void btnLimpiarCampos_Click(object sender, EventArgs e)
        
        {
            txtMarca.Clear();
            txtModelo.Clear();
            txtFalla.Clear();

            cmdEstado.SelectedIndex = 0;
            cmdPrestadora.SelectedIndex = 0;

            dtpRecepcion.Value = DateTime.Today;
            chkChip.Checked = false;

            txtMarca.Focus();
        }
    }
    }
    
    
    
                        

            
     