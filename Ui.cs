using System.Drawing.Drawing2D;
using System.Globalization;
using System.Reflection;

namespace SistemaAlmacen;

internal static class Theme
{
    public static readonly Color Bg = Color.FromArgb(241, 245, 249);
    public static readonly Color Heading = Color.FromArgb(30, 58, 138);
    public static readonly Color Ink = Color.FromArgb(30, 41, 59);
    public static readonly Color Muted = Color.FromArgb(100, 116, 139);
    public static readonly Color Line = Color.FromArgb(226, 232, 240);
    public static readonly Color Primary = Color.FromArgb(37, 99, 235);
    public static readonly Color PrimaryDark = Color.FromArgb(29, 78, 216);
    public static readonly Color Violet = Color.FromArgb(124, 58, 237);
    public static readonly Color Teal = Color.FromArgb(13, 148, 136);
    public static readonly Color Amber = Color.FromArgb(217, 119, 6);
    public static readonly Color Rose = Color.FromArgb(225, 29, 72);
    public static readonly Color Green = Color.FromArgb(22, 163, 74);
    public static readonly Color SidebarTop = Color.FromArgb(30, 64, 175);
    public static readonly Color SidebarBottom = Color.FromArgb(67, 56, 202);
    public static readonly Color[] Palette = { Primary, Teal, Violet, Amber, Rose, Green };

    public static Font F(float size, FontStyle style = FontStyle.Regular) => new("Segoe UI", size, style);
    public static Font Symbol(float size, FontStyle style = FontStyle.Regular) => new("Segoe UI Symbol", size, style);

    public static string Money(decimal value) => "S/ " + value.ToString("N2", CultureInfo.InvariantCulture);

    public static GraphicsPath RoundRect(Rectangle r, int radius)
    {
        var path = new GraphicsPath();
        if (radius <= 0)
        {
            path.AddRectangle(r);
            return path;
        }
        int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        var arc = new Rectangle(r.Location, new Size(d, d));
        path.AddArc(arc, 180, 90);
        arc.X = r.Right - d;
        path.AddArc(arc, 270, 90);
        arc.Y = r.Bottom - d;
        path.AddArc(arc, 0, 90);
        arc.X = r.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }

    /// <summary>Carga un logo de la carpeta Assets (junto al .exe). Devuelve null si no existe.</summary>
    public static Image? LoadAsset(string file)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Assets", file);
        if (!File.Exists(path)) return null;
        using var ms = new MemoryStream(File.ReadAllBytes(path));
        using var img = Image.FromStream(ms);
        return new Bitmap(img);
    }

    /// <summary>Carga una foto reduciéndola para no gastar memoria.</summary>
    public static Bitmap LoadScaled(string path, int maxSide)
    {
        using var img = Image.FromFile(path);
        double scale = Math.Min(1.0, (double)maxSide / Math.Max(img.Width, img.Height));
        int w = Math.Max(1, (int)(img.Width * scale));
        int h = Math.Max(1, (int)(img.Height * scale));
        var bmp = new Bitmap(w, h);
        using var g = Graphics.FromImage(bmp);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.DrawImage(img, 0, 0, w, h);
        return bmp;
    }

    public static readonly Bitmap Placeholder = MakePlaceholder();

    private static Bitmap MakePlaceholder()
    {
        var bmp = new Bitmap(96, 96);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.White);
        using var path = RoundRect(new Rectangle(4, 4, 88, 88), 18);
        using var br = new SolidBrush(Color.FromArgb(239, 246, 255));
        g.FillPath(br, path);
        TextRenderer.DrawText(g, "▦", Symbol(26), new Rectangle(0, 0, 96, 96), Color.FromArgb(147, 197, 253),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        return bmp;
    }
}

/// <summary>Panel con esquinas redondeadas, fondo sólido o degradado.</summary>
internal class Card : Panel
{
    public int Radius { get; set; } = 16;
    public Color Fill { get; set; } = Color.White;
    public bool Border { get; set; } = true;
    public Color? GradFrom { get; set; }
    public Color? GradTo { get; set; }
    public float GradAngle { get; set; }

