using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VrEdificacione
{
    public int IdEdificacion { get; set; }

    public int? IdPropiedad { get; set; }

    public string? CodigoSisCat { get; set; }

    public string? Nombre { get; set; }

    public int? AnnoConstruccion { get; set; }

    public int? AnnoRemodelacion { get; set; }

    public int? PorcientoRemodelacion309 { get; set; }

    public int? RefGrupoValorEdifUniforme { get; set; }

    public double? CbuedifDirecto { get; set; }

    public int? RefEstadoConservacion310 { get; set; }

    public string? Sigestado { get; set; }

    public string? Operadores { get; set; }

    public int? RefDestino326 { get; set; }

    public string? Sigdestino { get; set; }

    public int? RefAltura312 { get; set; }

    public string? Sigaltura { get; set; }

    public int? CantHabitaciones { get; set; }

    public int? CantBannos { get; set; }

    public int? CantAseos { get; set; }

    public int? RefCieloRaso313 { get; set; }

    public string? Sigcieloraso { get; set; }

    public int? RefCieloRasoCalidad314 { get; set; }

    public string? Sigcalidadcieloraso { get; set; }

    public int? RefInstalacionElectrica315 { get; set; }

    public string? Siginstelec { get; set; }

    public int? RefParedesExteriores316 { get; set; }

    public string? Sigparext { get; set; }

    public int? RefParedesExterioresCalidad { get; set; }

    public string? Sigparextcalidad { get; set; }

    public int? RefParedesInteriores317 { get; set; }

    public string? Sigparint { get; set; }

    public int? RefParedesInterioresCalidad { get; set; }

    public string? Sigparintcalidad { get; set; }

    public int? RefAcabadoExterior318 { get; set; }

    public string? Sigacabext { get; set; }

    public int? RefAcabadoExteriorCalidad { get; set; }

    public string? Sigacabextcalidad { get; set; }

    public int? RefAcabadoInterior318 { get; set; }

    public string? Sigacabint { get; set; }

    public int? RefAcabadoInteriorCalidad { get; set; }

    public string? Sigacabintcalidad { get; set; }

    public int? RefEstructuraTecho319 { get; set; }

    public string? Sigestrtecho { get; set; }

    public int? RefEstructuraTechoCalidad { get; set; }

    public string? Sigestrtechocalidad { get; set; }

    public int? RefAcabadoPisos320 { get; set; }

    public string? Sigacabpiso { get; set; }

    public int? RefAcabadoPisosCalidad314 { get; set; }

    public string? Sigacabpisoscalidad { get; set; }

    public int? RefCubiertaTecho321 { get; set; }

    public string? Sigcubierta { get; set; }

    public int? RefCubiertaTechoCalidad314 { get; set; }

    public string? Sigcubiertacalidad { get; set; }

    public int? RefEntrepisos322 { get; set; }

    public string? Sigfentrepisos { get; set; }

    public int? RefEntrePisosCalidad314 { get; set; }

    public string? Sigentrepcalidad { get; set; }

    public int? RefPuertas323 { get; set; }

    public string? Sigpuertas { get; set; }

    public int? RefVentanas323 { get; set; }

    public string? Sigventanas { get; set; }

    public int? RefArtefactosSaniatrios324 { get; set; }

    public string? Sigartefsanit { get; set; }

    public int? RefArtefactosElectricos325 { get; set; }

    public string? Sigartefelectr { get; set; }

    public int? RefInstalHidrosanitaria326 { get; set; }

    public string? Siginstalsanit { get; set; }

    public int? RefEstructuraParedInt318 { get; set; }

    public string? Sigestrparedint { get; set; }

    public int? RefEstructuraParedExt318 { get; set; }

    public string? Sigestrparedext { get; set; }

    public bool? AccesoAgua { get; set; }

    public bool? AccesoAlcantarillado { get; set; }

    public bool? AccesoElectricidad { get; set; }

    public bool? AccesoTelefono { get; set; }

    public bool? AccesoCableTv { get; set; }

    public double? SuperficieConstruida { get; set; }

    public string? Observaciones { get; set; }

    public int? LtnId { get; set; }

    public int? IdDelineador { get; set; }

    public DateTime? FechaDelineacion { get; set; }

    public int? IdValuador { get; set; }

    public DateTime? FechaValuacion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public int? IdOperadorGrafico { get; set; }

    public DateTime? FechaGrafico { get; set; }

    public bool? EsMejora { get; set; }

    public bool? EsResidencial { get; set; }

    public bool? EsComercial { get; set; }

    public double? SuperficieComun { get; set; }

    public int? Tipologia { get; set; }

    public double? ValorBruto { get; set; }

    public double? ValorNeto { get; set; }
}
