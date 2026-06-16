using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Agenda.Models
{
    /// <summary>
    /// Representa un recordatorio asociado a un evento
    /// </summary>
    [Table("Recordatorios")]
    public class Recordatorio
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdRecordatorio { get; set; }

        [Required]
        public int IdEvento { get; set; }

        [Required(ErrorMessage = "El tiempo de anticipación es requerido")]
        [Range(1, 10080, ErrorMessage = "El tiempo debe estar entre 1 minuto y 7 días (10080 minutos)")]
        [Display(Name = "Minutos de Anticipación")]
        public int TiempoAntes { get; set; }

        [StringLength(200)]
        [Display(Name = "Mensaje del Recordatorio")]
        public string? Mensaje { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Tipo de Notificación")]
        public string TipoNotificacion { get; set; } = "Sistema";

        [Required]
        [Display(Name = "Fecha del Recordatorio")]
        public DateTime FechaRecordatorio { get; set; }

        [Display(Name = "Enviado")]
        public bool Enviado { get; set; } = false;

        [Display(Name = "Fecha de Envío")]
        public DateTime? FechaEnvio { get; set; }

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        // Relación
        [ForeignKey("IdEvento")]
        public virtual Evento? Evento { get; set; }
    }
}
