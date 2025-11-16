namespace LigaDB.DTOs.Jugadores
{
    public class JugadorCreateDTO
    {
        public string nombre { get; set; }
        public int edad { get; set; }
        public string posicion { get; set; }
        public int IdEquipo { get; set; }
    }
}
