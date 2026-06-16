using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Agenda.Models
{
    /// <summary>
    /// Representa un estado de evento (Pendiente, Completado, Cancelado)
    /// </summary>
    [Table("EstadosEvento")]
    public class EstadoEvento
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdEstado { get; set; }

        [Required(ErrorMessage = "El nombre del estado es requerido")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        [Display(Name = "Estado")]
        public string NombreEstado { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [StringLength(7)]
        [Display(Name = "Color (Hex)")]
        public string ColorHex { get; set; } = "#6c757d";

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        // Relación: Un estado puede tener muchos eventos
        public virtual ICollection<Evento> Eventos { get; set; } = new List<Evento>();
    }
}