    public Card()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 2 || Height < 2) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = Radius == 0 ? ClientRectangle : new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = Theme.RoundRect(r, Radius);
        if (GradFrom.HasValue && GradTo.HasValue)
        {
            using var br = new LinearGradientBrush(ClientRectangle, GradFrom.Value, GradTo.Value, GradAngle);
            g.FillPath(br, path);
        }
        else
        {
            using var br = new SolidBrush(Fill);
            g.FillPath(br, path);
            if (Border)
            {
                using var pen = new Pen(Theme.Line);
                g.DrawPath(pen, path);
            }
        }
        base.OnPaint(e);
    }
}

internal class RoundButton : Control
{
    private bool hover;

    public Color Fill { get; set; } = Theme.Primary;
    public Color HoverFill { get; set; } = Theme.PrimaryDark;
    public Color TextColor { get; set; } = Color.White;
    public Color OutlineColor { get; set; } = Color.Transparent;
    public int Radius { get; set; } = 12;

    public RoundButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Font = Theme.F(10, FontStyle.Bold);
        Size = new Size(160, 44);
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 2 || Height < 2) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = Theme.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
        using (var br = new SolidBrush(hover ? HoverFill : Fill)) g.FillPath(br, path);
        if (OutlineColor != Color.Transparent)
        {
            using var pen = new Pen(OutlineColor);
            g.DrawPath(pen, path);
        }
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, TextColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
    }
}

internal sealed class NavButton : Control
{
    private bool hover;
    private bool selected;

    public string Glyph { get; set; } = "";

    public bool Selected
    {
        get => selected;
        set { selected = value; Invalidate(); }
    }

    public NavButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 2 || Height < 2) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (selected || hover)
        {
            using var path = Theme.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), 12);
            using var br = new SolidBrush(Color.FromArgb(selected ? 46 : 20, 255, 255, 255));
            g.FillPath(br, path);
        }
        if (selected)
        {
            using var bar = Theme.RoundRect(new Rectangle(0, (Height - 24) / 2, 5, 24), 2);
            using var br = new SolidBrush(Color.White);
            g.FillPath(br, bar);
        }
        var fore = selected ? Color.White : Color.FromArgb(219, 234, 254);
        TextRenderer.DrawText(g, Glyph, Theme.Symbol(14), new Rectangle(14, 0, 36, Height), fore,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, Text, Theme.F(11, selected ? FontStyle.Bold : FontStyle.Regular),
            new Rectangle(56, 0, Width - 60, Height), fore,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
    }
}

/// <summary>Base de las pantallas (Inicio, Categorías, Productos).</summary>
internal abstract class ViewBase : Panel
{
    protected ViewBase()
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Bg;
        DoubleBuffered = true;
    }

    public abstract void RefreshData();
}

internal static class Ui
{
    public static Label MakeLabel(string text, Font font, Color color, int x = 0, int y = 0) => new()
    {
        Text = text,
        Font = font,
        ForeColor = color,
        AutoSize = true,
        BackColor = Color.Transparent,
        Location = new Point(x, y)
    };

    public static bool Has(string? text, string query) =>
        text != null && text.Contains(query, StringComparison.OrdinalIgnoreCase);

    public static Panel PageHeader(string title, string subtitle, RoundButton? action)
    {
        var p = new Panel { Dock = DockStyle.Top, Height = 84, BackColor = Color.Transparent };
        p.Controls.Add(MakeLabel(title, Theme.F(24, FontStyle.Bold), Theme.Heading, 0, 4));
        p.Controls.Add(MakeLabel(subtitle, Theme.F(10.5f), Theme.Muted, 2, 50));
        if (action != null)
        {
            action.Size = new Size(210, 46);
            p.Controls.Add(action);
            void Place() => action.Location = new Point(p.Width - action.Width, 10);
            p.Resize += (_, _) => Place();
            Place();
        }
        return p;
    }

