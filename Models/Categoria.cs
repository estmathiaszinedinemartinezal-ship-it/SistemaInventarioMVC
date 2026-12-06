using System.ComponentModel.DataAnnotations;

namespace TiendaWebMVC.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public List<Producto>? Productos { get; set; }
    }
}