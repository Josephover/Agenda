using Microsoft.EntityFrameworkCore;
using Agenda.Models;

namespace Agenda.Data
{
    /// <summary>
    /// Contexto de base de datos para la aplicación Agenda Personal
    /// Maneja todas las operaciones con la base de datos SQL Server
    /// </summary>
    public class AgendaDbContext : DbContext
    {
        public AgendaDbContext(DbContextOptions<AgendaDbContext> options) : base(options)
        {
        }

        // DbSets - Representan las tablas en la base de datos
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<EstadoEvento> EstadosEvento { get; set; }
        public DbSet<Contacto> Contactos { get; set; }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Recordatorio> Recordatorios { get; set; }
        public DbSet<EventoContacto> EventosContactos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de Rol
            modelBuilder.Entity<Rol>(entity =>
            {
                entity.HasKey(e => e.IdRol);
                entity.HasIndex(e => e.NombreRol).IsUnique();
                entity.Property(e => e.FechaCreacion).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Activo).HasDefaultValue(true);
            });

            // Configuración de Usuario
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(e => e.IdUsuario);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Username).IsUnique();
                entity.Property(e => e.FechaRegistro).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Activo).HasDefaultValue(true);

                // Relación con Rol
                entity.HasOne(e => e.Rol)
                    .WithMany(r => r.Usuarios)
                    .HasForeignKey(e => e.IdRol)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de Categoria
            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.HasKey(e => e.IdCategoria);
                entity.HasIndex(e => e.NombreCategoria).IsUnique();
                entity.Property(e => e.ColorHex).HasDefaultValue("#007bff");
                entity.Property(e => e.Activo).HasDefaultValue(true);
            });

            // Configuración de EstadoEvento
            modelBuilder.Entity<EstadoEvento>(entity =>
            {
                entity.HasKey(e => e.IdEstado);
                entity.HasIndex(e => e.NombreEstado).IsUnique();
                entity.Property(e => e.ColorHex).HasDefaultValue("#6c757d");
                entity.Property(e => e.Activo).HasDefaultValue(true);
            });

            // Configuración de Contacto
            modelBuilder.Entity<Contacto>(entity =>
            {
                entity.HasKey(e => e.IdContacto);
                entity.HasIndex(e => e.IdUsuario);
                entity.Property(e => e.FechaCreacion).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Favorito).HasDefaultValue(false);
                entity.Property(e => e.Activo).HasDefaultValue(true);

                // Relación con Usuario
                entity.HasOne(e => e.Usuario)
                    .WithMany(u => u.Contactos)
                    .HasForeignKey(e => e.IdUsuario)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuración de Evento
            modelBuilder.Entity<Evento>(entity =>
            {
                entity.HasKey(e => e.IdEvento);
                entity.HasIndex(e => e.IdUsuario);
                entity.HasIndex(e => e.FechaInicio);
                entity.Property(e => e.FechaCreacion).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.TodoElDia).HasDefaultValue(false);
                entity.Property(e => e.Prioridad).HasDefaultValue("Media");
                entity.Property(e => e.Activo).HasDefaultValue(true);

                // Relación con Usuario
                entity.HasOne(e => e.Usuario)
                    .WithMany(u => u.Eventos)
                    .HasForeignKey(e => e.IdUsuario)
                    .OnDelete(DeleteBehavior.Cascade);

                // Relación con Categoria
                entity.HasOne(e => e.Categoria)
                    .WithMany(c => c.Eventos)
                    .HasForeignKey(e => e.IdCategoria)
                    .OnDelete(DeleteBehavior.Restrict);

                // Relación con EstadoEvento
                entity.HasOne(e => e.Estado)
                    .WithMany(es => es.Eventos)
                    .HasForeignKey(e => e.IdEstado)
                    .OnDelete(DeleteBehavior.Restrict);

                // Constraint: FechaFin debe ser mayor o igual a FechaInicio
                entity.HasCheckConstraint("CHK_FechaEvento", "[FechaFin] >= [FechaInicio]");
            });

            // Configuración de Recordatorio
            modelBuilder.Entity<Recordatorio>(entity =>
            {
                entity.HasKey(e => e.IdRecordatorio);
                entity.HasIndex(e => e.IdEvento);
                entity.HasIndex(e => e.FechaRecordatorio);
                entity.Property(e => e.TipoNotificacion).HasDefaultValue("Sistema");
                entity.Property(e => e.Enviado).HasDefaultValue(false);
                entity.Property(e => e.Activo).HasDefaultValue(true);

                // Relación con Evento (Delete Cascade)
                entity.HasOne(e => e.Evento)
                    .WithMany(ev => ev.Recordatorios)
                    .HasForeignKey(e => e.IdEvento)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuración de EventoContacto (Relación Muchos a Muchos)
            modelBuilder.Entity<EventoContacto>(entity =>
            {
                entity.HasKey(e => e.IdEventoContacto);
                entity.HasIndex(e => new { e.IdEvento, e.IdContacto }).IsUnique();
                entity.Property(e => e.FechaAsociacion).HasDefaultValueSql("GETDATE()");

                // Relación con Evento
                entity.HasOne(ec => ec.Evento)
                    .WithMany(e => e.EventosContactos)
                    .HasForeignKey(ec => ec.IdEvento)
                    .OnDelete(DeleteBehavior.Cascade);

                // Relación con Contacto
                entity.HasOne(ec => ec.Contacto)
                    .WithMany(c => c.EventosContactos)
                    .HasForeignKey(ec => ec.IdContacto)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
