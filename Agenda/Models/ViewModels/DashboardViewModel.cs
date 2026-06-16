namespace Agenda.Models.ViewModels
{
    /// <summary>
    /// ViewModel para el Dashboard con estadísticas del usuario
    /// </summary>
    public class DashboardViewModel
    {
        public string NombreUsuario { get; set; } = string.Empty;
        public string RolUsuario { get; set; } = string.Empty;
        public int TotalContactos { get; set; }
        public int TotalEventos { get; set; }
        public int EventosPendientes { get; set; }
        public int EventosCompletados { get; set; }
        public int RecordatoriosPendientes { get; set; }
        public List<Evento> ProximosEventos { get; set; } = new List<Evento>();
        public List<Evento> EventosHoy { get; set; } = new List<Evento>();
    }
}
