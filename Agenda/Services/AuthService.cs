using Agenda.Data;
using Agenda.Models;
using Agenda.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Services
{
    /// <summary>
    /// Servicio para manejo de autenticación y registro de usuarios
    /// </summary>
    public class AuthService
    {
        private readonly AgendaDbContext _context;
        private readonly PasswordHashService _passwordHashService;

        public AuthService(AgendaDbContext context, PasswordHashService passwordHashService)
        {
            _context = context;
            _passwordHashService = passwordHashService;
        }

        /// <summary>
        /// Valida las credenciales del usuario y retorna el usuario si son correctas
        /// </summary>
        public async Task<Usuario?> LoginAsync(string username, string password)
        {
            try
            {
                var usuario = await _context.Usuarios
                    .Include(u => u.Rol)
                    .FirstOrDefaultAsync(u => u.Username == username && u.Activo);

                if (usuario != null)
                {
                    // Verificar contraseña usando el servicio de hash
                    bool passwordValida = _passwordHashService.VerifyPassword(password, usuario.PasswordHash);

                    if (passwordValida)
                    {
                        // Si la contraseña está en texto plano, actualizarla a hash
                        if (!_passwordHashService.IsHashedPassword(usuario.PasswordHash))
                        {
                            usuario.PasswordHash = _passwordHashService.HashPassword(password);
                            await _context.SaveChangesAsync();
                        }

                        // Actualizar último acceso
                        usuario.UltimoAcceso = DateTime.Now;
                        await _context.SaveChangesAsync();
                        return usuario;
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en login: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Registra un nuevo usuario en el sistema
        /// </summary>
        public async Task<bool> RegisterAsync(RegisterViewModel model)
        {
            try
            {
                // Verificar si el username o email ya existen
                var existeUsuario = await _context.Usuarios
                    .AnyAsync(u => u.Username == model.Username || u.Email == model.Email);

                if (existeUsuario)
                {
                    return false;
                }

                // Crear nuevo usuario con rol de Usuario (IdRol = 2)
                var nuevoUsuario = new Usuario
                {
                    NombreCompleto = model.NombreCompleto,
                    Email = model.Email,
                    Username = model.Username,
                    PasswordHash = _passwordHashService.HashPassword(model.Password), // HASH con PBKDF2
                    Telefono = model.Telefono,
                    IdRol = 2, // Rol Usuario por defecto
                    FechaRegistro = DateTime.Now,
                    Activo = true
                };

                _context.Usuarios.Add(nuevoUsuario);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en registro: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Obtiene un usuario por su ID
        /// </summary>
        public async Task<Usuario?> GetUsuarioByIdAsync(int idUsuario)
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario && u.Activo);
        }

        /// <summary>
        /// Verifica si un username ya existe
        /// </summary>
        public async Task<bool> UsernameExistsAsync(string username)
        {
            return await _context.Usuarios.AnyAsync(u => u.Username == username);
        }

        /// <summary>
        /// Verifica si un email ya existe
        /// </summary>
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Usuarios.AnyAsync(u => u.Email == email);
        }
    }
}
