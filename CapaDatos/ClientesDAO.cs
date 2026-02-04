using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;
using System.Windows.Forms;

namespace CapaDatos
{
    public class ClientesDAO
    {
        private Conexion conexion = new Conexion();

        public DataTable MostrarCliente()
        {
            SqlCommand comando = new SqlCommand("SELECT * FROM Cliente", Conexion.ObtenerConexion());
            SqlDataAdapter da = new SqlDataAdapter(comando);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public void InsertarCliente(Cliente cliente)
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();

                    using (SqlCommand comando = new SqlCommand(
                        "INSERT INTO Cliente (Nombre, Direccion, Telefono, Email) VALUES (@Nombre, @Direccion, @Telefono, @Email)", conn))
                    {
                        comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                        comando.Parameters.AddWithValue("@Direccion", cliente.Direccion);
                        comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                        comando.Parameters.AddWithValue("@Email", cliente.Email);

                        comando.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error SQL al insertar paciente: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error general al insertar paciente: " + ex.Message);
            }
        }

        public void ModificarCliente(Cliente cliente)
        {
            try
            {
                if (cliente == null || cliente.IdCliente <= 0)
                {
                    MessageBox.Show("Id de cliente inválido para modificación.");
                    return;
                }

                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();

                    // UPDATE con WHERE para afectar sólo la fila indicada
                    using (SqlCommand comando = new SqlCommand(
                        "UPDATE Cliente SET Nombre=@Nombre, Direccion=@Direccion, Telefono=@Telefono, Email=@Email WHERE IdCliente=@Id", conn))
                    {
                        comando.Parameters.AddWithValue("@Nombre", (object)cliente.Nombre ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Direccion", (object)cliente.Direccion ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Telefono", (object)cliente.Telefono ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Email", (object)cliente.Email ?? DBNull.Value);
                        comando.Parameters.Add("@Id", SqlDbType.Int).Value = cliente.IdCliente;

                        int filas = comando.ExecuteNonQuery();
                        if (filas == 0)
                        {
                            MessageBox.Show("No se actualizó ningún registro. Verifique el IdCliente.");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error SQL al modificar Cliente: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error general al modificar Cliente: " + ex.Message);
            }
        }


        public void EliminarCliente(int id)
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();

                    using (SqlCommand comando = new SqlCommand(
                        "DELETE FROM Cliente WHERE IdCliente=@Id", conn))
                    {
                        comando.Parameters.AddWithValue("@Id", id);
                        comando.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error SQL al eliminar paciente: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error general al eliminar paciente: " + ex.Message);
            }
        }

    }
}

    
