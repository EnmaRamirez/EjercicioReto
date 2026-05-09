using ApiRestWebBasica.Models;
using ApiRestWebBasica.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiRestWebBasica.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly ProductoService _productoService;

    public ProductosController(ProductoService productoService)
    {
        _productoService = productoService;
    }

    [HttpGet]
    public ActionResult<List<Producto>> ObtenerTodos()
    {
        return Ok(_productoService.ObtenerTodos());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Producto> ObtenerPorId(int id)
    {
        var producto = _productoService.ObtenerPorId(id);

        if (producto is null)
        {
            return NotFound(new { mensaje = "Producto no encontrado" });
        }

        return Ok(producto);
    }

    [HttpPost]
    public ActionResult<Producto> Crear(Producto producto)
    {
        var productoCreado = _productoService.Crear(producto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = productoCreado.Id }, productoCreado);
    }

    [HttpPut("{id:int}")]
    public IActionResult Actualizar(int id, Producto producto)
    {
        var actualizado = _productoService.Actualizar(id, producto);

        if (!actualizado)
        {
            return NotFound(new { mensaje = "Producto no encontrado" });
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Eliminar(int id)
    {
        var eliminado = _productoService.Eliminar(id);

        if (!eliminado)
        {
            return NotFound(new { mensaje = "Producto no encontrado" });
        }

        return NoContent();
    }
}
