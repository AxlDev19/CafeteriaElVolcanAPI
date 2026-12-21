using CafeteriaElVolcan.Api.Dtos;
using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Models;

namespace CafeteriaElVolcan.Api.Services;

public interface IPedidoService
{
    public Pedido Crear(CrearPedidoDto dto);
    public void CambiarEstado(int id, EstadoPedido estado);
}