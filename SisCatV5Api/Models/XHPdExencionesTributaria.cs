using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHPdExencionesTributaria
{
    public int AId { get; set; }

    public int? Id { get; set; }

    public int? IdPropiedad { get; set; }

    public int? RefBeneficio { get; set; }

    public string? Resolucion { get; set; }

    public DateTime? FechaFinBeneficio { get; set; }

    public int? PorcientoBeneficio { get; set; }

    public byte? Aplicar { get; set; }

    public int? CausaNoAplicacion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }
}
