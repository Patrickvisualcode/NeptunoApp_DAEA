using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Data.SqlClient;

namespace NeptunoDbApp
{
    public partial class MainWindow : Window
    {
        private string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=Neptuno;User ID=patrickchavez;Password=patrick123;TrustServerCertificate=True";
        private List<ProductoModel> todosProductos = new List<ProductoModel>();

        public MainWindow()
        {
            InitializeComponent();
            LoadProductos();
        }

        private void InsertProducto()
        {
            try
            {
                using (var con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (var cmd = new SqlCommand("USP_InsertarProductos", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        if (string.IsNullOrEmpty(txtIdProducto.Text.Trim()))
                        {
                            MessageBox.Show("El ID del producto es requerido para insertar", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                            txtIdProducto.Focus();
                            return;
                        }
                        cmd.Parameters.AddWithValue("@IdProducto", int.Parse(txtIdProducto.Text.Trim()));
                        cmd.Parameters.AddWithValue("@NombreProducto", txtNombreProducto.Text.Trim());

                        // Manejo correcto de valores NULL
                        if (string.IsNullOrEmpty(txtIdProveedor.Text.Trim()))
                            cmd.Parameters.AddWithValue("@IdProveedor", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@IdProveedor", int.Parse(txtIdProveedor.Text.Trim()));

                        if (string.IsNullOrEmpty(txtIdCategoria.Text.Trim()))
                            cmd.Parameters.AddWithValue("@IdCategoria", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@IdCategoria", int.Parse(txtIdCategoria.Text.Trim()));

                        if (string.IsNullOrEmpty(txtCantidadPorUnidad.Text.Trim()))
                            cmd.Parameters.AddWithValue("@CantidadPorUnidad", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@CantidadPorUnidad", txtCantidadPorUnidad.Text.Trim());

                        if (string.IsNullOrEmpty(txtPrecioUnidad.Text.Trim()))
                            cmd.Parameters.AddWithValue("@PrecioUnidad", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@PrecioUnidad", decimal.Parse(txtPrecioUnidad.Text.Trim()));

                        if (string.IsNullOrEmpty(txtUnidadesEnExistencia.Text.Trim()))
                            cmd.Parameters.AddWithValue("@UnidadesEnExistencia", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@UnidadesEnExistencia", short.Parse(txtUnidadesEnExistencia.Text.Trim()));

                        if (string.IsNullOrEmpty(txtUnidadesEnPedido.Text.Trim()))
                            cmd.Parameters.AddWithValue("@UnidadesEnPedido", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@UnidadesEnPedido", short.Parse(txtUnidadesEnPedido.Text.Trim()));

                        if (string.IsNullOrEmpty(txtNivelNuevoPedido.Text.Trim()))
                            cmd.Parameters.AddWithValue("@NivelNuevoPedido", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@NivelNuevoPedido", short.Parse(txtNivelNuevoPedido.Text.Trim()));

                        cmd.Parameters.AddWithValue("@Suspendido", chkSuspendido.IsChecked ?? false);

                        if (string.IsNullOrEmpty(txtCategoriaProducto.Text.Trim()))
                            cmd.Parameters.AddWithValue("@CategoriaProducto", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@CategoriaProducto", txtCategoriaProducto.Text.Trim());

                        // Ejecutar el comando
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Producto insertado correctamente", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                        ClearFields();
                        LoadProductos();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Error SQL: {sqlEx.Message}\n\nDetalles: {sqlEx.Number}", "Error de Base de Datos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (FormatException)
            {
                MessageBox.Show("Error en el formato de los datos. Verifica que los números sean válidos.", "Error de Formato", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateProducto()
        {
            if (dgProductos.SelectedItem == null)
            {
                MessageBox.Show("Por favor seleccione un producto de la tabla para actualizar", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (string.IsNullOrEmpty(txtIdProducto.Text))
            {
                MessageBox.Show("No hay un ID de producto para actualizar", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                // Verificar que el producto existe antes de actualizar
                using (var con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Primero verificar si existe
                    using (var cmdCheck = new SqlCommand("SELECT COUNT(*) FROM Productos WHERE IdProducto = @IdProducto", con))
                    {
                        cmdCheck.Parameters.AddWithValue("@IdProducto", int.Parse(txtIdProducto.Text.Trim()));
                        int count = (int)cmdCheck.ExecuteScalar();

                        if (count == 0)
                        {
                            MessageBox.Show("El producto con ese ID no existe en la base de datos", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }

                    using (var cmd = new SqlCommand("USP_ActualizarProductos", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@IdProducto", int.Parse(txtIdProducto.Text.Trim()));
                        cmd.Parameters.AddWithValue("@NombreProducto", txtNombreProducto.Text.Trim());

                        if (string.IsNullOrEmpty(txtIdProveedor.Text.Trim()))
                            cmd.Parameters.AddWithValue("@IdProveedor", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@IdProveedor", int.Parse(txtIdProveedor.Text.Trim()));

                        if (string.IsNullOrEmpty(txtIdCategoria.Text.Trim()))
                            cmd.Parameters.AddWithValue("@IdCategoria", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@IdCategoria", int.Parse(txtIdCategoria.Text.Trim()));

                        if (string.IsNullOrEmpty(txtCantidadPorUnidad.Text.Trim()))
                            cmd.Parameters.AddWithValue("@CantidadPorUnidad", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@CantidadPorUnidad", txtCantidadPorUnidad.Text.Trim());

                        if (string.IsNullOrEmpty(txtPrecioUnidad.Text.Trim()))
                            cmd.Parameters.AddWithValue("@PrecioUnidad", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@PrecioUnidad", decimal.Parse(txtPrecioUnidad.Text.Trim()));

                        if (string.IsNullOrEmpty(txtUnidadesEnExistencia.Text.Trim()))
                            cmd.Parameters.AddWithValue("@UnidadesEnExistencia", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@UnidadesEnExistencia", short.Parse(txtUnidadesEnExistencia.Text.Trim()));

                        if (string.IsNullOrEmpty(txtUnidadesEnPedido.Text.Trim()))
                            cmd.Parameters.AddWithValue("@UnidadesEnPedido", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@UnidadesEnPedido", short.Parse(txtUnidadesEnPedido.Text.Trim()));

                        if (string.IsNullOrEmpty(txtNivelNuevoPedido.Text.Trim()))
                            cmd.Parameters.AddWithValue("@NivelNuevoPedido", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@NivelNuevoPedido", short.Parse(txtNivelNuevoPedido.Text.Trim()));

                        cmd.Parameters.AddWithValue("@Suspendido", chkSuspendido.IsChecked ?? false);

                        if (string.IsNullOrEmpty(txtCategoriaProducto.Text.Trim()))
                            cmd.Parameters.AddWithValue("@CategoriaProducto", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@CategoriaProducto", txtCategoriaProducto.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Producto actualizado correctamente", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                            ClearFields();
                            LoadProductos();
                        }
                        else
                        {
                            MessageBox.Show("No se pudo actualizar el producto. Verifica que el ID existe.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Error SQL: {sqlEx.Message}\n\nDetalles: {sqlEx.Number}", "Error de Base de Datos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (FormatException)
            {
                MessageBox.Show("Error en el formato de los datos. Verifica que los números sean válidos.", "Error de Formato", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteProducto()
        {
            if (dgProductos.SelectedItem == null)
            {
                MessageBox.Show("Por favor seleccione un producto de la tabla para eliminar", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (string.IsNullOrEmpty(txtIdProducto.Text))
            {
                MessageBox.Show("No hay un ID de producto para eliminar", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"¿Está seguro de que desea eliminar el producto:\n\n'{txtNombreProducto.Text}'?\n\nEsta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                using (var con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (var cmd = new SqlCommand("USP_EliminarProductos", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdProducto", int.Parse(txtIdProducto.Text.Trim()));

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Producto eliminado correctamente", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                            ClearFields();
                            LoadProductos();
                        }
                        else
                        {
                            MessageBox.Show("No se pudo eliminar el producto. Verifica que el ID existe.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Message.Contains("pedidos asociados") || sqlEx.Number == 547)
                {
                    MessageBox.Show("No se puede eliminar el producto porque tiene pedidos asociados.", "Restricción de Base de Datos", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show($"Error SQL: {sqlEx.Message}\n\nDetalles: {sqlEx.Number}", "Error de Base de Datos", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProductos()
        {
            try
            {
                using (var con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (var cmd = new SqlCommand("USP_ListarProductos", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (var reader = cmd.ExecuteReader())
                        {
                            todosProductos = new List<ProductoModel>();

                            while (reader.Read())
                            {
                                todosProductos.Add(new ProductoModel
                                {
                                    IdProducto = Convert.ToInt32(reader["IdProducto"]),
                                    NombreProducto = reader["NombreProducto"]?.ToString() ?? "",
                                    IdProveedor = reader["IdProveedor"] != DBNull.Value ? Convert.ToInt32(reader["IdProveedor"]) : (int?)null,
                                    IdCategoria = reader["IdCategoria"] != DBNull.Value ? Convert.ToInt32(reader["IdCategoria"]) : (int?)null,
                                    CantidadPorUnidad = reader["CantidadPorUnidad"]?.ToString() ?? "",
                                    PrecioUnidad = reader["PrecioUnidad"] != DBNull.Value ? Convert.ToDecimal(reader["PrecioUnidad"]) : (decimal?)null,
                                    UnidadesEnExistencia = reader["UnidadesEnExistencia"] != DBNull.Value ? Convert.ToInt16(reader["UnidadesEnExistencia"]) : (short?)null,
                                    UnidadesEnPedido = reader["UnidadesEnPedido"] != DBNull.Value ? Convert.ToInt16(reader["UnidadesEnPedido"]) : (short?)null,
                                    NivelNuevoPedido = reader["NivelNuevoPedido"] != DBNull.Value ? Convert.ToInt16(reader["NivelNuevoPedido"]) : (short?)null,
                                    Suspendido = reader["Suspendido"] != DBNull.Value && Convert.ToBoolean(reader["Suspendido"]),
                                    CategoriaProducto = reader["CategoriaProducto"]?.ToString() ?? ""
                                });
                            }

                            dgProductos.ItemsSource = null;
                            dgProductos.ItemsSource = todosProductos;
                            UpdateProductCount();
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Error al cargar productos: {sqlEx.Message}\n\nVerifica que el stored procedure 'USP_ListarProductos' existe.", "Error de Base de Datos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearFields()
        {
            txtIdProducto.Clear();
            txtNombreProducto.Clear();
            txtIdProveedor.Clear();
            txtIdCategoria.Clear();
            txtCantidadPorUnidad.Clear();
            txtPrecioUnidad.Clear();
            txtUnidadesEnExistencia.Clear();
            txtUnidadesEnPedido.Clear();
            txtNivelNuevoPedido.Clear();
            chkSuspendido.IsChecked = false;
            txtCategoriaProducto.Clear();
            dgProductos.SelectedItem = null;
            txtNombreProducto.Focus();
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtNombreProducto.Text))
            {
                MessageBox.Show("El nombre del producto es requerido", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtNombreProducto.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtIdProducto.Text) && !int.TryParse(txtIdProducto.Text.Trim(), out _))
            {
                MessageBox.Show("El ID del producto debe ser un número entero", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtIdProducto.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtIdProveedor.Text) && !int.TryParse(txtIdProveedor.Text.Trim(), out _))
            {
                MessageBox.Show("El ID del proveedor debe ser un número entero", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtIdProveedor.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtIdCategoria.Text) && !int.TryParse(txtIdCategoria.Text.Trim(), out _))
            {
                MessageBox.Show("El ID de la categoría debe ser un número entero", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtIdCategoria.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtPrecioUnidad.Text) && !decimal.TryParse(txtPrecioUnidad.Text.Trim(), out _))
            {
                MessageBox.Show("El precio debe ser un número válido", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPrecioUnidad.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtUnidadesEnExistencia.Text) && !short.TryParse(txtUnidadesEnExistencia.Text.Trim(), out _))
            {
                MessageBox.Show("Las unidades en existencia deben ser un número entero", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtUnidadesEnExistencia.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtUnidadesEnPedido.Text) && !short.TryParse(txtUnidadesEnPedido.Text.Trim(), out _))
            {
                MessageBox.Show("Las unidades en pedido deben ser un número entero", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtUnidadesEnPedido.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtNivelNuevoPedido.Text) && !short.TryParse(txtNivelNuevoPedido.Text.Trim(), out _))
            {
                MessageBox.Show("El nivel de nuevo pedido debe ser un número entero", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtNivelNuevoPedido.Focus();
                return false;
            }

            return true;
        }

        private void UpdateProductCount()
        {
            int count = dgProductos.Items.Count;
            txtProductCount.Text = $"{count} producto{(count != 1 ? "s" : "")} registrado{(count != 1 ? "s" : "")}";
        }

        private void BtnInsert_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateFields())
                InsertProducto();
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateFields())
                UpdateProducto();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DeleteProducto();
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
        }

        private void DgProductos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgProductos.SelectedItem is ProductoModel producto)
            {
                txtIdProducto.Text = producto.IdProducto.ToString();
                txtNombreProducto.Text = producto.NombreProducto;
                txtIdProveedor.Text = producto.IdProveedor?.ToString() ?? "";
                txtIdCategoria.Text = producto.IdCategoria?.ToString() ?? "";
                txtCantidadPorUnidad.Text = producto.CantidadPorUnidad;
                txtPrecioUnidad.Text = producto.PrecioUnidad?.ToString() ?? "";
                txtUnidadesEnExistencia.Text = producto.UnidadesEnExistencia?.ToString() ?? "";
                txtUnidadesEnPedido.Text = producto.UnidadesEnPedido?.ToString() ?? "";
                txtNivelNuevoPedido.Text = producto.NivelNuevoPedido?.ToString() ?? "";
                chkSuspendido.IsChecked = producto.Suspendido;
                txtCategoriaProducto.Text = producto.CategoriaProducto;
            }
        }

        private void TxtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = txtBuscar.Text.ToLower().Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                dgProductos.ItemsSource = todosProductos;
            }
            else
            {
                var productosFiltrados = todosProductos.Where(p =>
                    p.NombreProducto.ToLower().Contains(searchText) ||
                    p.CategoriaProducto.ToLower().Contains(searchText) ||
                    (p.IdProveedor.HasValue && p.IdProveedor.ToString().Contains(searchText)) ||
                    p.IdProducto.ToString().Contains(searchText)
                ).ToList();

                dgProductos.ItemsSource = productosFiltrados;
            }

            UpdateProductCount();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                MaximizeWindow_Click(sender, e);
            }
            else
            {
                try
                {
                    this.DragMove();
                }
                catch { }
            }
        }

        private void MinimizeWindow_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void MaximizeWindow_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = this.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void CloseWindow_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    public class ProductoModel
    {
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public int? IdProveedor { get; set; }
        public int? IdCategoria { get; set; }
        public string CantidadPorUnidad { get; set; } = string.Empty;
        public decimal? PrecioUnidad { get; set; }
        public short? UnidadesEnExistencia { get; set; }
        public short? UnidadesEnPedido { get; set; }
        public short? NivelNuevoPedido { get; set; }
        public bool Suspendido { get; set; }
        public string CategoriaProducto { get; set; } = string.Empty;
    }
}