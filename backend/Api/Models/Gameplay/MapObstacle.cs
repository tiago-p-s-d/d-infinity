using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Models.Gameplay;

/// <summary>
/// Objeto físico posicionado pelo DM no mapa (muro, porta, janela...), descrito como um segmento
/// em pixels da imagem do mapa. Quando <see cref="BlocksVision"/> é true, interrompe a linha de
/// visão dos tokens dos jogadores no fog of war.
/// </summary>
[Table("map_obstacles")]
public class MapObstacle
{
    public static readonly string[] AllowedKinds = ["wall", "door", "window"];

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Column("map_id")]
    public int MapId { get; set; }

    [ForeignKey("MapId")]
    public virtual MapModel? Map { get; set; }

    [Column("kind")]
    [MaxLength(16)]
    public string Kind { get; set; } = "wall";

    [Column("x1")] public double X1 { get; set; }
    [Column("y1")] public double Y1 { get; set; }
    [Column("x2")] public double X2 { get; set; }
    [Column("y2")] public double Y2 { get; set; }

    [Column("blocks_vision")]
    public bool BlocksVision { get; set; } = true;

    [Column("created_by")]
    public int CreatedBy { get; set; }
}
