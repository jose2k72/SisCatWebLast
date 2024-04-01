using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefTipoValoracion00
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public string? DllAsociada { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<PdDatosTerreno> PdDatosTerrenos { get; set; } = new List<PdDatosTerreno>();

    public virtual ICollection<VcalcIbi> VcalcIbis { get; set; } = new List<VcalcIbi>();

    public virtual ICollection<VcalcPropiedade> VcalcPropiedades { get; set; } = new List<VcalcPropiedade>();
}
