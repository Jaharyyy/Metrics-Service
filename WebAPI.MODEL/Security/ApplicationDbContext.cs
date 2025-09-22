using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL.Security
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        //Configuración de los DbSet a partir de los modelos de datos
        public DbSet<USERS> Usuarios { get; set; }
        public DbSet<ROLE> Roles { get; set; }
        public DbSet<USER_ROLE> UserRoles   { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        //Creación del modelo a partir de las tablas de la BD
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<USERS>(entity =>
            {
                entity.HasKey(e => e.Id_Usuario);
            });

            modelBuilder.Entity<ROLE>(entity =>
            {
                entity.HasKey(e => e.Id_Rol);
            });

            modelBuilder.Entity<USER_ROLE>(entity =>
            {
                entity.HasKey(e => new { e.Id_Usuario, e.Id_Rol });

                entity.HasOne(e => e.User)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(e => e.Id_Usuario);

                entity.HasOne(e => e.Role)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(e => e.Id_Rol);
            });
        }
    }
}
