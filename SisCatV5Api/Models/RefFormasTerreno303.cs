using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefFormasTerreno303
{
    public int Id { get; set; }

    public string Siglas { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<PdDatosTerreno> PdDatosTerrenos { get; set; } = new List<PdDatosTerreno>();

    public virtual ICollection<RefvalFormasTerreno303> RefvalFormasTerreno303s { get; set; } = new List<RefvalFormasTerreno303>();
}
