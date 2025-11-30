namespace MAC.Entidad
{
    public class Postulante
    {
        public int Id { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Dni { get; set; }
        public int EspecialidadId { get; set; }
        public int TurnoId { get; set; }
        public int ModalidadIngresoId { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
    }
}
