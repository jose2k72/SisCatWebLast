using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class PdBienesComune
{
    public int Id { get; set; }

    public int IdPropiedad { get; set; }

    public string? CodigoBcc { get; set; }

    public double? SuperficieCartografica { get; set; }

    public double? SuperficieEdificada { get; set; }

    public int? RefFactorDistribucion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual ICollection<EdEdificacione> EdEdificaciones { get; set; } = new List<EdEdificacione>();

    public virtual PdPropiedade IdPropiedadNavigation { get; set; } = null!;

    public virtual ICollection<LnkPhBcc> LnkPhBccs { get; set; } = new List<LnkPhBcc>();

    public virtual ICollection<PdMaquinaria> PdMaquinaria { get; set; } = new List<PdMaquinaria>();

    public virtual ICollection<PdMejora> PdMejoras { get; set; } = new List<PdMejora>();
}
