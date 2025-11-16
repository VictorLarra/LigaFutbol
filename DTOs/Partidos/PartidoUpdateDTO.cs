namespace LigaDB.DTOs.Partidos
{
    public class PartidoUpdateDTO
    {
        public int IdPartido { get; set; }
        public int IdEquipoLocal { get; set; }
        public int IdEquipoVisitante { get; set; }
        public DateTime Fecha { get; set; }
        public int GolesLocal { get; set; }
        public int GolesVisitante { get; set; }
    }
}
