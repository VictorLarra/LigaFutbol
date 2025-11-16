using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace futbol_api.Models;

[Table("matches")]
public class match
{
    [Key]
    public int id { get; set; }

    [Column("fecha", TypeName = "timestamp without time zone")]
    public DateTime fecha { get; set; }

    [Column("id_equipo_local")]
    public int id_equipo_local { get; set; }

    [Column("id_equipo_visitante")]
    public int id_equipo_visitante { get; set; }

    [Column("goles_local")]
    public int goles_local { get; set; }

    [Column("goles_visitante")]
    public int goles_visitante { get; set; }

    
    public team? EquipoLocal { get; set; }
    public team? EquipoVisitante { get; set; }
}
