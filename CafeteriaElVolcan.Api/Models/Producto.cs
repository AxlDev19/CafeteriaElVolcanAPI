using CafeteriaElVolcan.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace CafeteriaElVolcan.Api.Models;
public class Producto
{
    int Id { get; set; }
    string Nombre { get; set; } = string.Empty;
    string? Descripcion { get; set; }
    decimal Precio { get; set; }
    TipoCategoria Categoria { get; set; }
    bool Disponible { get; set; } = true;
}