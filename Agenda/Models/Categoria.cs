using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Agenda.Models
{
    /// <summary>
    /// Representa una categoría para clasificar eventos
    /// </summary>
    [Table("Categorias")]
    public class Categoria
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCategoria { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es requerido")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        [Display(Name = "Nombre de Categoría")]
        public string NombreCategoria { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [StringLength(7)]
        [Display(Name = "Color (Hex)")]
        [RegularExpression(@"^#([A-Fa-f0-9]{6})$", ErrorMessage = "El color debe estar en formato hexadecimal (#RRGGBB)")]
        public string ColorHex { get; set; } = "#007bff";

        [StringLength(50)]
        [Display(Name = "Icono")]
        public string? Icono { get; set; }

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        // Relación: Una categoría puede tener muchos eventos
        public virtual ICollection<Evento> Eventos { get; set; } = new List<Evento>();
    }
}
