using CafeteriaElVolcan.Api.Dtos;
using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CafeteriaElVolcan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _pedidoService;

    public PedidosController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    [HttpGet]
    public ActionResult<List<PedidoDto>> ObtenerTodos(EstadoPedido? estado)
    {
        return Ok(_pedidoService.ObtenerTodos(estado));
    }

    [HttpGet("{id}")]
    public ActionResult<PedidoDto> ObtenerPorId(int id)
    {
        var pedido = _pedidoService.ObtenerPorId(id);
        return Ok(pedido);
    }

    [HttpPost]
    public ActionResult<PedidoDto> Crear(CrearPedidoDto dto)
    {
        var pedido = _pedidoService.Crear(dto);        
        return CreatedAtAction(nameof(ObtenerPorId), new { id = pedido.Id }, pedido);
    }

    [HttpPut("{id}/estado")]
    public IActionResult CambiarEstado(int id, CambiarEstadoPedidoDto nuevoEstado)
    {
        _pedidoService.CambiarEstado(id, nuevoEstado);
        return NoContent();
    }
}