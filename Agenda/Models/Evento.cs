using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Agenda.Models
{
    /// <summary>
    /// Representa un evento o cita en la agenda
    /// </summary>
    [Table("Eventos")]
    public class Evento
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdEvento { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "La categoría es requerida")]
        [Display(Name = "Categoría")]
        public int IdCategoria { get; set; }

        [Required(ErrorMessage = "El estado es requerido")]
        [Display(Name = "Estado")]
        public int IdEstado { get; set; }

        [Required(ErrorMessage = "El título es requerido")]
        [StringLength(100, ErrorMessage = "El título no puede exceder 100 caracteres")]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Descripción")]
        [DataType(DataType.MultilineText)]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es requerida")]
        [Display(Name = "Fecha de Inicio")]
        [DataType(DataType.DateTime)]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "La fecha de fin es requerida")]
        [Display(Name = "Fecha de Fin")]
        [DataType(DataType.DateTime)]
        public DateTime FechaFin { get; set; }

        [StringLength(200)]
        [Display(Name = "Ubicación")]
        public string? Ubicacion { get; set; }

        [Display(Name = "Todo el Día")]
        public bool TodoElDia { get; set; } = false;

        [Required]
        [StringLength(20)]
        [Display(Name = "Prioridad")]
        public string Prioridad { get; set; } = "Media";

        [StringLength(1000)]
        [Display(Name = "Notas Adicionales")]
        [DataType(DataType.MultilineText)]
        public string? Notas { get; set; }

        [Display(Name = "Fecha de Creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Display(Name = "Fecha de Modificación")]
        public DateTime? FechaModificacion { get; set; }

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        // Relaciones
        [ForeignKey("IdUsuario")]
        public virtual Usuario? Usuario { get; set; }

        [ForeignKey("IdCategoria")]
        public virtual Categoria? Categoria { get; set; }

        [ForeignKey("IdEstado")]
        public virtual EstadoEvento? Estado { get; set; }

        public virtual ICollection<Recordatorio> Recordatorios { get; set; } = new List<Recordatorio>();
        public virtual ICollection<EventoContacto> EventosContactos { get; set; } = new List<EventoContacto>();
    }
}
