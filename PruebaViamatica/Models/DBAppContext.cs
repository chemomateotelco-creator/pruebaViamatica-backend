using Microsoft.EntityFrameworkCore;
using PruebaViamatica.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.Models
{
    public class DBAppContext:DbContext
    {
        public DBAppContext(DbContextOptions<DBAppContext> opciones) : base(opciones)
        {

        }

        public DbSet<Persona> Personas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Rol> Roles { get; set; }

        public DbSet<Opcion> Opciones { get; set; }

        public DbSet<RolUsuario> RolesUsuarios { get; set; }

        public DbSet<RolOpcion> RolesOpciones { get; set; }

        public DbSet<Session> Sesiones { get; set; }

        public DbSet<SesionDTO> sesionesdto { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RolUsuario>().HasKey(x => new { x.IdRol, x.IdUsuario });
            modelBuilder.Entity<RolOpcion>().HasKey(x => new { x.IdRol, x.IdOpcion });

            modelBuilder.Entity<RolOpcion>()
            .HasOne(ro => ro.Rol)
            .WithMany(r => r.RolesOpciones)
            .HasForeignKey(ro => ro.IdRol);

            modelBuilder.Entity<RolOpcion>()
            .HasOne(ro => ro.Opcion)
            .WithMany(o => o.RolesOpciones)
            .HasForeignKey(ro => ro.IdOpcion);

            modelBuilder.Entity<RolUsuario>()
            .HasOne(ro => ro.Rol)
            .WithMany(u => u.RolesUsuarios)
            .HasForeignKey(ro => ro.IdRol);


            modelBuilder.Entity<RolUsuario>()
            .HasOne(ro => ro.Usuario)
            .WithMany(p => p.RolesUsuarios)
            .HasForeignKey(ro => ro.IdUsuario);

            modelBuilder.Entity<SesionDTO>().HasNoKey();

        }


    }
}
