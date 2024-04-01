using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHMzUsosPermitido
{
    public int AId { get; set; }

    public int? Id { get; set; }

    public int IdManzana { get; set; }

    public int RefUsoPermitido { get; set; }

    public int Porciento { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public string? Action { get; set; }

    public string? Operator { get; set; }

    public DateTime? Actiondate { get; set; }
}
