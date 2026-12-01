namespace SistemaAlmacen;

internal sealed class CategoriesView : ViewBase
{
    private readonly DataGridView grid = Ui.CreateGrid(64);
    private readonly TextBox search = new();
    private readonly Label count = new();
    private readonly Label empty = Ui.EmptyLabel("No se encontraron categorías.");

    public CategoriesView()
    {
        var addButton = new RoundButton { Text = "+  Nueva categoría" };
        addButton.Click += (_, _) => AddCategory();

        Ui.AddText(grid, "Id", "N.°", 90);
        Ui.AddText(grid, "Nombre", "CATEGORÍA", 280);
        Ui.AddText(grid, "Descripcion", "DESCRIPCIÓN", 300, fill: true);
        Ui.AddText(grid, "Cantidad", "PRODUCTOS", 130);
        Ui.AddActions(grid);
        grid.CellClick += OnCellClick;
        search.TextChanged += (_, _) => RefreshData();

        var tableCard = new Card { Dock = DockStyle.Fill, Radius = 16, Padding = new Padding(14) };
        tableCard.Controls.Add(grid);
        tableCard.Controls.Add(empty);

        Controls.Add(tableCard);
        Controls.Add(Ui.Toolbar(search, count, "Buscar categoría…"));
        Controls.Add(Ui.PageHeader("Categorías", "Organiza los productos de tu almacén en categorías", addButton));
    }

    public override void RefreshData()
    {
        var q = search.Text.Trim();
        grid.Rows.Clear();
        foreach (var c in DataStore.Categories.Where(c => q.Length == 0 || Ui.Has(c.Nombre, q) || Ui.Has(c.Descripcion, q)))
        {
            int total = DataStore.Products.Count(p => p.Categoria == c);
            int i = grid.Rows.Add(c.Id.ToString("D3"), c.Nombre, c.Descripcion, total, "Editar", "Eliminar");
            grid.Rows[i].Tag = c;
            grid.Rows[i].Cells["Nombre"].Style.Font = Theme.F(10, FontStyle.Bold);
            grid.Rows[i].Cells["Nombre"].Style.ForeColor = Theme.Heading;
        }
        int n = grid.Rows.Count;
        count.Text = $"{n} {(n == 1 ? "categoría" : "categorías")}";
        grid.Visible = n > 0;
        empty.Visible = n == 0;
    }

    private void AddCategory()
    {
        using var dialog = new CategoryDialog();
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
        var category = new Category();
        dialog.ApplyTo(category);
        DataStore.AddCategory(category);
        RefreshData();
    }

    private void OnCellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Rows[e.RowIndex].Tag is not Category category) return;
        switch (grid.Columns[e.ColumnIndex].Name)
        {
            case "Editar":
                using (var dialog = new CategoryDialog(category))
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                    dialog.ApplyTo(category);
                }
                RefreshData();
                break;

            case "Eliminar":
                int used = DataStore.Products.Count(p => p.Categoria == category);
                if (used > 0)
                {
                    MessageBox.Show(FindForm(),
                        $"No se puede eliminar ‘{category.Nombre}’ porque tiene {used} producto(s) asociado(s).\nCambia o elimina esos productos primero.",
                        "Categoría en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var answer = MessageBox.Show(FindForm(),
                    $"¿Deseas eliminar la categoría ‘{category.Nombre}’? Esta acción no se puede deshacer.",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes) return;
                DataStore.Categories.Remove(category);
                RefreshData();
                break;
        }
    }
}

internal sealed class ProductsView : ViewBase
{
    private readonly DataGridView grid = Ui.CreateGrid(76);
    private readonly TextBox search = new();
    private readonly Label count = new();
    private readonly Label empty = Ui.EmptyLabel("No se encontraron productos.");

