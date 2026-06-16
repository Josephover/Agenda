using Agenda.Data;
using Agenda.Models;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Services
{
    /// <summary>
    /// Servicio para gestión de contactos personales
    /// </summary>
    public class ContactoService
    {
        private readonly AgendaDbContext _context;

        public ContactoService(AgendaDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todos los contactos activos de un usuario
        /// </summary>
        public async Task<List<Contacto>> GetContactosByUsuarioAsync(int idUsuario)
        {
            return await _context.Contactos
                .Where(c => c.IdUsuario == idUsuario && c.Activo)
                .OrderBy(c => c.NombreCompleto)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene un contacto por su ID
        /// </summary>
        public async Task<Contacto?> GetContactoByIdAsync(int idContacto, int idUsuario)
        {
            return await _context.Contactos
                .FirstOrDefaultAsync(c => c.IdContacto == idContacto && c.IdUsuario == idUsuario && c.Activo);
        }

        /// <summary>
        /// Obtiene los contactos favoritos de un usuario
        /// </summary>
        public async Task<List<Contacto>> GetContactosFavoritosAsync(int idUsuario)
        {
            return await _context.Contactos
                .Where(c => c.IdUsuario == idUsuario && c.Favorito && c.Activo)
                .OrderBy(c => c.NombreCompleto)
                .ToListAsync();
        }

        /// <summary>
        /// Crea un nuevo contacto
        /// </summary>
        public async Task<bool> CreateContactoAsync(Contacto contacto)
        {
            try
            {
                contacto.FechaCreacion = DateTime.Now;
                contacto.Activo = true;

                _context.Contactos.Add(contacto);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Actualiza un contacto existente
        /// </summary>
        public async Task<bool> UpdateContactoAsync(Contacto contacto)
        {
            try
            {
                // Buscar el contacto existente
                var contactoExistente = await _context.Contactos
                    .FirstOrDefaultAsync(c => c.IdContacto == contacto.IdContacto && c.IdUsuario == contacto.IdUsuario && c.Activo);

                if (contactoExistente == null)
                {
                    System.Diagnostics.Debug.WriteLine($"Contacto no encontrado: IdContacto={contacto.IdContacto}, IdUsuario={contacto.IdUsuario}");
                    return false;
                }

                // Actualizar SOLO los campos editables
                contactoExistente.NombreCompleto = contacto.NombreCompleto;
                contactoExistente.Email = contacto.Email;
                contactoExistente.Telefono = contacto.Telefono;
                contactoExistente.TelefonoSecundario = contacto.TelefonoSecundario;
                contactoExistente.Direccion = contacto.Direccion;
                contactoExistente.Empresa = contacto.Empresa;
                contactoExistente.Cargo = contacto.Cargo;
                contactoExistente.FechaNacimiento = contacto.FechaNacimiento;
                contactoExistente.Notas = contacto.Notas;
                contactoExistente.Favorito = contacto.Favorito;
                contactoExistente.FechaModificacion = DateTime.Now;

                // Guardar cambios
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al actualizar contacto: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"InnerException: {ex.InnerException?.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// Elimina un contacto (borrado lógico)
        /// </summary>
        public async Task<bool> DeleteContactoAsync(int idContacto, int idUsuario)
        {
            try
            {
                var contacto = await _context.Contactos
                    .FirstOrDefaultAsync(c => c.IdContacto == idContacto && c.IdUsuario == idUsuario && c.Activo);

                if (contacto == null)
                {
                    System.Diagnostics.Debug.WriteLine($"Contacto no encontrado para eliminar: IdContacto={idContacto}, IdUsuario={idUsuario}");
                    return false;
                }

                // Borrado lógico
                contacto.Activo = false;
                contacto.FechaModificacion = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al eliminar contacto: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"InnerException: {ex.InnerException?.Message}");
                return false;
            }
        }

        /// <summary>
        /// Busca contactos por nombre o email
        /// </summary>
        public async Task<List<Contacto>> SearchContactosAsync(int idUsuario, string searchTerm)
        {
            return await _context.Contactos
                .Where(c => c.IdUsuario == idUsuario && c.Activo &&
                    (c.NombreCompleto.Contains(searchTerm) || 
                     (c.Email != null && c.Email.Contains(searchTerm))))
                .OrderBy(c => c.NombreCompleto)
                .ToListAsync();
        }

        /// <summary>
        /// Cuenta el total de contactos de un usuario
        /// </summary>
        public async Task<int> GetTotalContactosAsync(int idUsuario)
        {
            return await _context.Contactos
                .CountAsync(c => c.IdUsuario == idUsuario && c.Activo);
        }
    }
}
