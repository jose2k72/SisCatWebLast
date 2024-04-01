using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class OprOperadoresAlfanumerico
{
    public int Id { get; set; }

    public string? Siglas { get; set; }

    public string? Nombre { get; set; }

    public string? WindowsUserName { get; set; }

    public byte[]? Password { get; set; }

    public byte[]? Permisos { get; set; }

    public string? WindowsUserKey { get; set; }

    public int? DefAnnoFiscal { get; set; }

    public string? AlfaConnectionString { get; set; }

    public byte? Activo { get; set; }

    public DateTime? FechaAlta { get; set; }

    public DateTime? FechaBaja { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual ICollection<EdMejora> EdMejoras { get; set; } = new List<EdMejora>();

    public virtual ICollection<LnkPropiedadesColindancia> LnkPropiedadesColindancia { get; set; } = new List<LnkPropiedadesColindancia>();

    public virtual ICollection<LnkPropiedadesPropietario> LnkPropiedadesPropietarios { get; set; } = new List<LnkPropiedadesPropietario>();

    public virtual ICollection<MzBarrio> MzBarrios { get; set; } = new List<MzBarrio>();

    public virtual ICollection<MzManzana> MzManzanas { get; set; } = new List<MzManzana>();

    public virtual ICollection<MzViasLugare> MzViasLugares { get; set; } = new List<MzViasLugare>();

    public virtual ICollection<OprDelineadore> OprDelineadores { get; set; } = new List<OprDelineadore>();

    public virtual ICollection<OprOperadoresGrafico> OprOperadoresGraficos { get; set; } = new List<OprOperadoresGrafico>();

    public virtual ICollection<OprValuadore> OprValuadores { get; set; } = new List<OprValuadore>();

    public virtual ICollection<PdDatosTerreno> PdDatosTerrenos { get; set; } = new List<PdDatosTerreno>();

    public virtual ICollection<PdExencionesTributaria> PdExencionesTributaria { get; set; } = new List<PdExencionesTributaria>();

    public virtual ICollection<PdMaquinaria> PdMaquinaria { get; set; } = new List<PdMaquinaria>();

    public virtual ICollection<PdMejora> PdMejoras { get; set; } = new List<PdMejora>();

    public virtual ICollection<RefAcabadoAceras9> RefAcabadoAceras9s { get; set; } = new List<RefAcabadoAceras9>();

    public virtual ICollection<RefAcabadosParedes319> RefAcabadosParedes319s { get; set; } = new List<RefAcabadosParedes319>();

    public virtual ICollection<RefAccesibilidadTerreno340> RefAccesibilidadTerreno340s { get; set; } = new List<RefAccesibilidadTerreno340>();

    public virtual ICollection<RefAccesibilidadVias6> RefAccesibilidadVias6s { get; set; } = new List<RefAccesibilidadVias6>();

    public virtual ICollection<RefAlturaEdificacion312> RefAlturaEdificacion312s { get; set; } = new List<RefAlturaEdificacion312>();

    public virtual ICollection<RefAptitudSuelo339> RefAptitudSuelo339s { get; set; } = new List<RefAptitudSuelo339>();

    public virtual ICollection<RefArquitectura311> RefArquitectura311s { get; set; } = new List<RefArquitectura311>();

    public virtual ICollection<RefArtefactosIluminacion326> RefArtefactosIluminacion326s { get; set; } = new List<RefArtefactosIluminacion326>();

    public virtual ICollection<RefCalidadConstruccion314> RefCalidadConstruccion314s { get; set; } = new List<RefCalidadConstruccion314>();

    public virtual ICollection<RefCbuMaquinarias345> RefCbuMaquinarias345s { get; set; } = new List<RefCbuMaquinarias345>();

    public virtual ICollection<RefCbuxTipologia32840> RefCbuxTipologia32840s { get; set; } = new List<RefCbuxTipologia32840>();

    public virtual ICollection<RefCieloRaso313> RefCieloRaso313s { get; set; } = new List<RefCieloRaso313>();

    public virtual ICollection<RefClaseVia4> RefClaseVia4s { get; set; } = new List<RefClaseVia4>();

    public virtual ICollection<RefConceptoAvaluo> RefConceptoAvaluos { get; set; } = new List<RefConceptoAvaluo>();

    public virtual ICollection<RefCubiertaTechos322> RefCubiertaTechos322s { get; set; } = new List<RefCubiertaTechos322>();

    public virtual ICollection<RefCultivosPermanentes336> RefCultivosPermanentes336s { get; set; } = new List<RefCultivosPermanentes336>();

    public virtual ICollection<RefDestinoEdif326> RefDestinoEdif326s { get; set; } = new List<RefDestinoEdif326>();

    public virtual ICollection<RefDisponibilidadAgua337> RefDisponibilidadAgua337s { get; set; } = new List<RefDisponibilidadAgua337>();

    public virtual ICollection<RefDocumentoTenencia334> RefDocumentoTenencia334s { get; set; } = new List<RefDocumentoTenencia334>();

    public virtual ICollection<RefDrenaje305> RefDrenaje305s { get; set; } = new List<RefDrenaje305>();

    public virtual ICollection<RefElectricidad315> RefElectricidad315s { get; set; } = new List<RefElectricidad315>();

    public virtual ICollection<RefEntrepiso323> RefEntrepiso323s { get; set; } = new List<RefEntrepiso323>();

    public virtual ICollection<RefEstadoEdificacion310> RefEstadoEdificacion310s { get; set; } = new List<RefEstadoEdificacion310>();

    public virtual ICollection<RefEstadoVia10> RefEstadoVia10s { get; set; } = new List<RefEstadoVia10>();

    public virtual ICollection<RefEstructuraParedes318> RefEstructuraParedes318s { get; set; } = new List<RefEstructuraParedes318>();

    public virtual ICollection<RefEstructuraTecho320> RefEstructuraTecho320s { get; set; } = new List<RefEstructuraTecho320>();

    public virtual ICollection<RefExencionesPropiedad335> RefExencionesPropiedad335s { get; set; } = new List<RefExencionesPropiedad335>();

    public virtual ICollection<RefFactorDistrib> RefFactorDistribs { get; set; } = new List<RefFactorDistrib>();

    public virtual ICollection<RefFinanciamiento333> RefFinanciamiento333s { get; set; } = new List<RefFinanciamiento333>();

    public virtual ICollection<RefFormasTerreno303> RefFormasTerreno303s { get; set; } = new List<RefFormasTerreno303>();

    public virtual ICollection<RefHidrosanitarios327> RefHidrosanitarios327s { get; set; } = new List<RefHidrosanitarios327>();

    public virtual ICollection<RefHuertasPotreros342> RefHuertasPotreros342s { get; set; } = new List<RefHuertasPotreros342>();

    public virtual ICollection<RefInfraestructura341> RefInfraestructura341s { get; set; } = new List<RefInfraestructura341>();

    public virtual ICollection<RefMejorasEdificaciones328> RefMejorasEdificaciones328s { get; set; } = new List<RefMejorasEdificaciones328>();

    public virtual ICollection<RefMejorasTerreno308> RefMejorasTerreno308s { get; set; } = new List<RefMejorasTerreno308>();

    public virtual ICollection<RefMejorasVias13> RefMejorasVias13s { get; set; } = new List<RefMejorasVias13>();

    public virtual ICollection<RefNivelTerreno306> RefNivelTerreno306s { get; set; } = new List<RefNivelTerreno306>();

    public virtual ICollection<RefParedesExteriores316> RefParedesExteriores316s { get; set; } = new List<RefParedesExteriores316>();

    public virtual ICollection<RefParedesInteriores317> RefParedesInteriores317s { get; set; } = new List<RefParedesInteriores317>();

    public virtual ICollection<RefPersoneria302> RefPersoneria302s { get; set; } = new List<RefPersoneria302>();

    public virtual ICollection<RefPisos321> RefPisos321s { get; set; } = new List<RefPisos321>();

    public virtual ICollection<RefPoligonosZonasValor70> RefPoligonosZonasValor70s { get; set; } = new List<RefPoligonosZonasValor70>();

    public virtual ICollection<RefPorcientoCbuedificio309> RefPorcientoCbuedificio309s { get; set; } = new List<RefPorcientoCbuedificio309>();

    public virtual ICollection<RefProcedenciaValor301> RefProcedenciaValor301s { get; set; } = new List<RefProcedenciaValor301>();

    public virtual ICollection<RefPuertasVentanas324> RefPuertasVentanas324s { get; set; } = new List<RefPuertasVentanas324>();

    public virtual ICollection<RefRendimientoSuelo338> RefRendimientoSuelo338s { get; set; } = new List<RefRendimientoSuelo338>();

    public virtual ICollection<RefRevestimientoVias8> RefRevestimientoVias8s { get; set; } = new List<RefRevestimientoVias8>();

    public virtual ICollection<RefSanitarios325> RefSanitarios325s { get; set; } = new List<RefSanitarios325>();

    public virtual ICollection<RefTablaServicio> RefTablaServicios { get; set; } = new List<RefTablaServicio>();

    public virtual ICollection<RefTipoValoracion00> RefTipoValoracion00s { get; set; } = new List<RefTipoValoracion00>();

    public virtual ICollection<RefTipoVia5> RefTipoVia5s { get; set; } = new List<RefTipoVia5>();

    public virtual ICollection<RefTipologiaAsentamiento344> RefTipologiaAsentamiento344s { get; set; } = new List<RefTipologiaAsentamiento344>();

    public virtual ICollection<RefTopografia304> RefTopografia304s { get; set; } = new List<RefTopografia304>();

    public virtual ICollection<RefUsoPredom346> RefUsoPredom346s { get; set; } = new List<RefUsoPredom346>();

    public virtual ICollection<RefUsosPermitidos2> RefUsosPermitidos2s { get; set; } = new List<RefUsosPermitidos2>();

    public virtual ICollection<RefVidaUtilMejoras68> RefVidaUtilMejoras68s { get; set; } = new List<RefVidaUtilMejoras68>();

    public virtual ICollection<RefZonaUbicacion343> RefZonaUbicacion343s { get; set; } = new List<RefZonaUbicacion343>();

    public virtual ICollection<VcalcIbi> VcalcIbis { get; set; } = new List<VcalcIbi>();

    public virtual ICollection<VcalcPropiedade> VcalcPropiedades { get; set; } = new List<VcalcPropiedade>();
}
