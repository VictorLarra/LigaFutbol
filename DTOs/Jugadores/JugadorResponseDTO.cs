namespace LigaDB.DTOs.Jugadores
{
    public class JugadorResponseDTO
    {
        public int IdJugador { get; set; }
        public string nombre { get; set; }
        public int edad { get; set; }
        public string posicion { get; set; }

        public int idEquipo { get; set; }
        public string nombreEquipo { get; set; }
    }
}
