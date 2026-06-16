using Agenda.Data;
using Agenda.Models;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Services
{
    /// <summary>
    /// Servicio para gestión de usuarios (solo para administradores)
    /// </summary>
    public class UsuarioService
    {
        private readonly AgendaDbContext _context;
        private readonly PasswordHashService _passwordHashService;

        public UsuarioService(AgendaDbContext context, PasswordHashService passwordHashService)
        {
            _context = context;
            _passwordHashService = passwordHashService;
        }

        /// <summary>
        /// Obtiene todos los usuarios con sus roles
        /// </summary>
        public async Task<List<Usuario>> GetAllUsuariosAsync()
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .OrderByDescending(u => u.FechaRegistro)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene un usuario por su ID con su rol
        /// </summary>
        public async Task<Usuario?> GetUsuarioByIdAsync(int idUsuario)
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);
        }

        /// <summary>
        /// Obtiene usuarios por rol
        /// </summary>
        public async Task<List<Usuario>> GetUsuariosByRolAsync(int idRol)
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .Where(u => u.IdRol == idRol)
                .OrderBy(u => u.NombreCompleto)
                .ToListAsync();
        }

        /// <summary>
        /// Busca usuarios por nombre o email
        /// </summary>
        public async Task<List<Usuario>> SearchUsuariosAsync(string searchTerm)
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .Where(u => u.NombreCompleto.Contains(searchTerm) || 
                           u.Email.Contains(searchTerm) ||
                           u.Username.Contains(searchTerm))
                .OrderBy(u => u.NombreCompleto)
                .ToListAsync();
        }

        /// <summary>
        /// Activa o desactiva un usuario
        /// </summary>
        public async Task<bool> ToggleUsuarioActivoAsync(int idUsuario)
        {
            try
            {
                var usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

                if (usuario == null)
                    return false;

                usuario.Activo = !usuario.Activo;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Cuenta total de usuarios
        /// </summary>
        public async Task<int> GetTotalUsuariosAsync()
        {
            return await _context.Usuarios.CountAsync();
        }

        /// <summary>
        /// Cuenta usuarios activos
        /// </summary>
        public async Task<int> GetUsuariosActivosAsync()
        {
            return await _context.Usuarios.CountAsync(u => u.Activo);
        }

        /// <summary>
        /// Cuenta usuarios por rol
        /// </summary>
        public async Task<Dictionary<string, int>> GetUsuariosPorRolAsync()
        {
            var resultado = await _context.Usuarios
                .Include(u => u.Rol)
                .GroupBy(u => u.Rol!.NombreRol)
                .Select(g => new { Rol = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Rol!, x => x.Count);

            return resultado;
        }

        /// <summary>
        /// Obtiene los últimos usuarios registrados
        /// </summary>
        public async Task<List<Usuario>> GetUltimosUsuariosAsync(int cantidad = 5)
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .OrderByDescending(u => u.FechaRegistro)
                .Take(cantidad)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene estadísticas de actividad de un usuario
        /// </summary>
        public async Task<Dictionary<string, int>> GetEstadisticasUsuarioAsync(int idUsuario)
        {
            var stats = new Dictionary<string, int>();

            stats["TotalContactos"] = await _context.Contactos
                .CountAsync(c => c.IdUsuario == idUsuario && c.Activo);

            stats["TotalEventos"] = await _context.Eventos
                .CountAsync(e => e.IdUsuario == idUsuario && e.Activo);

            stats["EventosPendientes"] = await _context.Eventos
                .CountAsync(e => e.IdUsuario == idUsuario && e.IdEstado == 1 && e.Activo);

            return stats;
        }

        /// <summary>
        /// Obtiene todos los roles disponibles
        /// </summary>
        public async Task<List<Rol>> GetRolesAsync()
        {
            return await _context.Roles
                .Where(r => r.Activo)
                .OrderBy(r => r.NombreRol)
                .ToListAsync();
        }

        /// <summary>
        /// Actualiza los datos de un usuario
        /// </summary>
        public async Task<bool> UpdateUsuarioAsync(int idUsuario, string nombreCompleto, string email, string username, string? telefono, int idRol, bool activo, string? nuevaPassword = null)
        {
            try
            {
                var usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

                if (usuario == null)
                    return false;

                // Verificar que el email no esté en uso por otro usuario
                var emailExiste = await _context.Usuarios
                    .AnyAsync(u => u.Email == email && u.IdUsuario != idUsuario);

                if (emailExiste)
                    return false;

                // Verificar que el username no esté en uso por otro usuario
                var usernameExiste = await _context.Usuarios
                    .AnyAsync(u => u.Username == username && u.IdUsuario != idUsuario);

                if (usernameExiste)
                    return false;

                // Actualizar campos
                usuario.NombreCompleto = nombreCompleto;
                usuario.Email = email;
                usuario.Username = username;
                usuario.Telefono = telefono;
                usuario.IdRol = idRol;
                usuario.Activo = activo;

                // Actualizar contraseña solo si se proporcionó una nueva
                if (!string.IsNullOrEmpty(nuevaPassword))
                {
                    usuario.PasswordHash = _passwordHashService.HashPassword(nuevaPassword); // HASH con PBKDF2
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al actualizar usuario: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Elimina un usuario (borrado lógico)
        /// </summary>
        public async Task<bool> DeleteUsuarioAsync(int idUsuario)
        {
            try
            {
                var usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

                if (usuario == null)
                    return false;

                // Verificar que no sea el último administrador
                if (usuario.IdRol == 1) // Rol Administrador
                {
                    var totalAdmins = await _context.Usuarios
                        .CountAsync(u => u.IdRol == 1 && u.Activo);

                    if (totalAdmins <= 1)
                    {
                        // No se puede eliminar el último administrador
                        System.Diagnostics.Debug.WriteLine("No se puede eliminar el último administrador");
                        return false;
                    }
                }

                // Borrado lógico
                usuario.Activo = false;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al eliminar usuario: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Verifica si un email ya está en uso por otro usuario
        /// </summary>
        public async Task<bool> EmailExisteAsync(string email, int? excludeUserId = null)
        {
            if (excludeUserId.HasValue)
            {
                return await _context.Usuarios
                    .AnyAsync(u => u.Email == email && u.IdUsuario != excludeUserId.Value);
            }
            return await _context.Usuarios.AnyAsync(u => u.Email == email);
        }

        /// <summary>
        /// Verifica si un username ya está en uso por otro usuario
        /// </summary>
        public async Task<bool> UsernameExisteAsync(string username, int? excludeUserId = null)
        {
            if (excludeUserId.HasValue)
            {
                return await _context.Usuarios
                    .AnyAsync(u => u.Username == username && u.IdUsuario != excludeUserId.Value);
            }
            return await _context.Usuarios.AnyAsync(u => u.Username == username);
        }
    }
}
