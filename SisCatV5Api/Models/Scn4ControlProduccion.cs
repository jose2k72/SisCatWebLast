using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class Scn4ControlProduccion
{
    public int Id { get; set; }

    public int? IdOperador { get; set; }

    public int? IdPropiedad { get; set; }

    public int? IdEdificacion { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Accion { get; set; }
}
