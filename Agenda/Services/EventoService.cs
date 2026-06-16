using Agenda.Data;
using Agenda.Models;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Services
{
    /// <summary>
    /// Servicio para gestión de eventos, recordatorios y estadísticas
    /// </summary>
    public class EventoService
    {
        private readonly AgendaDbContext _context;

        public EventoService(AgendaDbContext context)
        {
            _context = context;
        }

        #region Eventos

        /// <summary>
        /// Obtiene todos los eventos activos de un usuario
        /// </summary>
        public async Task<List<Evento>> GetEventosByUsuarioAsync(int idUsuario)
        {
            return await _context.Eventos
                .Include(e => e.Categoria)
                .Include(e => e.Estado)
                .Include(e => e.Recordatorios)
                .Where(e => e.IdUsuario == idUsuario && e.Activo)
                .OrderByDescending(e => e.FechaInicio)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene un evento por su ID
        /// </summary>
        public async Task<Evento?> GetEventoByIdAsync(int idEvento, int idUsuario)
        {
            return await _context.Eventos
                .Include(e => e.Categoria)
                .Include(e => e.Estado)
                .Include(e => e.Recordatorios)
                .Include(e => e.EventosContactos)
                    .ThenInclude(ec => ec.Contacto)
                .FirstOrDefaultAsync(e => e.IdEvento == idEvento && e.IdUsuario == idUsuario && e.Activo);
        }

        /// <summary>
        /// Obtiene los eventos del día actual
        /// </summary>
        public async Task<List<Evento>> GetEventosHoyAsync(int idUsuario)
        {
            var hoy = DateTime.Today;
            var manana = hoy.AddDays(1);

            return await _context.Eventos
                .Include(e => e.Categoria)
                .Include(e => e.Estado)
                .Where(e => e.IdUsuario == idUsuario && e.Activo &&
                    e.FechaInicio >= hoy && e.FechaInicio < manana)
                .OrderBy(e => e.FechaInicio)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene los próximos eventos (próximos 7 días)
        /// </summary>
        public async Task<List<Evento>> GetProximosEventosAsync(int idUsuario, int dias = 7)
        {
            var fechaInicio = DateTime.Now;
            var fechaFin = fechaInicio.AddDays(dias);

            return await _context.Eventos
                .Include(e => e.Categoria)
                .Include(e => e.Estado)
                .Where(e => e.IdUsuario == idUsuario && e.Activo &&
                    e.FechaInicio >= fechaInicio && e.FechaInicio <= fechaFin)
                .OrderBy(e => e.FechaInicio)
                .Take(10)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene eventos por categoría
        /// </summary>
        public async Task<List<Evento>> GetEventosByCategoriaAsync(int idUsuario, int idCategoria)
        {
            return await _context.Eventos
                .Include(e => e.Categoria)
                .Include(e => e.Estado)
                .Where(e => e.IdUsuario == idUsuario && e.IdCategoria == idCategoria && e.Activo)
                .OrderByDescending(e => e.FechaInicio)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene eventos por estado
        /// </summary>
        public async Task<List<Evento>> GetEventosByEstadoAsync(int idUsuario, int idEstado)
        {
            return await _context.Eventos
                .Include(e => e.Categoria)
                .Include(e => e.Estado)
                .Where(e => e.IdUsuario == idUsuario && e.IdEstado == idEstado && e.Activo)
                .OrderByDescending(e => e.FechaInicio)
                .ToListAsync();
        }

        /// <summary>
        /// Crea un nuevo evento
        /// </summary>
        public async Task<Evento?> CreateEventoAsync(Evento evento)
        {
            try
            {
                evento.FechaCreacion = DateTime.Now;
                evento.Activo = true;

                _context.Eventos.Add(evento);
                await _context.SaveChangesAsync();
                return evento;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Actualiza un evento existente
        /// </summary>
        public async Task<bool> UpdateEventoAsync(Evento evento)
        {
            try
            {
                // Buscar el evento existente en la base de datos
                var eventoExistente = await _context.Eventos
                    .FirstOrDefaultAsync(e => e.IdEvento == evento.IdEvento && e.IdUsuario == evento.IdUsuario && e.Activo);

                if (eventoExistente == null)
                {
                    System.Diagnostics.Debug.WriteLine($"Evento no encontrado: IdEvento={evento.IdEvento}, IdUsuario={evento.IdUsuario}");
                    return false;
                }

                // Actualizar SOLO los campos editables
                eventoExistente.Titulo = evento.Titulo;
                eventoExistente.Descripcion = evento.Descripcion;
                eventoExistente.FechaInicio = evento.FechaInicio;
                eventoExistente.FechaFin = evento.FechaFin;
                eventoExistente.Ubicacion = evento.Ubicacion;
                eventoExistente.TodoElDia = evento.TodoElDia;
                eventoExistente.Prioridad = evento.Prioridad;
                eventoExistente.IdCategoria = evento.IdCategoria;
                eventoExistente.IdEstado = evento.IdEstado;
                eventoExistente.Notas = evento.Notas;
                eventoExistente.FechaModificacion = DateTime.Now;

                // Guardar cambios
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                // Log detallado del error
                System.Diagnostics.Debug.WriteLine($"Error al actualizar evento: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"InnerException: {ex.InnerException?.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// Elimina un evento (borrado lógico)
        /// </summary>
        public async Task<bool> DeleteEventoAsync(int idEvento, int idUsuario)
        {
            try
            {
                var evento = await _context.Eventos
                    .FirstOrDefaultAsync(e => e.IdEvento == idEvento && e.IdUsuario == idUsuario && e.Activo);

                if (evento == null)
                {
                    System.Diagnostics.Debug.WriteLine($"Evento no encontrado para eliminar: IdEvento={idEvento}, IdUsuario={idUsuario}");
                    return false;
                }

                // Borrado lógico
                evento.Activo = false;
                evento.FechaModificacion = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al eliminar evento: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"InnerException: {ex.InnerException?.Message}");
                return false;
            }
        }

        /// <summary>
        /// Cambia el estado de un evento
        /// </summary>
        public async Task<bool> CambiarEstadoEventoAsync(int idEvento, int idUsuario, int nuevoEstado)
        {
            try
            {
                var evento = await _context.Eventos
                    .FirstOrDefaultAsync(e => e.IdEvento == idEvento && e.IdUsuario == idUsuario && e.Activo);

                if (evento == null)
                    return false;

                evento.IdEstado = nuevoEstado;
                evento.FechaModificacion = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al cambiar estado: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region Recordatorios

        /// <summary>
        /// Crea un recordatorio para un evento
        /// </summary>
        public async Task<bool> CreateRecordatorioAsync(Recordatorio recordatorio)
        {
            try
            {
                recordatorio.Activo = true;
                recordatorio.Enviado = false;

                _context.Recordatorios.Add(recordatorio);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Obtiene los recordatorios de un evento
        /// </summary>
        public async Task<List<Recordatorio>> GetRecordatoriosByEventoAsync(int idEvento)
        {
            return await _context.Recordatorios
                .Where(r => r.IdEvento == idEvento && r.Activo)
                .OrderBy(r => r.FechaRecordatorio)
                .ToListAsync();
        }

        /// <summary>
        /// Elimina un recordatorio
        /// </summary>
        public async Task<bool> DeleteRecordatorioAsync(int idRecordatorio)
        {
            try
            {
                var recordatorio = await _context.Recordatorios
                    .FirstOrDefaultAsync(r => r.IdRecordatorio == idRecordatorio);

                if (recordatorio == null)
                    return false;

                recordatorio.Activo = false;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        #endregion

        #region Categorías y Estados

        /// <summary>
        /// Obtiene todas las categorías activas
        /// </summary>
        public async Task<List<Categoria>> GetCategoriasAsync()
        {
            return await _context.Categorias
                .Where(c => c.Activo)
                .OrderBy(c => c.NombreCategoria)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene todos los estados activos
        /// </summary>
        public async Task<List<EstadoEvento>> GetEstadosEventoAsync()
        {
            return await _context.EstadosEvento
                .Where(e => e.Activo)
                .OrderBy(e => e.NombreEstado)
                .ToListAsync();
        }

        #endregion

        #region Estadísticas

        /// <summary>
        /// Cuenta el total de eventos de un usuario
        /// </summary>
        public async Task<int> GetTotalEventosAsync(int idUsuario)
        {
            return await _context.Eventos
                .CountAsync(e => e.IdUsuario == idUsuario && e.Activo);
        }

        /// <summary>
        /// Cuenta los eventos pendientes de un usuario
        /// </summary>
        public async Task<int> GetEventosPendientesAsync(int idUsuario)
        {
            return await _context.Eventos
                .CountAsync(e => e.IdUsuario == idUsuario && e.IdEstado == 1 && e.Activo);
        }

        /// <summary>
        /// Cuenta los eventos completados de un usuario
        /// </summary>
        public async Task<int> GetEventosCompletadosAsync(int idUsuario)
        {
            return await _context.Eventos
                .CountAsync(e => e.IdUsuario == idUsuario && e.IdEstado == 2 && e.Activo);
        }

        /// <summary>
        /// Cuenta los recordatorios pendientes de un usuario
        /// </summary>
        public async Task<int> GetRecordatoriosPendientesAsync(int idUsuario)
        {
            return await _context.Recordatorios
                .CountAsync(r => r.Evento!.IdUsuario == idUsuario && !r.Enviado && r.Activo);
        }

        #endregion
    }
}
