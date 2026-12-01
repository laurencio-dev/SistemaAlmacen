using System.Drawing.Drawing2D;

namespace SistemaAlmacen;

internal sealed class DashboardView : ViewBase
{
    private readonly StatCard categoriesCard = new("CATEGORÍAS", "▤", Theme.Primary);
    private readonly StatCard productsCard = new("PRODUCTOS", "▦", Theme.Teal);
    private readonly StatCard unitsCard = new("UNIDADES EN STOCK", "◉", Theme.Violet);
    private readonly StatCard valueCard = new("VALOR INVENTARIO", "S/", Theme.Amber);
    private readonly CategoryBarsCard bars = new();
    private readonly LowStockCard lowStock = new();

    public DashboardView()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 138));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(BuildHero(), 0, 0);
        root.Controls.Add(BuildStats(), 0, 1);
        root.Controls.Add(BuildLower(), 0, 2);
        Controls.Add(root);
    }

    private Control BuildHero()
    {
        var hero = new HeroCard
        {
            Dock = DockStyle.Fill,
            Radius = 22,
            GradFrom = Theme.Primary,
            GradTo = Theme.Violet,
            GradAngle = 0f,
            Margin = new Padding(0, 0, 0, 20)
        };

        var instituteCard = new Card
        {
            Location = new Point(28, 30),
            Size = new Size(340, 130),
            Radius = 18,
            Fill = Color.White,
            Border = false,
            Padding = new Padding(14)
        };
        instituteCard.Controls.Add(new PictureBox
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = Theme.LoadAsset("logo-instituto.jpeg"),
            BackColor = Color.White
        });

        var careerCard = new Card
        {
            Size = new Size(130, 130),
            Radius = 20,
            Fill = Color.White,
            Border = false,
            Padding = new Padding(10)
        };
        careerCard.Controls.Add(new PictureBox
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = Theme.LoadAsset("logo-carrera.jpeg"),
            BackColor = Color.White
        });

        const int textX = 392;
        var light = Color.FromArgb(191, 219, 254);
        var welcome = Ui.MakeLabel("SISTEMA DE CONTROL DE ALMACÉN", Theme.F(9.5f, FontStyle.Bold), light, textX, 26);
        var title = Ui.MakeLabel("IESTP “ALTO HUALLAGA” - TOCACHE", Theme.F(20, FontStyle.Bold), Color.White, textX, 48);
        title.AutoSize = false;
        title.AutoEllipsis = true;
        title.Size = new Size(420, 40);

        var careerCaption = Ui.MakeLabel("CARRERA", Theme.F(8.5f, FontStyle.Bold), light, textX, 104);
        var careerValue = Ui.MakeLabel("APSTI", Theme.F(15, FontStyle.Bold), Color.White, textX, 122);
        var courseCaption = Ui.MakeLabel("CURSO", Theme.F(8.5f, FontStyle.Bold), light, textX + 130, 104);
        var courseValue = Ui.MakeLabel("Desarrollo de aplicaciones de escritorio", Theme.F(13, FontStyle.Bold), Color.White, textX + 130, 123);
        courseValue.AutoSize = false;
        courseValue.Size = new Size(300, 46);

        hero.Controls.AddRange(new Control[]
        {
            instituteCard, careerCard, welcome, title, careerCaption, careerValue, courseCaption, courseValue
        });

        void LayoutHero()
        {
            careerCard.Location = new Point(hero.Width - 28 - careerCard.Width, (hero.Height - careerCard.Height) / 2);
            int textWidth = Math.Max(220, careerCard.Left - 20 - textX);
            title.Width = textWidth;
            courseValue.Width = Math.Max(150, textWidth - 130);
        }
        hero.Resize += (_, _) => LayoutHero();
        LayoutHero();
        return hero;
    }

    private Control BuildStats()
    {
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        for (int i = 0; i < 4; i++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        var cards = new[] { categoriesCard, productsCard, unitsCard, valueCard };
        for (int i = 0; i < cards.Length; i++)
        {
            cards[i].Dock = DockStyle.Fill;
            cards[i].Margin = new Padding(0, 0, i == cards.Length - 1 ? 0 : 16, 20);
            table.Controls.Add(cards[i], i, 0);
        }
        return table;
    }

    private Control BuildLower()
    {
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        bars.Dock = DockStyle.Fill;
        bars.Margin = new Padding(0, 0, 16, 0);
        lowStock.Dock = DockStyle.Fill;
        lowStock.Margin = new Padding(0);
        table.Controls.Add(bars, 0, 0);
        table.Controls.Add(lowStock, 1, 0);
        return table;
    }

    public override void RefreshData()
    {
        var categories = DataStore.Categories;
        var products = DataStore.Products;

        categoriesCard.SetValue(categories.Count.ToString());
        productsCard.SetValue(products.Count.ToString());
        unitsCard.SetValue(products.Sum(p => p.Stock).ToString("N0"));
        valueCard.SetValue(Theme.Money(products.Sum(p => p.Stock * p.Precio)));

        bars.SetData(categories
            .Select(c => (Name: c.Nombre, Count: products.Count(p => p.Categoria == c)))
            .OrderByDescending(x => x.Count)
            .ToList());
        lowStock.SetData(products.Where(p => p.Stock <= DataStore.LowStock).OrderBy(p => p.Stock).ToList());
    }
}

