using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class PdReplStatement
{
    public int Id { get; set; }

    public string? IdSesion { get; set; }

    public int? IdPropiedad { get; set; }

    public string? Sqlreplicado { get; set; }

    public DateTime? Fecha { get; set; }
}
