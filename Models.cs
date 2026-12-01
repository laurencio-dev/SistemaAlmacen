namespace SistemaAlmacen;

internal sealed class Category
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";

    public override string ToString() => Nombre;
}

internal sealed class Product
{
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public Category? Categoria { get; set; }
    public int Stock { get; set; }
    public decimal Precio { get; set; }
    public Image? Foto { get; set; }

    public string CategoriaNombre => Categoria?.Nombre ?? "Sin categoría";
}

/// <summary>Almacenamiento en memoria compartido por todas las pantallas.</summary>
internal static class DataStore
{
    public const int LowStock = 10;

    public static readonly List<Category> Categories = new();
    public static readonly List<Product> Products = new();

    private static int nextCategoryId = 1;

    public static void AddCategory(Category category)
    {
        category.Id = nextCategoryId++;
        Categories.Add(category);
    }

    /// <summary>Datos de ejemplo para que el dashboard se vea completo. Borra la llamada en Form1 si no los quieres.</summary>
    public static void Seed()
    {
        var abarrotes = new Category { Nombre = "Abarrotes", Descripcion = "Alimentos de consumo diario y despensa" };
        var bebidas = new Category { Nombre = "Bebidas", Descripcion = "Aguas, gaseosas, jugos y refrescos" };
        var limpieza = new Category { Nombre = "Limpieza", Descripcion = "Productos de aseo y limpieza del hogar" };
        var tecnologia = new Category { Nombre = "Tecnología", Descripcion = "Accesorios y periféricos de cómputo" };
        foreach (var c in new[] { abarrotes, bebidas, limpieza, tecnologia }) AddCategory(c);

        Products.Add(new Product { Codigo = "A01", Nombre = "Arroz extra 1 kg", Categoria = abarrotes, Stock = 48, Precio = 4.50m });
        Products.Add(new Product { Codigo = "A02", Nombre = "Aceite vegetal 1 L", Categoria = abarrotes, Stock = 8, Precio = 9.90m });
        Products.Add(new Product { Codigo = "B01", Nombre = "Agua mineral 625 ml", Categoria = bebidas, Stock = 120, Precio = 1.50m });
        Products.Add(new Product { Codigo = "B02", Nombre = "Gaseosa 2 L", Categoria = bebidas, Stock = 0, Precio = 8.00m });
        Products.Add(new Product { Codigo = "L01", Nombre = "Detergente en polvo 800 g", Categoria = limpieza, Stock = 25, Precio = 12.50m });
        Products.Add(new Product { Codigo = "T01", Nombre = "Mouse inalámbrico", Categoria = tecnologia, Stock = 6, Precio = 35.00m });
    }
}