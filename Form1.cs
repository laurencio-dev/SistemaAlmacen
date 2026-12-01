namespace SistemaAlmacen;

public sealed class Form1 : Form
{
    private readonly Panel host = new()
    {
        Dock = DockStyle.Fill,
        BackColor = Theme.Bg,
        Padding = new Padding(32, 26, 32, 24)
    };

    private readonly DashboardView dashboard = new();
    private readonly CategoriesView categories = new();
    private readonly ProductsView products = new();
    private readonly List<NavButton> navButtons = new();

    public Form1()
    {
        Text = "Sistema de Control de Almacén - IESTP “Alto Huallaga”";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1200, 700);
        BackColor = Theme.Bg;
        Font = Theme.F(10);
        DoubleBuffered = true;

        DataStore.Seed(); // datos de ejemplo; quita esta línea para iniciar vacío

        var shell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Theme.Bg,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        shell.Controls.Add(BuildSidebar(), 0, 0);
        shell.Controls.Add(host, 1, 0);
        Controls.Add(shell);

        Navigate(dashboard, navButtons[0]);
    }

    private Control BuildSidebar()
    {
        var sidebar = new Card
        {
            Dock = DockStyle.Fill,
            Radius = 0,
            GradFrom = Theme.SidebarTop,
            GradTo = Theme.SidebarBottom,
            GradAngle = 90f,
            Margin = Padding.Empty,
            Padding = new Padding(20, 0, 20, 20)
        };

        var logoCard = new Card
        {
            Location = new Point(20, 26),
            Size = new Size(72, 72),
            Radius = 18,
            Fill = Color.White,
            Border = false,
            Padding = new Padding(6)
        };
        logoCard.Controls.Add(new PictureBox
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = Theme.LoadAsset("logo-carrera.jpeg"),
            BackColor = Color.White
        });
        sidebar.Controls.Add(logoCard);
        sidebar.Controls.Add(Ui.MakeLabel("ALMACÉN", Theme.F(17, FontStyle.Bold), Color.White, 104, 34));
        sidebar.Controls.Add(Ui.MakeLabel("Control de inventario", Theme.F(9), Color.FromArgb(191, 219, 254), 106, 66));
        sidebar.Controls.Add(Ui.MakeLabel("MENÚ", Theme.F(8.5f, FontStyle.Bold), Color.FromArgb(147, 197, 253), 26, 130));

        var items = new (string Text, string Glyph, ViewBase View)[]
        {
            ("Inicio", "⌂", dashboard),
            ("Categorías", "▤", categories),
            ("Productos", "▦", products)
        };
        for (int i = 0; i < items.Length; i++)
        {
            var (text, glyph, view) = items[i];
            var button = new NavButton
            {
                Text = text,
                Glyph = glyph,
                Location = new Point(20, 156 + i * 56),
                Size = new Size(220, 48)
            };
            button.Click += (_, _) => Navigate(view, button);
            navButtons.Add(button);
            sidebar.Controls.Add(button);
        }

        var footer = new Card
        {
            Dock = DockStyle.Bottom,
            Height = 104,
            Radius = 16,
            Fill = Color.FromArgb(34, 255, 255, 255),
            Border = false,
            Padding = new Padding(16, 12, 16, 10)
        };
        var name = new Label
        {
            Text = "Efraín Gabriel Castañeda Aburto",
            Dock = DockStyle.Fill,
            Font = Theme.F(11, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent
        };
        var caption = new Label
        {
            Text = "Desarrollado por:",
            Dock = DockStyle.Top,
            Height = 22,
            Font = Theme.F(9),
            ForeColor = Color.FromArgb(191, 219, 254),
            BackColor = Color.Transparent
        };
        footer.Controls.Add(name);
        footer.Controls.Add(caption);
        sidebar.Controls.Add(footer);
        return sidebar;
    }

    private void Navigate(ViewBase view, NavButton button)
    {
        foreach (var b in navButtons) b.Selected = b == button;
        host.SuspendLayout();
        host.Controls.Clear();
        host.Controls.Add(view);
        host.ResumeLayout();
        view.RefreshData();
    }
}