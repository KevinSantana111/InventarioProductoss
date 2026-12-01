using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace InventarioProductoss
{
    public partial class Form1 : Form
    {
        // Paleta de colores (#091540, #7692FF, #ABD2FA, #3D518C, #1B2CC1)
        private readonly Color colOscuro = ColorTranslator.FromHtml("#091540");
        private readonly Color colLavanda = ColorTranslator.FromHtml("#7692FF");
        private readonly Color colCielo = ColorTranslator.FromHtml("#ABD2FA");
        private readonly Color colPizarra = ColorTranslator.FromHtml("#3D518C");
        private readonly Color colCobalto = ColorTranslator.FromHtml("#1B2CC1");

        private TextBox txtId;
        private TextBox txtProducto;
        private TextBox txtPrecio;
        private TextBox txtStock;

        private Button btnCrear;
        private Button btnListar;
        private Button btnBuscar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnLimpiar;

        private DataGridView dgvProductos;

        public Form1()
        {
            InitializeComponent();
            ConfigurarFormulario();
            CrearControles();
            ListarProductos();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "InventarioProductoss - Entity Framework Code First";
            this.Size = new Size(860, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = colOscuro;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        }

        private void EstiloLabel(Label lbl)
        {
            lbl.ForeColor = colCielo;
            lbl.BackColor = Color.Transparent;
            lbl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        private void EstiloTextBox(TextBox txt)
        {
            txt.BackColor = colCielo;
            txt.ForeColor = colOscuro;
            txt.BorderStyle = BorderStyle.FixedSingle;
        }

        private void EstiloBoton(Button btn, Color fondo, Color texto, Color borde)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = borde;
            btn.FlatAppearance.MouseOverBackColor = colCobalto;
            btn.BackColor = fondo;
            btn.ForeColor = texto;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        private void CrearControles()
        {
            int xLbl = 25, xTxt = 115, wTxt = 165;

            var lblId = new Label { Text = "Id:", Location = new Point(xLbl, 30), Size = new Size(85, 22) };
            EstiloLabel(lblId);
            txtId = new TextBox { Location = new Point(xTxt, 29), Size = new Size(wTxt, 24) };
            EstiloTextBox(txtId);

            var lblProd = new Label { Text = "Producto:", Location = new Point(xLbl, 68), Size = new Size(85, 22) };
            EstiloLabel(lblProd);
            txtProducto = new TextBox { Location = new Point(xTxt, 67), Size = new Size(wTxt, 24) };
            EstiloTextBox(txtProducto);

            var lblPrecio = new Label { Text = "Precio:", Location = new Point(xLbl, 106), Size = new Size(85, 22) };
            EstiloLabel(lblPrecio);
            txtPrecio = new TextBox { Location = new Point(xTxt, 105), Size = new Size(wTxt, 24) };
            EstiloTextBox(txtPrecio);

            var lblStock = new Label { Text = "Stock:", Location = new Point(xLbl, 144), Size = new Size(85, 22) };
            EstiloLabel(lblStock);
            txtStock = new TextBox { Location = new Point(xTxt, 143), Size = new Size(wTxt, 24) };
            EstiloTextBox(txtStock);

            this.Controls.AddRange(new Control[] { lblId, txtId, lblProd, txtProducto, lblPrecio, txtPrecio, lblStock, txtStock });

            // Botones CRUD
            btnCrear = new Button { Text = "Crear (Insert)", Location = new Point(25, 195), Size = new Size(255, 34) };
            EstiloBoton(btnCrear, colCobalto, Color.White, colLavanda);
            btnCrear.Click += BtnCrear_Click;

            btnActualizar = new Button { Text = "Actualizar Precio / Stock", Location = new Point(25, 237), Size = new Size(255, 34) };
            EstiloBoton(btnActualizar, colLavanda, colOscuro, colCielo);
            btnActualizar.Click += BtnActualizar_Click;

            btnEliminar = new Button { Text = "Eliminar por Id", Location = new Point(25, 279), Size = new Size(255, 34) };
            EstiloBoton(btnEliminar, colPizarra, Color.White, colLavanda);
            btnEliminar.Click += BtnEliminar_Click;

            btnLimpiar = new Button { Text = "Limpiar Campos", Location = new Point(25, 321), Size = new Size(255, 32) };
            EstiloBoton(btnLimpiar, colPizarra, colCielo, colCielo);
            btnLimpiar.Click += (s, e) => LimpiarCampos();

            this.Controls.AddRange(new Control[] { btnCrear, btnActualizar, btnEliminar, btnLimpiar });

            // Barra superior de lectura / búsqueda
            btnListar = new Button { Text = "Listar Todos", Location = new Point(305, 25), Size = new Size(165, 34) };
            EstiloBoton(btnListar, colCobalto, Color.White, colLavanda);
            btnListar.Click += (s, e) => ListarProductos();

            btnBuscar = new Button { Text = "Buscar por Id", Location = new Point(480, 25), Size = new Size(165, 34) };
            EstiloBoton(btnBuscar, colPizarra, Color.White, colLavanda);
            btnBuscar.Click += BtnBuscar_Click;

            this.Controls.AddRange(new Control[] { btnListar, btnBuscar });

            // Tabla de productos
            dgvProductos = new DataGridView
            {
                Location = new Point(305, 72),
                Size = new Size(515, 390),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                BackgroundColor = colPizarra,
                GridColor = colLavanda,
                BorderStyle = BorderStyle.FixedSingle,
                EnableHeadersVisualStyles = false
            };

            dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = colCobalto;
            dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            dgvProductos.DefaultCellStyle.BackColor = colCielo;
            dgvProductos.DefaultCellStyle.ForeColor = colOscuro;
            dgvProductos.DefaultCellStyle.SelectionBackColor = colLavanda;
            dgvProductos.DefaultCellStyle.SelectionForeColor = colOscuro;

            dgvProductos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(205, 226, 252);
            dgvProductos.AlternatingRowsDefaultCellStyle.ForeColor = colOscuro;

            dgvProductos.CellClick += DgvProductos_CellClick;
            this.Controls.Add(dgvProductos);
        }

        private void DgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvProductos.CurrentRow != null)
            {
                txtId.Text = dgvProductos.CurrentRow.Cells["id"].Value?.ToString();
                txtProducto.Text = dgvProductos.CurrentRow.Cells["Producto"].Value?.ToString();
                txtPrecio.Text = dgvProductos.CurrentRow.Cells["Precio"].Value?.ToString();
                txtStock.Text = dgvProductos.CurrentRow.Cells["Stock"].Value?.ToString();
            }
        }

        // --- CREATE ---
        private void BtnCrear_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProducto.Text) ||
                !decimal.TryParse(txtPrecio.Text, out decimal precio) ||
                !int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Verifica Producto, Precio (decimal) y Stock (entero).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new InventarioContext())
                {
                    var nuevo = new Productos
                    {
                        Producto = txtProducto.Text.Trim(),
                        Precio = precio,
                        Stock = stock
                    };

                    db.Productos.Add(nuevo);
                    db.SaveChanges();
                }

                MessageBox.Show("Producto registrado correctamente.", "Create", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                ListarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- READ (Listar todos) ---
        private void ListarProductos()
        {
            try
            {
                using (var db = new InventarioContext())
                {
                    List<Productos> lista = db.Productos.OrderBy(p => p.id).ToList();
                    dgvProductos.DataSource = lista;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- READ (Buscar por Id) ---
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int idBuscado))
            {
                MessageBox.Show("Ingresa un Id numérico válido para buscar.", "Buscar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new InventarioContext())
                {
                    Productos encontrado = db.Productos.Find(idBuscado);
                    if (encontrado == null)
                    {
                        MessageBox.Show("No se encontró ningún producto con ese Id.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    txtProducto.Text = encontrado.Producto;
                    txtPrecio.Text = encontrado.Precio.ToString();
                    txtStock.Text = encontrado.Stock.ToString();
                    dgvProductos.DataSource = new List<Productos> { encontrado };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- UPDATE (Modificar Precio o Stock) ---
        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int idActualizar))
            {
                MessageBox.Show("Selecciona o ingresa el Id del producto a actualizar.", "Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal nuevoPrecio) ||
                !int.TryParse(txtStock.Text, out int nuevoStock))
            {
                MessageBox.Show("Ingresa un Precio y Stock válidos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new InventarioContext())
                {
                    Productos prod = db.Productos.Find(idActualizar);
                    if (prod == null)
                    {
                        MessageBox.Show("Producto no encontrado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!string.IsNullOrWhiteSpace(txtProducto.Text))
                        prod.Producto = txtProducto.Text.Trim();

                    prod.Precio = nuevoPrecio;
                    prod.Stock = nuevoStock;

                    db.SaveChanges();
                }

                MessageBox.Show("Producto actualizado correctamente.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- DELETE (Eliminar por Id) ---
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int idEliminar))
            {
                MessageBox.Show("Ingresa o selecciona el Id del producto a eliminar.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new InventarioContext())
                {
                    Productos prod = db.Productos.Find(idEliminar);
                    if (prod == null)
                    {
                        MessageBox.Show("No existe un producto con ese Id.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    db.Productos.Remove(prod);
                    db.SaveChanges();
                }

                MessageBox.Show("Producto eliminado correctamente.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                ListarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtProducto.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            txtProducto.Focus();
        }
    }

    // --- ENTIDAD CODE FIRST ---
    public class Productos
    {
        [Key]
        public int id { get; set; }

        [Required, StringLength(120)]
        public string Producto { get; set; }

        public decimal Precio { get; set; }

        public int Stock { get; set; }
    }

    // --- DBCONTEXT ---
    public class InventarioContext : DbContext
    {
        public InventarioContext()
            : base(@"Server=KEVIN\SQLEXPRESS;Database=InventarioProductosDB;Trusted_Connection=True;")
        {
            Database.SetInitializer(new DropCreateDatabaseIfModelChanges<InventarioContext>());
        }

        public DbSet<Productos> Productos { get; set; }
    }
}