using System.Collections.Generic;
using System.Threading.Tasks;
using MAC.Entidad;
using MAC.Persistencia;

namespace MAC.Negocio.Services
{
    public class InstitutoService
    {
        private readonly Repository<Especialidad> _especialidadRepo;
        private readonly Repository<Turno> _turnoRepo;
        private readonly Repository<ModalidadIngreso> _modalidadRepo;
        private readonly Repository<Vacante> _vacanteRepo;
        private readonly Repository<VacantePorModalidad> _vacanteModalidadRepo;
        private readonly Repository<Postulante> _postulanteRepo;

        public InstitutoService(AppDbContext context)
        {
            _especialidadRepo = new Repository<Especialidad>(context);
            _turnoRepo = new Repository<Turno>(context);
            _modalidadRepo = new Repository<ModalidadIngreso>(context);
            _vacanteRepo = new Repository<Vacante>(context);
            _vacanteModalidadRepo = new Repository<VacantePorModalidad>(context);
            _postulanteRepo = new Repository<Postulante>(context);
        }

        public async Task<IEnumerable<Especialidad>> GetEspecialidadesAsync() => await _especialidadRepo.GetAllAsync();
        public async Task<IEnumerable<Turno>> GetTurnosAsync() => await _turnoRepo.GetAllAsync();
        public async Task<IEnumerable<ModalidadIngreso>> GetModalidadesAsync() => await _modalidadRepo.GetAllAsync();
        public async Task<IEnumerable<Vacante>> GetVacantesAsync() => await _vacanteRepo.GetAllAsync();
        public async Task<IEnumerable<VacantePorModalidad>> GetVacantesPorModalidadAsync() => await _vacanteModalidadRepo.GetAllAsync();
        public async Task<IEnumerable<Postulante>> GetPostulantesAsync() => await _postulanteRepo.GetAllAsync();

        public async Task AddPostulanteAsync(Postulante p) => await _postulanteRepo.AddAsync(p);
    }
}