/// <summary>Banner con degradado y círculos decorativos translúcidos.</summary>
internal sealed class HeroCard : Card
{
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 2 || Height < 2) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = Theme.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
        g.SetClip(path, CombineMode.Intersect);
        using var a = new SolidBrush(Color.FromArgb(22, 255, 255, 255));
        using var b = new SolidBrush(Color.FromArgb(14, 255, 255, 255));
        g.FillEllipse(a, Width - 260, -120, 360, 360);
        g.FillEllipse(b, Width - 460, Height - 100, 300, 300);
        g.ResetClip();
    }
}

internal sealed class StatCard : Card
{
    private readonly string caption;
    private readonly string glyph;
    private readonly Color accent;
    private string value = "0";

    public StatCard(string caption, string glyph, Color accent)
    {
        this.caption = caption;
        this.glyph = glyph;
        this.accent = accent;
        Radius = 16;
    }

    public void SetValue(string text)
    {
        value = text;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var circle = new Rectangle(22, (Height - 52) / 2, 52, 52);
        using (var br = new SolidBrush(Color.FromArgb(30, accent))) g.FillEllipse(br, circle);
        TextRenderer.DrawText(g, glyph, Theme.Symbol(glyph.Length > 1 ? 13 : 17, FontStyle.Bold), circle, accent,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        int x = circle.Right + 16;
        int w = Math.Max(20, Width - x - 12);
        const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.SingleLine |
                                      TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
        TextRenderer.DrawText(g, caption, Theme.F(8.5f, FontStyle.Bold), new Rectangle(x, circle.Top + 2, w, 20), Theme.Muted, flags);
        TextRenderer.DrawText(g, value, Theme.F(19, FontStyle.Bold), new Rectangle(x, circle.Top + 22, w, 34), Theme.Heading, flags);
    }
}

internal sealed class CategoryBarsCard : Card
{
    private List<(string Name, int Count)> data = new();

    public void SetData(List<(string Name, int Count)> items)
    {
        data = items;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.SingleLine |
                                      TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
        TextRenderer.DrawText(g, "Productos por categoría", Theme.F(13, FontStyle.Bold), new Point(24, 18), Theme.Heading, TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, "Distribución del inventario", Theme.F(9), new Point(24, 44), Theme.Muted, TextFormatFlags.NoPadding);

        if (data.Count == 0)
        {
            TextRenderer.DrawText(g, "Aún no hay categorías registradas", Theme.F(11), new Rectangle(0, 0, Width, Height), Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        int max = Math.Max(1, data.Max(d => d.Count));
        int y = 82;
        const int rowHeight = 46;
        int trackWidth = Width - 48;
        for (int i = 0; i < data.Count && y + rowHeight <= Height - 8; i++, y += rowHeight)
        {
            var (name, count) = data[i];
            var color = Theme.Palette[i % Theme.Palette.Length];
            TextRenderer.DrawText(g, name, Theme.F(10, FontStyle.Bold), new Rectangle(24, y, Math.Max(20, trackWidth - 90), 20), Theme.Ink, flags);
            TextRenderer.DrawText(g, $"{count} prod.", Theme.F(9.5f, FontStyle.Bold), new Rectangle(Width - 24 - 90, y, 90, 20), color,
                TextFormatFlags.Right | TextFormatFlags.Top | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

            var track = new Rectangle(24, y + 24, trackWidth, 10);
            using (var path = Theme.RoundRect(track, 5))
            using (var br = new SolidBrush(Color.FromArgb(241, 245, 249)))
                g.FillPath(br, path);
            if (count > 0)
            {
                int fillWidth = Math.Max(10, (int)(trackWidth * (count / (double)max)));
                using var path = Theme.RoundRect(new Rectangle(24, y + 24, fillWidth, 10), 5);
                using var br = new SolidBrush(color);
                g.FillPath(br, path);
            }
        }
    }
}

internal sealed class LowStockCard : Card
{
    private List<Product> items = new();

    public void SetData(List<Product> products)
    {
        items = products;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.SingleLine |
                                      TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
        TextRenderer.DrawText(g, "Atención de stock", Theme.F(13, FontStyle.Bold), new Point(24, 18), Theme.Heading, TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, $"Productos con {DataStore.LowStock} unidades o menos", Theme.F(9), new Point(24, 44), Theme.Muted, TextFormatFlags.NoPadding);

        if (items.Count == 0)
        {
            TextRenderer.DrawText(g, "✓  Todo el inventario está en niveles saludables", Theme.F(10.5f, FontStyle.Bold),
                new Rectangle(0, 0, Width, Height), Theme.Green,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        int y = 82;
        const int rowHeight = 50;
        for (int i = 0; i < items.Count && y + rowHeight <= Height - 8; i++, y += rowHeight)
        {
            var p = items[i];
            var color = p.Stock <= 0 ? Theme.Rose : Theme.Amber;
            TextRenderer.DrawText(g, p.Nombre, Theme.F(10, FontStyle.Bold), new Rectangle(24, y, Width - 48 - 100, 20), Theme.Ink, flags);
            TextRenderer.DrawText(g, p.CategoriaNombre, Theme.F(9), new Rectangle(24, y + 20, Width - 48 - 100, 18), Theme.Muted, flags);

            var pill = new Rectangle(Width - 24 - 84, y + 4, 84, 28);
            using (var path = Theme.RoundRect(pill, 14))
            using (var br = new SolidBrush(Color.FromArgb(28, color)))
                g.FillPath(br, path);
            TextRenderer.DrawText(g, p.Stock <= 0 ? "Agotado" : $"{p.Stock} und.", Theme.F(9, FontStyle.Bold), pill, color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}