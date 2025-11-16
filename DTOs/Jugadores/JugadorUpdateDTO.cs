namespace LigaDB.DTOs.Jugadores
{
    public class JugadorUpdateDTO
    {
        public int IdJugador { get; set; }
        public string nombre { get; set; }
        public int edad { get; set; }
        public string posicion { get; set; }
        public int IdEquipo { get; set; }
    }
}
