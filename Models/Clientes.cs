// Modelo Clientes
using System.ComponentModel.DataAnnotations;
namespace ApiEmpresa.models;

public class Clientes
{
    [Key]
    public Int32 id_cliente { get; set; }
    public string? Nit { get; set; }
    public string? Nombres { get; set; }
    public string? Apellidos { get; set; }
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public DateTime Fecha_nacimiento { get; set; }

}