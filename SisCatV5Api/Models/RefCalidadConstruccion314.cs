using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefCalidadConstruccion314
{
    public int Id { get; set; }

    public string Siglas { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual ICollection<EdEdificacione> EdEdificacioneRefAcabadoExteriorCalidadNavigations { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<EdEdificacione> EdEdificacioneRefAcabadoInteriorCalidadNavigations { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<EdEdificacione> EdEdificacioneRefAcabadoPisosCalidad314Navigations { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<EdEdificacione> EdEdificacioneRefCieloRasoCalidad314Navigations { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<EdEdificacione> EdEdificacioneRefCubiertaTechoCalidad314Navigations { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<EdEdificacione> EdEdificacioneRefEntrePisosCalidad314Navigations { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<EdEdificacione> EdEdificacioneRefEstructuraParedExtCalidadNavigations { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<EdEdificacione> EdEdificacioneRefEstructuraParedIntCalidadNavigations { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<EdEdificacione> EdEdificacioneRefEstructuraTechoCalidadNavigations { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<EdEdificacione> EdEdificacioneRefParedesExterioresCalidadNavigations { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<EdEdificacione> EdEdificacioneRefParedesInterioresCalidadNavigations { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<EdMejora> EdMejoras { get; set; } = new List<EdMejora>();

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<PdMejora> PdMejoras { get; set; } = new List<PdMejora>();

    public virtual ICollection<RefvalCalidadConstruccion314> RefvalCalidadConstruccion314s { get; set; } = new List<RefvalCalidadConstruccion314>();
}
