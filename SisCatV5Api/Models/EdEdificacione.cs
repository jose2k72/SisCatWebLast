using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class EdEdificacione
{
    public int Id { get; set; }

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

    public int? MaskCasosEspeciales { get; set; }

    public int? RefGrupoValorEdifUniforme { get; set; }

    public double? CbuedifDirecto { get; set; }

    public string? Observaciones { get; set; }

    public int? IdDelineador { get; set; }

    public DateTime? FechaDelineacion { get; set; }

    public int? IdValuador { get; set; }

    public DateTime? FechaValuacion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public int? IdOperadorGrafico { get; set; }

    public DateTime? FechaGrafico { get; set; }

    public virtual ICollection<EdMejora> EdMejoras { get; set; } = new List<EdMejora>();

    public virtual PdBienesComune? IdBccNavigation { get; set; }

    public virtual EdEdificacione? IdEdificacionMatrizNavigation { get; set; }

    public virtual PdPropiedade? IdPropiedadNavigation { get; set; }

    public virtual ICollection<EdEdificacione> InverseIdEdificacionMatrizNavigation { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<PdMaquinaria> PdMaquinaria { get; set; } = new List<PdMaquinaria>();

    public virtual ICollection<PdPropiedade> PdPropiedades { get; set; } = new List<PdPropiedade>();

    public virtual RefAcabadosParedes319? RefAcabadoExterior318Navigation { get; set; }

    public virtual RefCalidadConstruccion314? RefAcabadoExteriorCalidadNavigation { get; set; }

    public virtual RefAcabadosParedes319? RefAcabadoInterior318Navigation { get; set; }

    public virtual RefCalidadConstruccion314? RefAcabadoInteriorCalidadNavigation { get; set; }

    public virtual RefPisos321? RefAcabadoPisos320Navigation { get; set; }

    public virtual RefCalidadConstruccion314? RefAcabadoPisosCalidad314Navigation { get; set; }

    public virtual RefArquitectura311? RefArquitectura311Navigation { get; set; }

    public virtual RefArtefactosIluminacion326? RefArtefactosElectricos325Navigation { get; set; }

    public virtual RefSanitarios325? RefArtefactosSaniatrios324Navigation { get; set; }

    public virtual RefCieloRaso313? RefCieloRaso313Navigation { get; set; }

    public virtual RefCalidadConstruccion314? RefCieloRasoCalidad314Navigation { get; set; }

    public virtual RefCubiertaTechos322? RefCubiertaTecho321Navigation { get; set; }

    public virtual RefCalidadConstruccion314? RefCubiertaTechoCalidad314Navigation { get; set; }

    public virtual RefZonaUbicacion343? RefDeseabilidad343Navigation { get; set; }

    public virtual RefDestinoEdif326? RefDestino326Navigation { get; set; }

    public virtual RefCalidadConstruccion314? RefEntrePisosCalidad314Navigation { get; set; }

    public virtual RefEntrepiso323? RefEntrepisos322Navigation { get; set; }

    public virtual RefEstadoEdificacion310? RefEstadoConservacion310Navigation { get; set; }

    public virtual RefEstructuraParedes318? RefEstructuraParedExt318Navigation { get; set; }

    public virtual RefCalidadConstruccion314? RefEstructuraParedExtCalidadNavigation { get; set; }

    public virtual RefEstructuraParedes318? RefEstructuraParedInt318Navigation { get; set; }

    public virtual RefCalidadConstruccion314? RefEstructuraParedIntCalidadNavigation { get; set; }

    public virtual RefEstructuraTecho320? RefEstructuraTecho319Navigation { get; set; }

    public virtual RefCalidadConstruccion314? RefEstructuraTechoCalidadNavigation { get; set; }

    public virtual RefElectricidad315? RefInstalacionElectrica315Navigation { get; set; }

    public virtual RefParedesExteriores316? RefParedesExteriores316Navigation { get; set; }

    public virtual RefCalidadConstruccion314? RefParedesExterioresCalidadNavigation { get; set; }

    public virtual RefParedesInteriores317? RefParedesInteriores317Navigation { get; set; }

    public virtual RefCalidadConstruccion314? RefParedesInterioresCalidadNavigation { get; set; }

    public virtual RefPuertasVentanas324? RefPuertas323Navigation { get; set; }

    public virtual RefUsoPredom346? RefUsoPredominante346Navigation { get; set; }

    public virtual RefPuertasVentanas324? RefVentanas323Navigation { get; set; }
}
