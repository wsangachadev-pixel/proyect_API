using System.ComponentModel.DataAnnotations;

namespace CrudApi.Models;

public class Usuario
{
    public int Id { get; set; }
    [Required]
    [MaxLength(200)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }
}