using System.ComponentModel.DataAnnotations;

namespace nov13parcial.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Descripcion { get; set; }

        public ICollection<Producto>? Productos { get; set; }
    }
}
