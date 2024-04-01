using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefEstructuraParedes318
{
    public int Id { get; set; }

    public string Siglas { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual ICollection<EdEdificacione> EdEdificacioneRefEstructuraParedExt318Navigations { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<EdEdificacione> EdEdificacioneRefEstructuraParedInt318Navigations { get; set; } = new List<EdEdificacione>();

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<RefvalEstructuraParedes318> RefvalEstructuraParedes318s { get; set; } = new List<RefvalEstructuraParedes318>();
}
