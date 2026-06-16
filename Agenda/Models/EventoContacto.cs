using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Agenda.Models
{
    /// <summary>
    /// Representa la relación muchos a muchos entre Eventos y Contactos
    /// </summary>
    [Table("EventosContactos")]
    public class EventoContacto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdEventoContacto { get; set; }

        [Required]
        public int IdEvento { get; set; }

        [Required]
        public int IdContacto { get; set; }

        [Display(Name = "Fecha de Asociación")]
        public DateTime FechaAsociacion { get; set; } = DateTime.Now;

        // Relaciones
        [ForeignKey("IdEvento")]
        public virtual Evento? Evento { get; set; }

        [ForeignKey("IdContacto")]
        public virtual Contacto? Contacto { get; set; }
    }
}
