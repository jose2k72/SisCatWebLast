using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefMejorasVias13
{
    public int Id { get; set; }

    public string Siglas { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<RefvalMejorasVias13> RefvalMejorasVias13s { get; set; } = new List<RefvalMejorasVias13>();
}
