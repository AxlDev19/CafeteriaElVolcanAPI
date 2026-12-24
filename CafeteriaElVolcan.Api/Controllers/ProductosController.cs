using CafeteriaElVolcan.Api.Dtos;
using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CafeteriaElVolcan.Api.Controllers;

[ApiController]
[Route("/api/[Controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _productoService;

    public ProductosController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    [HttpGet]
    public ActionResult<List<ProductoDto>> ObtenerTodos([FromQuery] TipoCategoria? categoria, [FromQuery] bool? soloDisponibles)
    {
        return Ok(_productoService.ObtenerTodos(categoria, soloDisponibles));
    }

    [HttpGet("{id}")]
    public ActionResult<ProductoDto> ObtenerPorId(int id)
    {
        var producto = _productoService.ObtenerPorId(id);
        return Ok(producto);
    }

    [HttpPost]
    public ActionResult<ProductoDto> Crear(CrearProductoDto dto)
    {
        var producto = _productoService.Crear(dto);
        var productoDTO = new ProductoDto(producto.Id, producto.Nombre, producto.Descripcion, producto.Precio, producto.Categoria, producto.Disponible);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = producto.Id }, productoDTO);
    }

    [HttpPut("{id}")]
    public IActionResult Actualizar(int id, ActualizarProductoDto dto)
    {
        _productoService.Actualizar(id, dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Eliminar(int id)
    {
        _productoService.Eliminar(id);
        return NoContent();
    }
}