    public static Panel Toolbar(TextBox search, Label count, string placeholder)
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.Transparent };
        var box = new Card
        {
            Location = new Point(0, 0),
            Size = new Size(380, 46),
            Radius = 12,
            Padding = new Padding(16, 13, 12, 6)
        };
        search.BorderStyle = BorderStyle.None;
        search.Dock = DockStyle.Fill;
        search.Font = Theme.F(11);
        search.PlaceholderText = placeholder;
        search.BackColor = Color.White;
        search.ForeColor = Theme.Ink;
        box.Controls.Add(search);

        count.AutoSize = false;
        count.Size = new Size(240, 46);
        count.TextAlign = ContentAlignment.MiddleRight;
        count.Font = Theme.F(10, FontStyle.Bold);
        count.ForeColor = Theme.Muted;
        count.BackColor = Color.Transparent;
        void Place() => count.Location = new Point(panel.Width - count.Width, 0);
        panel.Resize += (_, _) => Place();

        panel.Controls.Add(count);
        panel.Controls.Add(box);
        Place();
        return panel;
    }

    public static Label EmptyLabel(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleCenter,
        ForeColor = Theme.Muted,
        BackColor = Color.White,
        Font = Theme.F(12),
        Visible = false
    };

    public static DataGridView CreateGrid(int rowHeight)
    {
        var g = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AllowUserToResizeColumns = false,
            AutoGenerateColumns = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Theme.Line,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 46
        };
        g.RowTemplate.Height = rowHeight;

        g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(71, 85, 105),
            Font = Theme.F(8.5f, FontStyle.Bold),
            SelectionBackColor = Color.FromArgb(241, 245, 249),
            SelectionForeColor = Color.FromArgb(71, 85, 105),
            Padding = new Padding(10, 0, 0, 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };
        g.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Theme.Ink,
            Font = Theme.F(10),
            SelectionBackColor = Color.FromArgb(239, 246, 255),
            SelectionForeColor = Theme.Ink,
            Padding = new Padding(10, 0, 0, 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };
        g.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(250, 251, 253),
            SelectionBackColor = Color.FromArgb(239, 246, 255),
            SelectionForeColor = Theme.Ink
        };

        typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(g, true);

        g.CellPainting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var name = g.Columns[e.ColumnIndex].Name;
            if (name == "Editar") PaintPill(e, "Editar", Theme.Primary, Color.FromArgb(219, 234, 254));
            else if (name == "Eliminar") PaintPill(e, "Eliminar", Theme.Rose, Color.FromArgb(255, 228, 230));
        };
        g.CellMouseEnter += (_, e) =>
        {
            bool action = e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                          g.Columns[e.ColumnIndex].Name is "Editar" or "Eliminar";
            g.Cursor = action ? Cursors.Hand : Cursors.Default;
        };
        g.CellMouseLeave += (_, _) => g.Cursor = Cursors.Default;
        return g;
    }

    private static void PaintPill(DataGridViewCellPaintingEventArgs e, string text, Color fore, Color back)
    {
        e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border | DataGridViewPaintParts.SelectionBackground);
        var g = e.Graphics!;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 34) / 2, e.CellBounds.Width - 16, 34);
        using var path = Theme.RoundRect(r, 10);
        using var br = new SolidBrush(back);
        g.FillPath(br, path);
        TextRenderer.DrawText(g, text, Theme.F(9, FontStyle.Bold), r, fore,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        e.Handled = true;
    }

    public static void AddText(DataGridView grid, string name, string header, int width, bool fill = false)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = header,
            Width = width,
            MinimumWidth = 70,
            AutoSizeMode = fill ? DataGridViewAutoSizeColumnMode.Fill : DataGridViewAutoSizeColumnMode.None,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
    }

    public static void AddActions(DataGridView grid)
    {
        AddText(grid, "Editar", "", 100);
        AddText(grid, "Eliminar", "", 116);
    }
}