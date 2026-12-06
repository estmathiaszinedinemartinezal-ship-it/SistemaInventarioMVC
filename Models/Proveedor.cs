using System.ComponentModel.DataAnnotations;

namespace TiendaWebMVC.Models
{
    public class Proveedor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la empresa es obligatorio")]
        public string NombreEmpresa { get; set; } = string.Empty;

        public string? Telefono { get; set; }
        public string? Correo { get; set; }

        public List<Producto>? Productos { get; set; }
    }
}