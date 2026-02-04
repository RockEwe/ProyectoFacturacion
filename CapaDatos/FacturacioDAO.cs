using System;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;
using System.Windows.Forms;

namespace CapaDatos
{
    public class FacturacioDAO
    {
        // Busca un cliente por teléfono exacto o por nombre (LIKE). Devuelve el primer resultado o null.
        public Cliente BuscarClientePorNombreOTelefono(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return null;
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT TOP 1 IdCliente, Nombre, Telefono FROM Cliente WHERE Telefono = @q OR Nombre LIKE @like ORDER BY IdCliente DESC",
                        conn))
                    {
                        cmd.Parameters.AddWithValue("@q", query);
                        cmd.Parameters.AddWithValue("@like", "%" + query + "%");
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Cliente()
                                {
                                    IdCliente = reader["IdCliente"] != DBNull.Value ? Convert.ToInt32(reader["IdCliente"]) : 0,
                                    Nombre = reader["Nombre"]?.ToString(),
                                    Telefono = reader["Telefono"]?.ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar cliente: " + ex.Message);
            }
            return null;
        }

        public bool MarcarUsuarioLogueadoPorId(int idUsuario)
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE Usuario SET UserLogin = 1, FechaLogin = GETDATE() WHERE IdUsuario = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", idUsuario);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al marcar usuario logueado: " + ex.Message);
                return false;
            }
        }

        // Marcar usuario como deslogueado (por Id) en la tabla Usuario (existente)
        public bool MarcarUsuarioDeslogueadoPorId(int idUsuario)
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE Usuario SET UserLogin = 0 WHERE IdUsuario = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", idUsuario);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al marcar usuario deslogueado: " + ex.Message);
                return false;
            }
        }

        // Opcional: marcar todos como deslogueados (por seguridad al iniciar/ cerrar app)
        public void MarcarTodosDeslogueados()
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE Usuario SET UserLogin = 0", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al marcar todos los usuarios deslogueados: " + ex.Message);
            }
        }

        // Intenta obtener el nombre del usuario actualmente logueado.
        // Lógica robusta: intenta primero buscar un usuario con flag 'EstaLogueado = 1';
        // si no hay, toma el usuario con FechaLogin más reciente. Extrae la columna Nombre/NombreUsuario/Usuario.
        public string ObtenerNombreUsuarioActual()
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();
                    // Primero intento por flag
                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 * FROM Usuario WHERE UserLogin = 1", conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string n = GetFirstExistingColumnValue(reader, new[] { "Nombre", "NombreUsuario", "Usuario", "UserName" });
                            if (!string.IsNullOrWhiteSpace(n)) return n;
                        }
                    }

                    // Si no hay usuario marcado, tomar el último por FechaLogin si existe
                    using (SqlCommand cmd2 = new SqlCommand("SELECT TOP 1 * FROM Usuario ORDER BY FechaLogin DESC", conn))
                    using (SqlDataReader reader2 = cmd2.ExecuteReader())
                    {
                        if (reader2.Read())
                        {
                            string n = GetFirstExistingColumnValue(reader2, new[] { "Nombre", "NombreUsuario", "Usuario", "UserName" });
                            if (!string.IsNullOrWhiteSpace(n)) return n;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener usuario actual: " + ex.Message);
            }
            return string.Empty;
        }

        // Helper: intenta extraer el primer campo no nulo de una lista de nombres
        private string GetFirstExistingColumnValue(SqlDataReader reader, string[] candidates)
        {
            foreach (var col in candidates)
            {
                try
                {
                    int ord = reader.GetOrdinal(col);
                    if (!reader.IsDBNull(ord))
                        return reader.GetValue(ord)?.ToString();
                }
                catch
                {
                    // columna no existe -> continuar
                }
            }
            return string.Empty;
        }

        // Nuevo: obtener todas las ventas (histórico)
        public DataTable MostrarVentas()
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Venta ORDER BY Fecha DESC", conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar ventas: " + ex.Message);
                return new DataTable();
            }
        }

        // Nuevo: insertar una venta en la tabla Venta
        public bool InsertarVenta(string vendedor, string cliente, string producto, string categoria, string valor, string metodoPago, DateTime fecha, int envio, int descuento, string garantia)
        {
            string dbName = null;
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();
                    dbName = conn.Database;
                    System.Diagnostics.Debug.WriteLine("InsertarVenta - conectando a BD: " + dbName);

                    // Usar esquema explícito (dbo) ayuda cuando la tabla no está en el esquema por defecto
                    string sql = "INSERT INTO dbo.Venta (Vendedor, Cliente, Producto, Categoria, Valor, MetodoPago, Fecha, Envio, Descuento, Garantia) " +
                                 "VALUES (@Vendedor, @Cliente, @Producto, @Categoria, @Valor, @MetodoPago, @Fecha, @Envio, @Descuento, @Garantia)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Vendedor", vendedor ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Cliente", cliente ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Producto", producto ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Categoria", categoria ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Valor", valor ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@MetodoPago", metodoPago ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Fecha", fecha);
                        cmd.Parameters.AddWithValue("@Envio", envio);
                        cmd.Parameters.AddWithValue("@Descuento", descuento);
                        cmd.Parameters.AddWithValue("@Garantia", garantia ?? (object)DBNull.Value);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                // Mensaje más informativo para este caso frecuente
                if (ex.Message != null && ex.Message.IndexOf("Invalid object name", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show("No se encontró la tabla 'Venta' en la base de datos '" + (dbName ?? "desconocida") + "'.\n" +
                                    "Verifique que la tabla exista y que pertenezca al esquema dbo, o ajuste la consulta al esquema correcto.\n\nDetalles: " + ex.Message,
                                    "Tabla no encontrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Error al insertar venta: " + ex.Message);
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar venta: " + ex.Message);
                return false;
            }
        }

        // Devuelve el total de items vendidos (cuenta filas en dbo.Venta)
        public int ObtenerTotalItemsVendidos()
        {
            try
            {
                using (var conn = Conexion.ObtenerConexion())
                {
                    conn.Open();
                    using (var cmd = new System.Data.SqlClient.SqlCommand("sp_TotalItemsVendidos", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        var result = cmd.ExecuteScalar();
                        if (result == null || result == DBNull.Value) return 0;
                        int total;
                        if (int.TryParse(result.ToString(), out total)) return total;
                        long totalLong;
                        if (long.TryParse(result.ToString(), out totalLong))
                            return (int)Math.Min(totalLong, int.MaxValue);
                        return 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error al obtener total de items vendidos: " + ex.Message);
                return 0;
            }
        }

        // Devuelve el total de clientes (llama al procedimiento sp_TotalClientes)
        public int ObtenerCantidadClientes()
        {
            try
            {
                using (var conn = Conexion.ObtenerConexion())
                {
                    conn.Open();
                    using (var cmd = new System.Data.SqlClient.SqlCommand("sp_TotalClientes", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        var result = cmd.ExecuteScalar();
                        if (result == null || result == DBNull.Value) return 0;
                        long value;
                        if (long.TryParse(result.ToString(), out value))
                        {
                            return (int)Math.Min(value, int.MaxValue);
                        }
                        return 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error al obtener cantidad de clientes: " + ex.Message);
                return 0;
            }
        }
        // Devuelve inventory, sales y balance calculados por sp_GenerarBalance
        public CapaEntidades.Balance ObtenerBalance()
        {
            try
            {
                using (var conn = Conexion.ObtenerConexion())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("sp_GenerarBalance", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var b = new CapaEntidades.Balance();
                                b.InventoryValue = reader["InventoryValue"] != DBNull.Value ? Convert.ToDecimal(reader["InventoryValue"]) : 0m;
                                b.SalesValue = reader["SalesValue"] != DBNull.Value ? Convert.ToDecimal(reader["SalesValue"]) : 0m;
                                b.BalanceValue = reader["BalanceValue"] != DBNull.Value ? Convert.ToDecimal(reader["BalanceValue"]) : 0m;
                                return b;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener balance: " + ex.Message);
            }
            return new CapaEntidades.Balance() { InventoryValue = 0m, SalesValue = 0m, BalanceValue = 0m };
        }
    }
}