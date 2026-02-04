using facturacionFYE.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaDatos;
using CapaEntidades;
using System.Data.SqlClient;
using System.Diagnostics;

namespace facturacionFYE
{
    public partial class Form1 : Form
    {
        private readonly FacturacioDAO dao = new FacturacioDAO();

        public Form1()
        {
            InitializeComponent();
        }

        private void gradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contrasena = txtContrasena.Text;

            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    Debug.WriteLine("Intentando abrir conexión a la BD...");
                    con.Open();
                    Debug.WriteLine("Estado de la conexión: " + con.State);

                    // Obtener IdUsuario y nombre si existe la combinación usuario/clave
                    string query = "SELECT IdUsuario, Usuario FROM Usuario WHERE Usuario = @usuario AND Contrasena = @clave";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@usuario", usuario);
                        cmd.Parameters.AddWithValue("@clave", contrasena);

                        Debug.WriteLine("Ejecutando consulta: " + cmd.CommandText);
                        foreach (SqlParameter p in cmd.Parameters)
                        {
                            Debug.WriteLine($"Param: {p.ParameterName} = {p.Value}");
                        }

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int idUsuario = reader.GetInt32(reader.GetOrdinal("IdUsuario"));
                                string nombreUsuario = reader["Usuario"]?.ToString();

                                // Guardar sesión
                                Session.CurrentUserId = idUsuario;
                                Session.CurrentUserName = nombreUsuario;

                                // Registrar login en tablas/flags
                                try
                                {
                                    // Mantener compatibilidad: actualiza columna en Usuario si existe
                                    dao.MarcarUsuarioLogueadoPorId(idUsuario);
                                }
                                catch (Exception ex)
                                {
                                    Debug.WriteLine("Error al registrar login: " + ex.Message);
                                }

                                // Suscribir evento de salida para asegurar logout al cerrar la app
                                Application.ApplicationExit -= Application_ApplicationExit;
                                Application.ApplicationExit += Application_ApplicationExit;

                                this.Hide();
                                FrmMenu form = new FrmMenu();

                                // Al cerrarse el menú, aseguramos logout
                                form.FormClosed += (s, args) =>
                                {
                                    PerformLogout();
                                };

                                form.Show();
                            }
                            else
                            {
                                MessageBox.Show("Usuario o contraseña incorrectos.");
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine("SqlException: " + ex.Message);
                MessageBox.Show("Error de conexión a la base de datos:\n" + ex.Message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception: " + ex.Message);
                MessageBox.Show("Error inesperado:\n" + ex.Message);
            }
        }

        // Evento manejador cuando la aplicación termina (por Application.Exit)
        private void Application_ApplicationExit(object sender, EventArgs e)
        {
            PerformLogout();
        }

        // Método centralizado para cerrar sesión del usuario actual
        private void PerformLogout()
        {
            try
            {
                if (Session.CurrentUserId.HasValue)
                {
                    int idUsuario = Session.CurrentUserId.Value;

                    try
                    {
                        // Actualiza flag en tabla Usuario (si existe)
                        dao.MarcarUsuarioDeslogueadoPorId(idUsuario);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("Error al actualizar Usuario.EstaLogueado: " + ex.Message);
                    }

                    // Limpiar sesión en memoria
                    Session.CurrentUserId = null;
                    Session.CurrentUserName = null;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error durante PerformLogout: " + ex.Message);
            }
        }
    }
}