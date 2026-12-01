namespace SistemaAlmacen;

/// <summary>Ventana modal con cabecera de color y botones Guardar / Cancelar.</summary>
internal abstract class DialogBase : Form
{
    protected readonly Panel Body = new() { Dock = DockStyle.Fill, BackColor = Color.White };

    protected DialogBase(string title, string subtitle, Size client, string saveText)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = client;
        BackColor = Color.White;
        Font = Theme.F(10);
        KeyPreview = true;

        var header = new Card
        {
            Dock = DockStyle.Top,
            Height = 88,
            Radius = 0,
            GradFrom = Theme.Primary,
            GradTo = Theme.Violet,
            GradAngle = 0f
        };
        header.Controls.Add(Ui.MakeLabel(title, Theme.F(18, FontStyle.Bold), Color.White, 28, 14));
        header.Controls.Add(Ui.MakeLabel(subtitle, Theme.F(10), Color.FromArgb(219, 234, 254), 30, 52));

        var footer = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 72,
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(28, 14, 28, 14)
        };
        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Color.Transparent
        };
        var save = new RoundButton { Text = saveText, Size = new Size(190, 44), Margin = new Padding(14, 0, 0, 0) };
        save.Click += (_, _) => OnSave();
        var cancel = new RoundButton
        {
            Text = "Cancelar",
            Size = new Size(120, 44),
            Margin = new Padding(0),
            Fill = Color.White,
            HoverFill = Color.FromArgb(241, 245, 249),
            TextColor = Color.FromArgb(71, 85, 105),
            OutlineColor = Color.FromArgb(203, 213, 225)
        };
        cancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        flow.Controls.Add(save);
        flow.Controls.Add(cancel);
        footer.Controls.Add(flow);

        Controls.Add(Body);
        Controls.Add(footer);
        Controls.Add(header);
    }

    protected abstract void OnSave();

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            e.Handled = true;
            DialogResult = DialogResult.Cancel;
        }
        else if (e.KeyCode == Keys.Enter && ActiveControl is not TextBox { Multiline: true })
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            OnSave();
        }
        base.OnKeyDown(e);
    }

    /// <summary>Coloca una etiqueta y su campo en el cuerpo de la ventana.</summary>
    protected T Place<T>(string caption, T input, int x, int y, int width, int height = 30) where T : Control
    {
        Body.Controls.Add(Ui.MakeLabel(caption, Theme.F(9, FontStyle.Bold), Color.FromArgb(51, 65, 85), x, y));
        if (input is TextBox tb) tb.BorderStyle = BorderStyle.FixedSingle;
        input.Font = Theme.F(11);
        input.Location = new Point(x, y + 24);
        input.Size = new Size(width, height);
        Body.Controls.Add(input);
        return input;
    }

    protected void Warn(string message, string title = "Datos incompletos") =>
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
}

internal sealed class CategoryDialog : DialogBase
{
    private readonly TextBox nombre = new();
    private readonly TextBox descripcion = new() { Multiline = true, ScrollBars = ScrollBars.Vertical };
    private readonly Category? original;

    public CategoryDialog(Category? category = null)
        : base(category is null ? "Nueva categoría" : "Editar categoría",
               "Completa los datos de la categoría",
               new Size(520, 430),
               category is null ? "Guardar categoría" : "Guardar cambios")
    {
        original = category;
        nombre.Text = category?.Nombre ?? "";
        nombre.PlaceholderText = "Ej. Bebidas";
        descripcion.Text = category?.Descripcion ?? "";
        descripcion.PlaceholderText = "Describe brevemente esta categoría";

        Place("Nombre de la categoría", nombre, 28, 22, 464);
        Place("Descripción (opcional)", descripcion, 28, 96, 464, 120);
    }

    protected override void OnSave()
    {
        var name = nombre.Text.Trim();
        if (name.Length == 0)
        {
            Warn("Escribe el nombre de la categoría.");
            return;
        }
        if (DataStore.Categories.Any(c => c != original && string.Equals(c.Nombre, name, StringComparison.OrdinalIgnoreCase)))
        {
            Warn("Ya existe una categoría con ese nombre.", "Nombre repetido");
            return;
        }
        DialogResult = DialogResult.OK;
    }

    public void ApplyTo(Category category)
    {
        category.Nombre = nombre.Text.Trim();
        category.Descripcion = descripcion.Text.Trim();
    }
}

internal sealed class ProductDialog : DialogBase
{
    private readonly TextBox codigo = new();
    private readonly TextBox nombre = new();
    private readonly ComboBox categoria = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown stock = new() { Minimum = 0, Maximum = 1_000_000, ThousandsSeparator = true };
    private readonly NumericUpDown precio = new() { Minimum = 0, Maximum = 100_000_000, DecimalPlaces = 2, Increment = 0.5m, ThousandsSeparator = true };
    private readonly PictureBox preview = new()
    {
        SizeMode = PictureBoxSizeMode.Zoom,
        BackColor = Color.FromArgb(248, 250, 252),
        BorderStyle = BorderStyle.FixedSingle
    };
    private readonly Product? original;
    private Image? photo;

