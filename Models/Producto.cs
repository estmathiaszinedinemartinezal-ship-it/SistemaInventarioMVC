using System.ComponentModel.DataAnnotations;

namespace TiendaWebMVC.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public decimal Precio { get; set; }

        [Required]
        public int Stock { get; set; }

        [Required(ErrorMessage = "Seleccione una categoría")]
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        [Required(ErrorMessage = "Seleccione un proveedor")]
        public int ProveedorId { get; set; }
        public Proveedor? Proveedor { get; set; }
    }
}