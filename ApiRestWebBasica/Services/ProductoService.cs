using ApiRestWebBasica.Models;

namespace ApiRestWebBasica.Services;

public class ProductoService
{
    private readonly List<Producto> _productos = new()
    {
        new Producto { Id = 1, Nombre = "Laptop", Precio = 6500, Stock = 8, Categoria = "Tecnología" },
        new Producto { Id = 2, Nombre = "Mouse", Precio = 125, Stock = 25, Categoria = "Accesorios" },
        new Producto { Id = 3, Nombre = "Teclado", Precio = 280, Stock = 14, Categoria = "Accesorios" }
    };

    private int _ultimoId = 3;

    public List<Producto> ObtenerTodos()
    {
        return _productos.OrderBy(p => p.Id).ToList();
    }

    public Producto? ObtenerPorId(int id)
    {
        return _productos.FirstOrDefault(p => p.Id == id);
    }

    public Producto Crear(Producto producto)
    {
        producto.Id = ++_ultimoId;
        _productos.Add(producto);
        return producto;
    }

    public bool Actualizar(int id, Producto productoActualizado)
    {
        var producto = ObtenerPorId(id);

        if (producto is null)
        {
            return false;
        }

        producto.Nombre = productoActualizado.Nombre;
        producto.Precio = productoActualizado.Precio;
        producto.Stock = productoActualizado.Stock;
        producto.Categoria = productoActualizado.Categoria;

        return true;
    }

    public bool Eliminar(int id)
    {
        var producto = ObtenerPorId(id);

        if (producto is null)
        {
            return false;
        }

        _productos.Remove(producto);
        return true;
    }
}
