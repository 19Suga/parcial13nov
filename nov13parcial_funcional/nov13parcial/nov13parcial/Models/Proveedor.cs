using System.ComponentModel.DataAnnotations;

namespace nov13parcial.Models
{
    public class Proveedor
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string RazonSocial { get; set; } = string.Empty;

        [MaxLength(120)]
        public string? Contacto { get; set; }

        public ICollection<Producto>? Productos { get; set; }
    }
}

