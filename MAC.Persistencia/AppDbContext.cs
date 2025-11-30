using Microsoft.EntityFrameworkCore;
using MAC.Entidad;

namespace MAC.Persistencia
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Especialidad> Especialidades { get; set; }
        public DbSet<Turno> Turnos { get; set; }
        public DbSet<ModalidadIngreso> ModalidadesIngreso { get; set; }
        public DbSet<Vacante> Vacantes { get; set; }
        public DbSet<VacantePorModalidad> VacantesPorModalidad { get; set; }
        public DbSet<Postulante> Postulantes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships and seed sample data
            modelBuilder.Entity<Especialidad>(eb =>
            {
                eb.HasKey(e => e.Id);
                eb.Property(e => e.Nombre).IsRequired();
            });

            modelBuilder.Entity<Turno>(tb =>
            {
                tb.HasKey(t => t.Id);
                tb.Property(t => t.Nombre).IsRequired();
            });

            modelBuilder.Entity<ModalidadIngreso>(mb =>
            {
                mb.HasKey(m => m.Id);
                mb.Property(m => m.Nombre).IsRequired();
            });

            modelBuilder.Entity<Vacante>(vb =>
            {
                vb.HasKey(v => v.Id);
            });

            modelBuilder.Entity<VacantePorModalidad>(vmb =>
            {
                vmb.HasKey(v => v.Id);
            });

            modelBuilder.Entity<Postulante>(pb =>
            {
                pb.HasKey(p => p.Id);
            });

            // Seed minimal data
            modelBuilder.Entity<Especialidad>().HasData(
                new Especialidad { Id = 1, Nombre = "Desarrollo de Sistemas de Información", Descripcion = "Carrera orientada al desarrollo de software" },
                new Especialidad { Id = 2, Nombre = "Enfermería Técnica", Descripcion = "Carrera orientada al cuidado de la salud" },
                new Especialidad { Id = 3, Nombre = "Industria de Alimentos y Bebidas", Descripcion = "Carrera orientada a procesos alimentarios" }
            );

            modelBuilder.Entity<Turno>().HasData(
                new Turno { Id = 1, Nombre = "Diurno", Horario = "08:00 - 14:00" },
                new Turno { Id = 2, Nombre = "Vespertino", Horario = "15:00 - 21:00" }
            );

            modelBuilder.Entity<ModalidadIngreso>().HasData(
                new ModalidadIngreso { Id = 1, Nombre = "Examen", Descripcion = "Ingreso por examen de admisión" },
                new ModalidadIngreso { Id = 2, Nombre = "Merito", Descripcion = "Ingreso por méritos" }
            );

            modelBuilder.Entity<Vacante>().HasData(
                new Vacante { Id = 1, EspecialidadId = 1, TurnoId = 1, Total = 60 },
                new Vacante { Id = 2, EspecialidadId = 2, TurnoId = 1, Total = 40 },
                new Vacante { Id = 3, EspecialidadId = 3, TurnoId = 2, Total = 50 }
            );

            modelBuilder.Entity<VacantePorModalidad>().HasData(
                new VacantePorModalidad { Id = 1, VacanteId = 1, ModalidadIngresoId = 1, Cantidad = 40 },
                new VacantePorModalidad { Id = 2, VacanteId = 1, ModalidadIngresoId = 2, Cantidad = 20 },
                new VacantePorModalidad { Id = 3, VacanteId = 2, ModalidadIngresoId = 1, Cantidad = 30 },
                new VacantePorModalidad { Id = 4, VacanteId = 2, ModalidadIngresoId = 2, Cantidad = 10 },
                new VacantePorModalidad { Id = 5, VacanteId = 3, ModalidadIngresoId = 1, Cantidad = 35 },
                new VacantePorModalidad { Id = 6, VacanteId = 3, ModalidadIngresoId = 2, Cantidad = 15 }
            );
        }
    }
}
