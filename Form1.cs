using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SistemaAlmacen;

public sealed class Form1 : Form
{
    private readonly BindingList<Product> products = new();
    private readonly DataGridView table = new();
    private readonly Label sectionTitle = new();
    private readonly Label productCount = new();

    private static readonly Color Ink = Color.FromArgb(31, 41, 55);
    private static readonly Color Muted = Color.FromArgb(107, 114, 128);
    private static readonly Color Accent = Color.FromArgb(37, 99, 235);

    public Form1()
    {
        Text = "Sistema de Control de Almacén";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1280, 720);
        BackColor = Color.FromArgb(246, 248, 251);
        Font = new Font("Segoe UI", 10F);

        BuildLayout();
        ConfigureTable();
        table.DataSource = products;
        UpdateProductCount();
    }

    private void BuildLayout()
    {
        var shell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = BackColor,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(shell);

        var sidebar = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(17, 24, 39), Padding = new Padding(18, 24, 18, 18) };
        shell.Controls.Add(sidebar, 0, 0);

        var brand = new Label
        {
            Text = "ALMACÉN\nGESTIÓN DE PRODUCTOS",
            Dock = DockStyle.Top,
            Height = 82,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        sidebar.Controls.Add(brand);

        var menu = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 220,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(0, 20, 0, 0),
            BackColor = sidebar.BackColor
        };
        sidebar.Controls.Add(menu);
        menu.Controls.Add(CreateMenuButton("⌂   Inicio", false));
        menu.Controls.Add(CreateMenuButton("▦   Productos", true));
        menu.Controls.Add(CreateMenuButton("▤   Categorías", false));

        var sidebarFooter = new Label
        {
            Text = "Sistema de inventario",
            Dock = DockStyle.Bottom,
            Height = 42,
            ForeColor = Color.FromArgb(156, 163, 175),
            TextAlign = ContentAlignment.MiddleLeft
        };
        sidebar.Controls.Add(sidebarFooter);

        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(36, 24, 36, 28),
            BackColor = BackColor
        };
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        shell.Controls.Add(content, 1, 0);

        var heading = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = BackColor };
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        content.Controls.Add(heading, 0, 0);

        var titles = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = BackColor };
        sectionTitle.Text = "Productos";
        sectionTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
        sectionTitle.ForeColor = Ink;
        sectionTitle.AutoSize = true;
        var subtitle = new Label { Text = "Administra los productos de tu almacén", AutoSize = true, ForeColor = Muted, Font = new Font("Segoe UI", 10F) };
        titles.Controls.Add(sectionTitle);
        titles.Controls.Add(subtitle);
        heading.Controls.Add(titles, 0, 0);

        var addButton = new Button
        {
            Text = "+  Nuevo producto",
            Dock = DockStyle.Fill,
            Height = 48,
            FlatStyle = FlatStyle.Flat,
            BackColor = Accent,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(8, 8, 0, 8)
        };
        addButton.FlatAppearance.BorderSize = 0;
        addButton.Click += AddProduct;
        heading.Controls.Add(addButton, 1, 0);

        var summary = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20), Margin = new Padding(0, 4, 0, 18) };
        summary.Paint += (_, e) => DrawCardBorder(summary, e.Graphics);
        content.Controls.Add(summary, 0, 1);
        var countCaption = new Label { Text = "PRODUCTOS REGISTRADOS", Dock = DockStyle.Top, Height = 25, ForeColor = Muted, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
        productCount.Text = "0 productos";
        productCount.Dock = DockStyle.Top;
        productCount.Height = 36;
        productCount.ForeColor = Ink;
        productCount.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        summary.Controls.Add(productCount);
        summary.Controls.Add(countCaption);

        var tableCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16), Margin = Padding.Empty };
        tableCard.Paint += (_, e) => DrawCardBorder(tableCard, e.Graphics);
        content.Controls.Add(tableCard, 0, 2);
        table.Dock = DockStyle.Fill;
        tableCard.Controls.Add(table);
    }

    private Button CreateMenuButton(string text, bool selected)
    {
        var button = new Button
        {
            Text = text,
            Width = 214,
            Height = 50,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(14, 0, 0, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = selected ? Color.FromArgb(37, 99, 235) : Color.FromArgb(17, 24, 39),
            ForeColor = selected ? Color.White : Color.FromArgb(203, 213, 225),
            Font = new Font("Segoe UI", 10F, selected ? FontStyle.Bold : FontStyle.Regular),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 0, 8)
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) =>
        {
            foreach (Control control in button.Parent!.Controls)
            {
                if (control is Button menuButton)
                {
                    menuButton.BackColor = Color.FromArgb(17, 24, 39);
                    menuButton.ForeColor = Color.FromArgb(203, 213, 225);
                    menuButton.Font = new Font("Segoe UI", 10F);
                }
            }
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            sectionTitle.Text = text.Contains("Productos") ? "Productos" : text.Contains("Categorías") ? "Categorías" : "Inicio";
        };
        return button;
    }

    private void ConfigureTable()
    {
        table.AllowUserToAddRows = false;
        table.AllowUserToDeleteRows = false;
        table.AllowUserToResizeRows = false;
        table.AutoGenerateColumns = false;
        table.BackgroundColor = Color.White;
        table.BorderStyle = BorderStyle.None;
        table.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        table.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        table.EnableHeadersVisualStyles = false;
        table.RowHeadersVisible = false;
        table.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        table.MultiSelect = false;
        table.RowTemplate.Height = 72;
        table.ColumnHeadersHeight = 48;
        table.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(249, 250, 251),
            ForeColor = Muted,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            SelectionBackColor = Color.FromArgb(249, 250, 251),
            SelectionForeColor = Muted,
            Padding = new Padding(8)
        };
        table.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Ink,
            Font = new Font("Segoe UI", 10F),
            SelectionBackColor = Color.FromArgb(239, 246, 255),
            SelectionForeColor = Ink,
            Padding = new Padding(8),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };
        table.Columns.Add(new DataGridViewImageColumn
        {
            Name = "Foto",
            HeaderText = "FOTO",
            DataPropertyName = nameof(Product.Foto),
            ImageLayout = DataGridViewImageCellLayout.Zoom,
            Width = 92,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { NullValue = null, Padding = new Padding(8) }
        });
        AddTextColumn("Codigo", "CÓDIGO", nameof(Product.Codigo), 150);
        AddTextColumn("Nombre", "PRODUCTO", nameof(Product.Nombre), 260, true);
        AddTextColumn("Stock", "STOCK", nameof(Product.Stock), 120);
        AddTextColumn("Precio", "PRECIO UNITARIO", nameof(Product.Precio), 160);
        table.Columns.Add(new DataGridViewButtonColumn
        {
            Name = "Editar",
            HeaderText = "",
            Text = "Editar",
            UseColumnTextForButtonValue = true,
            Width = 100,
            FlatStyle = FlatStyle.Flat,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Accent, BackColor = Color.White, SelectionBackColor = Color.FromArgb(239, 246, 255), Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        table.Columns.Add(new DataGridViewButtonColumn
        {
            Name = "Eliminar",
            HeaderText = "",
            Text = "Eliminar",
            UseColumnTextForButtonValue = true,
            Width = 110,
            FlatStyle = FlatStyle.Flat,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.FromArgb(220, 38, 38), BackColor = Color.White, SelectionBackColor = Color.FromArgb(239, 246, 255), Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        table.CellContentClick += HandleTableAction;
    }

    private void AddTextColumn(string name, string header, string property, int width, bool fill = false)
    {
        table.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = header,
            DataPropertyName = property,
            Width = width,
            MinimumWidth = 90,
            AutoSizeMode = fill ? DataGridViewAutoSizeColumnMode.Fill : DataGridViewAutoSizeColumnMode.None,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
    }

    private void AddProduct(object? sender, EventArgs e)
    {
        using var dialog = new ProductDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        products.Add(dialog.CreateProduct());
        UpdateProductCount();
    }

    private void HandleTableAction(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || table.Rows[e.RowIndex].DataBoundItem is not Product product) return;
        var column = table.Columns[e.ColumnIndex].Name;
        if (column == "Editar")
        {
            using var dialog = new ProductDialog(product);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            var updated = dialog.CreateProduct();
            var index = products.IndexOf(product);
            if (index >= 0)
            {
                if (!ReferenceEquals(product.Foto, updated.Foto)) product.Foto?.Dispose();
                products[index] = updated;
            }
        }
        else if (column == "Eliminar")
        {
            var answer = MessageBox.Show(this,
                $"¿Deseas eliminar el producto ‘{product.Nombre}’? Esta acción no se puede deshacer.",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer == DialogResult.Yes)
            {
                products.Remove(product);
                product.Foto?.Dispose();
                UpdateProductCount();
            }
        }
    }

    private void UpdateProductCount()
    {
        productCount.Text = $"{products.Count} {(products.Count == 1 ? "producto" : "productos")}";
    }

    private static void DrawCardBorder(Control control, Graphics graphics)
    {
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(Color.FromArgb(229, 231, 235));
        var bounds = control.ClientRectangle;
        bounds.Width -= 1;
        bounds.Height -= 1;
        graphics.DrawRectangle(pen, bounds);
    }
}

public sealed class Product
{
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public int Stock { get; set; }
    public decimal Precio { get; set; }
    public Image? Foto { get; set; }
}

internal sealed class ProductDialog : Form
{
    private readonly TextBox codigo = new();
    private readonly TextBox nombre = new();
    private readonly NumericUpDown stock = new();
    private readonly NumericUpDown precio = new();
    private readonly PictureBox photoPreview = new();
    private Image? selectedPhoto;
    private readonly Product? original;

    public ProductDialog(Product? product = null)
    {
        original = product;
        Text = product is null ? "Nuevo producto" : "Editar producto";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(720, 680);
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10F);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6, Padding = new Padding(34), BackColor = Color.White };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        Controls.Add(layout);

        var header = new Label
        {
            Text = product is null ? "Registrar producto" : "Editar producto",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 41, 55),
            TextAlign = ContentAlignment.MiddleLeft
        };
        layout.Controls.Add(header, 0, 0);
        layout.SetColumnSpan(header, 2);

        ConfigureTextField(codigo, "Código", product?.Codigo ?? "Ej. A01");
        ConfigureTextField(nombre, "Nombre del producto", product?.Nombre ?? "Ej. Arroz 1 kg");
        layout.Controls.Add(CreateLabeledControl("Código", codigo), 0, 1);
        layout.Controls.Add(CreateLabeledControl("Nombre del producto", nombre), 1, 1);

        stock.Minimum = 0;
        stock.Maximum = 1000000;
        stock.Value = product?.Stock ?? 0;
        ConfigureNumeric(stock);
        precio.Minimum = 0;
        precio.Maximum = 100000000;
        precio.DecimalPlaces = 2;
        precio.ThousandsSeparator = true;
        precio.Value = product?.Precio ?? 0;
        ConfigureNumeric(precio);
        layout.Controls.Add(CreateLabeledControl("Cantidad en stock", stock), 0, 2);
        layout.Controls.Add(CreateLabeledControl("Precio unitario", precio), 1, 2);

        var imagePanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 14, 8) };
        var imageLabel = new Label { Text = "Foto del producto", Dock = DockStyle.Top, Height = 27, ForeColor = Color.FromArgb(55, 65, 81), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
        photoPreview.Dock = DockStyle.Fill;
        photoPreview.SizeMode = PictureBoxSizeMode.Zoom;
        photoPreview.BackColor = Color.FromArgb(249, 250, 251);
        photoPreview.BorderStyle = BorderStyle.FixedSingle;
        photoPreview.Image = CloneImage(product?.Foto);
        selectedPhoto = photoPreview.Image;
        var upload = new Button { Text = "Seleccionar foto…", Dock = DockStyle.Bottom, Height = 42, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(239, 246, 255), ForeColor = Color.FromArgb(29, 78, 216), Cursor = Cursors.Hand };
        upload.FlatAppearance.BorderColor = Color.FromArgb(191, 219, 254);
        upload.Click += SelectPhoto;
        imagePanel.Controls.Add(photoPreview);
        imagePanel.Controls.Add(upload);
        imagePanel.Controls.Add(imageLabel);
        layout.Controls.Add(imagePanel, 0, 3);
        layout.SetRowSpan(imagePanel, 2);

        var hint = new Label
        {
            Text = "Formatos permitidos: JPG, PNG o BMP.\n\nLa foto se mostrará en la lista de productos.",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(107, 114, 128),
            TextAlign = ContentAlignment.MiddleLeft
        };
        layout.Controls.Add(hint, 1, 3);
        layout.SetRowSpan(hint, 2);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 8, 0, 0) };
        var save = new Button { Text = "Guardar producto", Width = 160, Height = 42, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), DialogResult = DialogResult.None, Cursor = Cursors.Hand };
        save.FlatAppearance.BorderSize = 0;
        save.Click += SaveProduct;
        var cancel = new Button { Text = "Cancelar", Width = 110, Height = 42, FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = Color.FromArgb(75, 85, 99), DialogResult = DialogResult.Cancel, Cursor = Cursors.Hand };
        cancel.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
        actions.Controls.Add(save);
        actions.Controls.Add(cancel);
        layout.Controls.Add(actions, 0, 5);
        layout.SetColumnSpan(actions, 2);
        AcceptButton = save;
        CancelButton = cancel;
    }

    public Product CreateProduct()
    {
        var result = new Product
        {
            Codigo = codigo.Text.Trim(),
            Nombre = nombre.Text.Trim(),
            Stock = (int)stock.Value,
            Precio = precio.Value,
            Foto = selectedPhoto
        };
        selectedPhoto = null;
        return result;
    }

    private void SelectPhoto(object? sender, EventArgs e)
    {
        using var picker = new OpenFileDialog
        {
            Title = "Seleccionar foto del producto",
            Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp|Todos los archivos|*.*",
            CheckFileExists = true
        };
        if (picker.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            using var image = Image.FromFile(picker.FileName);
            var replacement = CloneImage(image);
            var previous = selectedPhoto;
            selectedPhoto = replacement;
            photoPreview.Image = replacement;
            previous?.Dispose();
        }
        catch (Exception ex) when (ex is IOException or ArgumentException or OutOfMemoryException)
        {
            MessageBox.Show(this, "No se pudo cargar la imagen seleccionada. Elige otro archivo de imagen.", "Imagen no válida", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveProduct(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(codigo.Text) || string.IsNullOrWhiteSpace(nombre.Text))
        {
            MessageBox.Show(this, "Completa el código y el nombre del producto.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        DialogResult = DialogResult.OK;
        Close();
    }

    private static Control CreateLabeledControl(string label, Control input)
    {
        var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 14, 8) };
        var caption = new Label { Text = label, Dock = DockStyle.Top, Height = 27, ForeColor = Color.FromArgb(55, 65, 81), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
        input.Dock = DockStyle.Fill;
        container.Controls.Add(input);
        container.Controls.Add(caption);
        return container;
    }

    private static void ConfigureTextField(TextBox input, string label, string value)
    {
        input.Font = new Font("Segoe UI", 10F);
        input.BorderStyle = BorderStyle.FixedSingle;
        input.Text = value.StartsWith("Ej.", StringComparison.Ordinal) ? "" : value;
        input.PlaceholderText = value.StartsWith("Ej.", StringComparison.Ordinal) ? value : label;
    }

    private static void ConfigureNumeric(NumericUpDown input)
    {
        input.Dock = DockStyle.Fill;
        input.Font = new Font("Segoe UI", 10F);
        input.BorderStyle = BorderStyle.FixedSingle;
        input.ThousandsSeparator = true;
    }

    private static Image? CloneImage(Image? image)
    {
        return image is null ? null : new Bitmap(image);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (selectedPhoto is not null)
        {
            photoPreview.Image = null;
            selectedPhoto.Dispose();
            selectedPhoto = null;
        }
        base.OnFormClosed(e);
    }
}
