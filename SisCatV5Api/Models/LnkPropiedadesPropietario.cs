using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class LnkPropiedadesPropietario
{
    public int Id { get; set; }

    public int? IdPropiedad { get; set; }

    public Guid? IdPropietario { get; set; }

    public double? PorcentajeParticipacion { get; set; }

    public bool? Principal { get; set; }

    public string? Nap { get; set; }

    public string? Finca { get; set; }

    public string? Tomo { get; set; }

    public string? Folio { get; set; }

    public string? Asiento { get; set; }

    public DateTime? FechaInscripciOn { get; set; }

    public DateTime? Fechadquisicion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual PdPropiedade? IdPropiedadNavigation { get; set; }
}
