using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefExencionesPropiedad335
{
    public int Id { get; set; }

    public string Siglas { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? Articulo { get; set; }

    public DateTime? FechaFin { get; set; }

    public int? Porcentaje { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<PdExencionesTributaria> PdExencionesTributaria { get; set; } = new List<PdExencionesTributaria>();
}
