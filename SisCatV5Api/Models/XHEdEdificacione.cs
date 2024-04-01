using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHEdEdificacione
{
    public int AId { get; set; }

    public int? Id { get; set; }

    public string? CodigoSisCat { get; set; }

    public int? AnnoFiscal { get; set; }

    public string? Nombre { get; set; }

    public int? IdPropiedad { get; set; }

    public int? IdEdificacionMatriz { get; set; }

    public int? IdBcc { get; set; }

    public int? LtnId { get; set; }

    public double? SuperficieConstruida { get; set; }

    public int? AnnoConstruccion { get; set; }

    public int? AnnoRemodelacion { get; set; }

    public int? PorcientoRemodelacion309 { get; set; }

    public int? RefEstadoConservacion310 { get; set; }

    public int? RefDestino326 { get; set; }

    public int? RefAltura312 { get; set; }

    public int? RefDeseabilidad343 { get; set; }

    public int? RefUsoPredominante346 { get; set; }

    public int? RefArquitectura311 { get; set; }

    public int? CantHabitaciones { get; set; }

    public int? CantBannos { get; set; }

    public int? CantAseos { get; set; }

    public int? RefCieloRaso313 { get; set; }

    public int? RefCieloRasoCalidad314 { get; set; }

    public int? RefInstalacionElectrica315 { get; set; }

    public int? RefParedesExteriores316 { get; set; }

    public int? RefParedesExterioresCalidad { get; set; }

    public int? RefParedesInteriores317 { get; set; }

    public int? RefParedesInterioresCalidad { get; set; }

    public int? RefAcabadoExterior318 { get; set; }

    public int? RefAcabadoExteriorCalidad { get; set; }

    public int? RefAcabadoInterior318 { get; set; }

    public int? RefAcabadoInteriorCalidad { get; set; }

    public int? RefCubiertaTecho321 { get; set; }

    public int? RefCubiertaTechoCalidad314 { get; set; }

    public int? RefEstructuraTecho319 { get; set; }

    public int? RefEstructuraTechoCalidad { get; set; }

    public int? RefAcabadoPisos320 { get; set; }

    public int? RefAcabadoPisosCalidad314 { get; set; }

    public int? RefEntrepisos322 { get; set; }

    public int? RefEntrePisosCalidad314 { get; set; }

    public int? RefEstructuraParedInt318 { get; set; }

    public int? RefEstructuraParedIntCalidad { get; set; }

    public int? RefEstructuraParedExt318 { get; set; }

    public int? RefEstructuraParedExtCalidad { get; set; }

    public int? RefPuertas323 { get; set; }

    public int? RefVentanas323 { get; set; }

    public int? RefArtefactosSaniatrios324 { get; set; }

    public int? RefInstalHidrosanitaria326 { get; set; }

    public int? RefArtefactosElectricos325 { get; set; }

    public bool? AccesoAgua { get; set; }

    public bool? AccesoAlcantarillado { get; set; }

    public bool? AccesoElectricidad { get; set; }

    public bool? AccesoTelefono { get; set; }

    public bool? AccesoCableTv { get; set; }

    public bool? EsMejora { get; set; }

    public bool? EsResidencial { get; set; }

    public bool? EsComercial { get; set; }

    public int? RefGrupoValorEdifUniforme { get; set; }

    public double? CbuedifDirecto { get; set; }

    public int? MaskCasosEspeciales { get; set; }

    public string? Observaciones { get; set; }

    public int? IdDelineador { get; set; }

    public DateTime? FechaDelineacion { get; set; }

    public int? IdValuador { get; set; }

    public DateTime? FechaValuacion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public int? IdOperadorGrafico { get; set; }

    public DateTime? FechaGrafico { get; set; }

    public string? Action { get; set; }

    public string? Operator { get; set; }

    public DateTime? Actiondate { get; set; }
}
