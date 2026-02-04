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
    public class InventarioDAO
    {
        private Conexion conexion = new Conexion();

        public DataTable MostrarInventario()
        {
            SqlCommand comando = new SqlCommand("SELECT * FROM Inventario", Conexion.ObtenerConexion());
            SqlDataAdapter da = new SqlDataAdapter(comando);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // Nuevo: obtener todas las compras (histórico)
        public DataTable MostrarCompras()
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Compra ORDER BY Fecha DESC", conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar compras: " + ex.Message);
                return new DataTable();
            }
        }

        public void InsertarInventario(Inventario inventario)
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();

                    using (SqlCommand comando = new SqlCommand(
                        "INSERT INTO Inventario (CodigoProducto, Nombre, Descripcion, Categoria, PrecioCompra, PrecioVenta, GarantiaRecomendada, Stock) VALUES (@CodigoProducto, @Nombre, @Descripcion, @Categoria, @PrecioCompra, @PrecioVenta, @GarantiaRecomendada, @Stock); SELECT SCOPE_IDENTITY();", conn))
                    {
                        comando.Parameters.AddWithValue("@CodigoProducto", inventario.CodigoProducto ?? (object)DBNull.Value);
                        comando.Parameters.AddWithValue("@Nombre", inventario.Nombre ?? (object)DBNull.Value);
                        comando.Parameters.AddWithValue("@Descripcion", inventario.Descripcion ?? (object)DBNull.Value);
                        comando.Parameters.AddWithValue("@Categoria", inventario.Categoria ?? (object)DBNull.Value);
                        comando.Parameters.AddWithValue("@PrecioCompra", inventario.PrecioCompra ?? (object)DBNull.Value);
                        comando.Parameters.AddWithValue("@PrecioVenta", inventario.PrecioVenta ?? (object)DBNull.Value);
                        comando.Parameters.AddWithValue("@GarantiaRecomendada", inventario.GarantiaRecomendada ?? (object)DBNull.Value);
                        comando.Parameters.AddWithValue("@Stock", inventario.Stock);

                        // Obtener Id insertado si necesitase usarlo después
                        object result = comando.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int newId))
                        {
                            inventario.IdProducto = newId;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error SQL al insertar Producto: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error general al insertar Producto: " + ex.Message);
            }
        }

        // Comprueba si existe un producto con el mismo código. Si excludeId tiene valor, lo excluye de la búsqueda (útil en edición).
        public bool ExisteCodigoProducto(string codigo, int? excludeId = null)
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();
                    string sql = "SELECT COUNT(1) FROM Inventario WHERE CodigoProducto = @Codigo";
                    if (excludeId.HasValue) sql += " AND IdProducto <> @ExcludeId";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", codigo ?? (object)DBNull.Value);
                        if (excludeId.HasValue)
                            cmd.Parameters.AddWithValue("@ExcludeId", excludeId.Value);

                        object res = cmd.ExecuteScalar();
                        int count = res != null && res != DBNull.Value ? Convert.ToInt32(res) : 0;
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al comprobar existencia de código de producto: " + ex.Message);
                return false;
            }
        }

        // Nuevo: insertar un registro en la tabla Compra (histórico)
        public void InsertarCompra(Compra compra)
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();
                    using (SqlCommand comando = new SqlCommand(
                        "INSERT INTO Compra (CodigoProductoCompra, Nombre, Cantidad, Categoria, Valor, Proveedor, Fecha) " +
                        "VALUES (@CodigoProductoCompra, @Nombre, @Cantidad, @Categoria, @Valor, @Proveedor, GETDATE())", conn))
                    {
                        comando.Parameters.AddWithValue("@CodigoProductoCompra", compra.CodigoProductoCompra ?? (object)DBNull.Value);
                        comando.Parameters.AddWithValue("@Nombre", compra.Nombre ?? (object)DBNull.Value);
                        comando.Parameters.AddWithValue("@Cantidad", compra.Cantidad);
                        comando.Parameters.AddWithValue("@Categoria", compra.Categoria ?? (object)DBNull.Value);
                        comando.Parameters.AddWithValue("@Valor", compra.Valor ?? (object)DBNull.Value);
                        comando.Parameters.AddWithValue("@Proveedor", compra.Proveedor ?? (object)DBNull.Value);

                        comando.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error SQL al insertar Compra: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error general al insertar Compra: " + ex.Message);
            }
        }

        public Compra ObtenerUltimaCompraPorCodigo(string codigoProducto)
        {
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();
                    using (SqlCommand comando = new SqlCommand(
                        "SELECT TOP 1 CodigoProductoCompra, Nombre, Cantidad, Categoria, Valor, Proveedor, Fecha " +
                        "FROM Compra WHERE CodigoProductoCompra = @Codigo ORDER BY Fecha DESC", conn))
                    {
                        comando.Parameters.AddWithValue("@Codigo", codigoProducto);
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Compra()
                                {
                                    CodigoProductoCompra = reader["CodigoProductoCompra"]?.ToString(),
                                    Nombre = reader["Nombre"]?.ToString(),
                                    Cantidad = reader["Cantidad"] != DBNull.Value ? Convert.ToInt32(reader["Cantidad"]) : 0,
                                    Categoria = reader["Categoria"]?.ToString(),
                                    Valor = reader["Valor"]?.ToString(),
                                    Proveedor = reader["Proveedor"]?.ToString(),
                                    Fecha = reader["Fecha"] != DBNull.Value ? Convert.ToDateTime(reader["Fecha"]) : DateTime.MinValue
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener última compra: " + ex.Message);
            }
            return null;
        }

        public void ModificarInventario(Inventario inventario)
        {
            try
            {
                if (inventario == null || inventario.IdProducto <= 0)
                {
                    MessageBox.Show("Id de producto inválido para modificación.");
                    return;
                }

                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();

                    using (SqlCommand comando = new SqlCommand(
                        "UPDATE Inventario SET CodigoProducto=@CodigoProducto, Nombre=@Nombre, Descripcion=@Descripcion, Categoria=@Categoria, PrecioCompra=@PrecioCompra, PrecioVenta=@PrecioVenta, GarantiaRecomendada=@GarantiaRecomendada, Stock=@Stock WHERE IdProducto=@Id", conn))
                    {
                        comando.Parameters.AddWithValue("@CodigoProducto", (object)inventario.CodigoProducto ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Nombre", (object)inventario.Nombre ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Descripcion", (object)inventario.Descripcion ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Categoria", (object)inventario.Categoria ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@PrecioCompra", (object)inventario.PrecioCompra ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@PrecioVenta", (object)inventario.PrecioVenta ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@GarantiaRecomendada", (object)inventario.GarantiaRecomendada ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Stock", inventario.Stock);
                        comando.Parameters.Add("@Id", SqlDbType.Int).Value = inventario.IdProducto;

                        int filas = comando.ExecuteNonQuery();
                        if (filas == 0)
                        {
                            MessageBox.Show("No se actualizó ningún registro. Verifique el codigo del producto.");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error SQL al modificar Producto: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error general al modificar Producto: " + ex.Message);
            }
        }

        // Nuevo método: reducir stock por código de producto.
        // Devuelve true si la operación se realizó correctamente (filas afectadas > 0).
        // La sentencia evita dejar stock negativo (WHERE Stock >= @cantidad).
        public bool ReducirStockPorCodigo(string codigoProducto, int cantidad)
        {
            if (string.IsNullOrWhiteSpace(codigoProducto) || cantidad <= 0) return false;
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE Inventario SET Stock = Stock - @cantidad WHERE CodigoProducto = @codigo AND Stock >= @cantidad", conn))
                    {
                        cmd.Parameters.AddWithValue("@codigo", codigoProducto.Trim());
                        cmd.Parameters.AddWithValue("@cantidad", cantidad);
                        int filas = cmd.ExecuteNonQuery();
                        return filas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al reducir stock: " + ex.Message);
                return false;
            }
        }

        // Nuevo: obtener un producto por su código de barras
        public Inventario ObtenerProductoPorCodigo(string codigoProducto)
        {
            if (string.IsNullOrWhiteSpace(codigoProducto)) return null;
            try
            {
                using (SqlConnection conn = Conexion.ObtenerConexion())
                {
                    conn.Open();
                    using (SqlCommand comando = new SqlCommand("SELECT TOP 1 * FROM Inventario WHERE CodigoProducto = @Codigo", conn))
                    {
                        comando.Parameters.AddWithValue("@Codigo", codigoProducto.Trim());
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var inv = new Inventario();
                                try { inv.IdProducto = reader["IdProducto"] != DBNull.Value ? Convert.ToInt32(reader["IdProducto"]) : 0; } catch { }
                                try { inv.CodigoProducto = reader["CodigoProducto"]?.ToString(); } catch { }
                                try { inv.Nombre = reader["Nombre"]?.ToString(); } catch { }
                                try { inv.Descripcion = reader["Descripcion"]?.ToString(); } catch { }
                                try { inv.Categoria = reader["Categoria"]?.ToString(); } catch { }
                                try { inv.PrecioVenta = reader["PrecioVenta"]?.ToString(); } catch { }
                                try { inv.PrecioCompra = reader["PrecioCompra"]?.ToString(); } catch { }
                                try { inv.GarantiaRecomendada = reader["GarantiaRecomendada"]?.ToString(); } catch { }
                                try { inv.Stock = reader["Stock"] != DBNull.Value ? Convert.ToInt32(reader["Stock"]) : 0; } catch { }
                                return inv;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener producto por código: " + ex.Message);
            }
            return null;
        }
    }
}