    public ProductsView()
    {
        var addButton = new RoundButton { Text = "+  Nuevo producto" };
        addButton.Click += (_, _) => AddProduct();

        grid.Columns.Add(new DataGridViewImageColumn
        {
            Name = "Foto",
            HeaderText = "FOTO",
            ImageLayout = DataGridViewImageCellLayout.Zoom,
            Width = 92,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { NullValue = null, Padding = new Padding(8) }
        });
        Ui.AddText(grid, "Codigo", "CÓDIGO", 110);
        Ui.AddText(grid, "Nombre", "PRODUCTO", 260, fill: true);
        Ui.AddText(grid, "Categoria", "CATEGORÍA", 170);
        Ui.AddText(grid, "Stock", "STOCK", 100);
        Ui.AddText(grid, "Precio", "PRECIO UNITARIO", 160);
        Ui.AddActions(grid);
        grid.CellClick += OnCellClick;
        search.TextChanged += (_, _) => RefreshData();

        var tableCard = new Card { Dock = DockStyle.Fill, Radius = 16, Padding = new Padding(14) };
        tableCard.Controls.Add(grid);
        tableCard.Controls.Add(empty);

        Controls.Add(tableCard);
        Controls.Add(Ui.Toolbar(search, count, "Buscar por código, nombre o categoría…"));
        Controls.Add(Ui.PageHeader("Productos", "Administra los productos de tu almacén", addButton));
    }

    public override void RefreshData()
    {
        var q = search.Text.Trim();
        grid.Rows.Clear();
        var filtered = DataStore.Products.Where(p =>
            q.Length == 0 || Ui.Has(p.Codigo, q) || Ui.Has(p.Nombre, q) || Ui.Has(p.CategoriaNombre, q));
        foreach (var p in filtered)
        {
            int i = grid.Rows.Add(p.Foto ?? Theme.Placeholder, p.Codigo, p.Nombre, p.CategoriaNombre, p.Stock,
                Theme.Money(p.Precio), "Editar", "Eliminar");
            var row = grid.Rows[i];
            row.Tag = p;
            row.Cells["Codigo"].Style.Font = Theme.F(10, FontStyle.Bold);
            row.Cells["Codigo"].Style.ForeColor = Theme.Primary;
            row.Cells["Nombre"].Style.Font = Theme.F(10, FontStyle.Bold);
            row.Cells["Precio"].Style.ForeColor = Theme.Green;
            row.Cells["Precio"].Style.Font = Theme.F(10, FontStyle.Bold);
            if (p.Stock <= 0)
            {
                row.Cells["Stock"].Style.ForeColor = Theme.Rose;
                row.Cells["Stock"].Style.Font = Theme.F(10, FontStyle.Bold);
            }
            else if (p.Stock <= DataStore.LowStock)
            {
                row.Cells["Stock"].Style.ForeColor = Theme.Amber;
                row.Cells["Stock"].Style.Font = Theme.F(10, FontStyle.Bold);
            }
        }
        int n = grid.Rows.Count;
        count.Text = $"{n} {(n == 1 ? "producto" : "productos")}";
        grid.Visible = n > 0;
        empty.Visible = n == 0;
    }

    private void AddProduct()
    {
        if (DataStore.Categories.Count == 0)
        {
            MessageBox.Show(FindForm(), "Primero registra al menos una categoría en la sección ‘Categorías’.",
                "Sin categorías", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new ProductDialog();
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
        var product = new Product();
        dialog.ApplyTo(product);
        DataStore.Products.Add(product);
        RefreshData();
    }

    private void OnCellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Rows[e.RowIndex].Tag is not Product product) return;
        switch (grid.Columns[e.ColumnIndex].Name)
        {
            case "Editar":
                using (var dialog = new ProductDialog(product))
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                    dialog.ApplyTo(product);
                }
                RefreshData();
                break;

            case "Eliminar":
                var answer = MessageBox.Show(FindForm(),
                    $"¿Deseas eliminar el producto ‘{product.Nombre}’? Esta acción no se puede deshacer.",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes) return;
                DataStore.Products.Remove(product);
                RefreshData();
                break;
        }
    }
}