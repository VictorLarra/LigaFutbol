using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace futbol_api.Models;

[Table("teams")]
public class team
{   
     [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int id { get; set; }

    public string nombre { get; set; } = null!;

    public string? ciudad { get; set; }
    public string? estadio { get; set; }
    public int? anio_fundacion { get; set; }

    public List<player> Players { get; set; } = new();

}
