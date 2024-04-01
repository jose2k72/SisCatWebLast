using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefPuertasVentanas324
{
    public int Id { get; set; }

    public string Siglas { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual ICollection<EdEdificacione> EdEdificacioneRefPuertas323Navigations { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<EdEdificacione> EdEdificacioneRefVentanas323Navigations { get; set; } = new List<EdEdificacione>();

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<RefvalPuertasVentanas324> RefvalPuertasVentanas324s { get; set; } = new List<RefvalPuertasVentanas324>();
}
