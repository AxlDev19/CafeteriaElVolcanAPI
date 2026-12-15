using CafeteriaElVolcan.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace CafeteriaElVolcan.Api.Models;
public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public TipoCategoria Categoria { get; set; }
    public bool Disponible { get; set; } = true;
}
