namespace LigaDB.DTOs.Partidos
{
    public class PartidoResponseDTO
    {
        public int IdPartido { get; set; }
        public DateTime Fecha { get; set; }

        public int IdEquipoLocal { get; set; }
        public string NombreEquipoLocal { get; set; }

        public int IdEquipoVisitante { get; set; }
        public string NombreEquipoVisitante { get; set; }

        public int GolesLocal { get; set; }
        public int GolesVisitante { get; set; }
    }
}