    public ProductDialog(Product? product = null)
        : base(product is null ? "Nuevo producto" : "Editar producto",
               "Registra la información del producto",
               new Size(720, 650),
               product is null ? "Guardar producto" : "Guardar cambios")
    {
        original = product;
        const int left = 28, right = 370, w = 322;

        codigo.Text = product?.Codigo ?? "";
        codigo.PlaceholderText = "Ej. A01";
        nombre.Text = product?.Nombre ?? "";
        nombre.PlaceholderText = "Ej. Arroz extra 1 kg";

        categoria.DataSource = DataStore.Categories.ToList();
        categoria.DisplayMember = nameof(Category.Nombre);
        if (product?.Categoria != null) categoria.SelectedItem = product.Categoria;
        else if (categoria.Items.Count > 0) categoria.SelectedIndex = 0;

        stock.Value = product?.Stock ?? 0;
        precio.Value = product?.Precio ?? 0;

        Place("Código", codigo, left, 20, w);
        Place("Nombre del producto", nombre, right, 20, w);
        Place("Categoría", categoria, left, 94, w);
        Place("Cantidad en stock", stock, right, 94, w);
        Place("Precio unitario (S/)", precio, left, 168, w);

        Body.Controls.Add(Ui.MakeLabel("Foto del producto", Theme.F(9, FontStyle.Bold), Color.FromArgb(51, 65, 85), left, 252));
        preview.Location = new Point(left, 278);
        preview.Size = new Size(w, 180);
        photo = product?.Foto is null ? null : new Bitmap(product.Foto);
        preview.Image = photo;
        Body.Controls.Add(preview);

        var pick = new RoundButton
        {
            Text = "Seleccionar foto…",
            Location = new Point(right, 278),
            Size = new Size(w, 44),
            Fill = Color.FromArgb(239, 246, 255),
            HoverFill = Color.FromArgb(219, 234, 254),
            TextColor = Theme.PrimaryDark,
            OutlineColor = Color.FromArgb(191, 219, 254)
        };
        pick.Click += (_, _) => SelectPhoto();
        var remove = new RoundButton
        {
            Text = "Quitar foto",
            Location = new Point(right, 332),
            Size = new Size(w, 44),
            Fill = Color.White,
            HoverFill = Color.FromArgb(255, 241, 242),
            TextColor = Theme.Rose,
            OutlineColor = Color.FromArgb(254, 205, 211)
        };
        remove.Click += (_, _) => RemovePhoto();
        Body.Controls.Add(pick);
        Body.Controls.Add(remove);
        Body.Controls.Add(new Label
        {
            Text = "Formatos permitidos: JPG, PNG o BMP.\nLa foto se mostrará en la lista de productos.",
            Location = new Point(right, 392),
            Size = new Size(w, 56),
            ForeColor = Theme.Muted,
            Font = Theme.F(9.5f)
        });
    }

    private void SelectPhoto()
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
            var loaded = Theme.LoadScaled(picker.FileName, 480);
            var previous = photo;
            photo = loaded;
            preview.Image = loaded;
            previous?.Dispose();
        }
        catch (Exception ex) when (ex is IOException or ArgumentException or OutOfMemoryException)
        {
            MessageBox.Show(this, "No se pudo cargar la imagen seleccionada. Elige otro archivo de imagen.",
                "Imagen no válida", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RemovePhoto()
    {
        preview.Image = null;
        photo?.Dispose();
        photo = null;
    }

    protected override void OnSave()
    {
        var code = codigo.Text.Trim();
        if (code.Length == 0 || nombre.Text.Trim().Length == 0)
        {
            Warn("Completa el código y el nombre del producto.");
            return;
        }
        if (categoria.SelectedItem is not Category)
        {
            Warn("Selecciona una categoría para el producto.");
            return;
        }
        if (DataStore.Products.Any(p => p != original && string.Equals(p.Codigo, code, StringComparison.OrdinalIgnoreCase)))
        {
            Warn("Ya existe un producto con ese código.", "Código repetido");
            return;
        }
        DialogResult = DialogResult.OK;
    }

    public void ApplyTo(Product product)
    {
        product.Codigo = codigo.Text.Trim();
        product.Nombre = nombre.Text.Trim();
        product.Categoria = (Category)categoria.SelectedItem!;
        product.Stock = (int)stock.Value;
        product.Precio = precio.Value;
        if (!ReferenceEquals(product.Foto, photo))
        {
            product.Foto = photo;
            photo = null; // la foto pasa a ser del producto
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        preview.Image = null;
        photo?.Dispose();
        photo = null;
        base.OnFormClosed(e);
    }
}