using System.Data;

namespace SistemaAlmacen;

public class Form1 : Form
{
    TextBox txtCodigo = new() { PlaceholderText = "Código (ej. A01)", Location = new Point(20, 20), Width = 140 };
    TextBox txtNombre = new() { PlaceholderText = "Nombre del producto", Location = new Point(170, 20), Width = 200 };
    TextBox txtCantidad = new() { PlaceholderText = "Cantidad", Location = new Point(380, 20), Width = 100 };
    TextBox txtPrecio = new() { PlaceholderText = "Precio", Location = new Point(490, 20), Width = 100 };
    Button btnAgregar = new() { Text = "Agregar Producto", Location = new Point(20, 60), Width = 150, BackColor = Color.LightGreen };
    Button btnEliminar = new() { Text = "Eliminar Seleccionado", Location = new Point(180, 60), Width = 160, BackColor = Color.LightCoral };
    DataGridView tabla = new() { Location = new Point(20, 105), Size = new Size(570, 260), AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
    DataTable datos = new();

    public Form1()
    {
        this.Text = "Sistema de Control de Almacén";
        this.Size = new Size(630, 430);
        this.StartPosition = FormStartPosition.CenterScreen;

        datos.Columns.Add("Código");
        datos.Columns.Add("Producto");
        datos.Columns.Add("Stock");
        datos.Columns.Add("Precio Unitario");
        tabla.DataSource = datos;

        btnAgregar.Click += (s, e) => {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtNombre.Text)) {
                MessageBox.Show("Completa al menos el código y el nombre.");
                return;
            }
            datos.Rows.Add(txtCodigo.Text, txtNombre.Text, txtCantidad.Text, txtPrecio.Text);
            txtCodigo.Clear(); txtNombre.Clear(); txtCantidad.Clear(); txtPrecio.Clear();
        };

        btnEliminar.Click += (s, e) => {
            if (tabla.SelectedRows.Count > 0)
                tabla.Rows.RemoveAt(tabla.SelectedRows[0].Index);
        };

        this.Controls.AddRange(new Control[] { txtCodigo, txtNombre, txtCantidad, txtPrecio, btnAgregar, btnEliminar, tabla });
    }
}
