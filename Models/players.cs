using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace futbol_api.Models;

[Table("players")]
public class player
{
    [Key]
    public int id { get; set; }

    [Required]
    [Column("nombre")]
    public string nombre { get; set; }

    [Column("posicion")]
    public string posicion { get; set; }

    [Column("edad")]
    public int edad { get; set; }

    [Column("id_equipo")]
    public int? id_equipo { get; set; }
    
    [NotMapped]
    public team? Equipo { get; set; } //esto es para la relacion con team
}
