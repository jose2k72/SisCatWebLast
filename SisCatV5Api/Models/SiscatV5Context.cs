using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SisCatV5Api.Models;

public partial class SiscatV5Context : DbContext
{
    public SiscatV5Context()
    {
    }

    public SiscatV5Context(DbContextOptions<SiscatV5Context> options)
        : base(options)
    {
    }

    public virtual DbSet<EdEdificacione> EdEdificaciones { get; set; }

    public virtual DbSet<EdMejora> EdMejoras { get; set; }

    public virtual DbSet<LnkPhBcc> LnkPhBccs { get; set; }

    public virtual DbSet<LnkPropiedadesColindancia> LnkPropiedadesColindancias { get; set; }

    public virtual DbSet<LnkPropiedadesPropietario> LnkPropiedadesPropietarios { get; set; }

    public virtual DbSet<LogMigracion> LogMigracions { get; set; }

    public virtual DbSet<MzBarrio> MzBarrios { get; set; }

    public virtual DbSet<MzManzana> MzManzanas { get; set; }

    public virtual DbSet<MzMejorasVia> MzMejorasVias { get; set; }

    public virtual DbSet<MzUsosPermitido> MzUsosPermitidos { get; set; }

    public virtual DbSet<MzViasLugare> MzViasLugares { get; set; }

    public virtual DbSet<OprDelineadore> OprDelineadores { get; set; }

    public virtual DbSet<OprOperadoresAlfanumerico> OprOperadoresAlfanumericos { get; set; }

    public virtual DbSet<OprOperadoresGrafico> OprOperadoresGraficos { get; set; }

    public virtual DbSet<OprSupervisore> OprSupervisores { get; set; }

    public virtual DbSet<OprValuadore> OprValuadores { get; set; }

    public virtual DbSet<PcPropietariosContribuyente> PcPropietariosContribuyentes { get; set; }

    public virtual DbSet<PdBienesComune> PdBienesComunes { get; set; }

    public virtual DbSet<PdCodigosExterno> PdCodigosExternos { get; set; }

    public virtual DbSet<PdDatosTerreno> PdDatosTerrenos { get; set; }

    public virtual DbSet<PdExencionesTributaria> PdExencionesTributarias { get; set; }

    public virtual DbSet<PdHistoriaDetalle> PdHistoriaDetalles { get; set; }

    public virtual DbSet<PdHistorium> PdHistoria { get; set; }

    public virtual DbSet<PdMaquinaria> PdMaquinarias { get; set; }

    public virtual DbSet<PdMejora> PdMejoras { get; set; }

    public virtual DbSet<PdParticionesRurale> PdParticionesRurales { get; set; }

    public virtual DbSet<PdPropiedade> PdPropiedades { get; set; }

    public virtual DbSet<PdReplStatement> PdReplStatements { get; set; }

    public virtual DbSet<PdUpdateLog> PdUpdateLogs { get; set; }

    public virtual DbSet<RefAcabadoAceras9> RefAcabadoAceras9s { get; set; }

    public virtual DbSet<RefAcabadosParedes319> RefAcabadosParedes319s { get; set; }

    public virtual DbSet<RefAccesibilidadTerreno340> RefAccesibilidadTerreno340s { get; set; }

    public virtual DbSet<RefAccesibilidadVias6> RefAccesibilidadVias6s { get; set; }

    public virtual DbSet<RefAlturaEdificacion312> RefAlturaEdificacion312s { get; set; }

    public virtual DbSet<RefAptitudSuelo339> RefAptitudSuelo339s { get; set; }

    public virtual DbSet<RefArquitectura311> RefArquitectura311s { get; set; }

    public virtual DbSet<RefArtefactosIluminacion326> RefArtefactosIluminacion326s { get; set; }

    public virtual DbSet<RefCalidadConstruccion314> RefCalidadConstruccion314s { get; set; }

    public virtual DbSet<RefCbuMaquinarias345> RefCbuMaquinarias345s { get; set; }

    public virtual DbSet<RefCbuxTipologia32840> RefCbuxTipologia32840s { get; set; }

    public virtual DbSet<RefCieloRaso313> RefCieloRaso313s { get; set; }

    public virtual DbSet<RefCiudades00> RefCiudades00s { get; set; }

    public virtual DbSet<RefClaseVia4> RefClaseVia4s { get; set; }

    public virtual DbSet<RefConceptoAvaluo> RefConceptoAvaluos { get; set; }

    public virtual DbSet<RefCubiertaTechos322> RefCubiertaTechos322s { get; set; }

    public virtual DbSet<RefCultivosPermanentes336> RefCultivosPermanentes336s { get; set; }

    public virtual DbSet<RefDestinoEdif326> RefDestinoEdif326s { get; set; }

    public virtual DbSet<RefDisponibilidadAgua337> RefDisponibilidadAgua337s { get; set; }

    public virtual DbSet<RefDocumentoTenencia334> RefDocumentoTenencia334s { get; set; }

    public virtual DbSet<RefDrenaje305> RefDrenaje305s { get; set; }

    public virtual DbSet<RefEdificacionTipicaxTipologium> RefEdificacionTipicaxTipologia { get; set; }

    public virtual DbSet<RefElectricidad315> RefElectricidad315s { get; set; }

    public virtual DbSet<RefEntrepiso323> RefEntrepiso323s { get; set; }

    public virtual DbSet<RefEstadoEdificacion310> RefEstadoEdificacion310s { get; set; }

    public virtual DbSet<RefEstadoPropiedad> RefEstadoPropiedads { get; set; }

    public virtual DbSet<RefEstadoVia10> RefEstadoVia10s { get; set; }

    public virtual DbSet<RefEstructuraParedes318> RefEstructuraParedes318s { get; set; }

    public virtual DbSet<RefEstructuraTecho320> RefEstructuraTecho320s { get; set; }

    public virtual DbSet<RefExencionesPropiedad335> RefExencionesPropiedad335s { get; set; }

    public virtual DbSet<RefFactorDistrib> RefFactorDistribs { get; set; }

    public virtual DbSet<RefFinanciamiento333> RefFinanciamiento333s { get; set; }

    public virtual DbSet<RefFormasTerreno303> RefFormasTerreno303s { get; set; }

    public virtual DbSet<RefGruposValorEdifUniforme> RefGruposValorEdifUniformes { get; set; }

    public virtual DbSet<RefGruposValorUniforme> RefGruposValorUniformes { get; set; }

    public virtual DbSet<RefGvPorciento> RefGvPorcientos { get; set; }

    public virtual DbSet<RefHidrosanitarios327> RefHidrosanitarios327s { get; set; }

    public virtual DbSet<RefHuertasPotreros342> RefHuertasPotreros342s { get; set; }

    public virtual DbSet<RefInfraestructura341> RefInfraestructura341s { get; set; }

    public virtual DbSet<RefMejorasEdificaciones328> RefMejorasEdificaciones328s { get; set; }

    public virtual DbSet<RefMejorasTerreno308> RefMejorasTerreno308s { get; set; }

    public virtual DbSet<RefMejorasVias13> RefMejorasVias13s { get; set; }

    public virtual DbSet<RefModoAdquisiscion330> RefModoAdquisiscion330s { get; set; }

    public virtual DbSet<RefMonedas331> RefMonedas331s { get; set; }

    public virtual DbSet<RefMunicipio> RefMunicipios { get; set; }

    public virtual DbSet<RefNivelTerreno306> RefNivelTerreno306s { get; set; }

    public virtual DbSet<RefParedesExteriores316> RefParedesExteriores316s { get; set; }

    public virtual DbSet<RefParedesInteriores317> RefParedesInteriores317s { get; set; }

    public virtual DbSet<RefPersoneria302> RefPersoneria302s { get; set; }

    public virtual DbSet<RefPisos321> RefPisos321s { get; set; }

    public virtual DbSet<RefPoligonosZonasValor70> RefPoligonosZonasValor70s { get; set; }

    public virtual DbSet<RefPorcientoCbuedificio309> RefPorcientoCbuedificio309s { get; set; }

    public virtual DbSet<RefProcedenciaValor301> RefProcedenciaValor301s { get; set; }

    public virtual DbSet<RefPuertasVentanas324> RefPuertasVentanas324s { get; set; }

    public virtual DbSet<RefRendimientoSuelo338> RefRendimientoSuelo338s { get; set; }

    public virtual DbSet<RefRevestimientoVias8> RefRevestimientoVias8s { get; set; }

    public virtual DbSet<RefRole> RefRoles { get; set; }

    public virtual DbSet<RefSanitarios325> RefSanitarios325s { get; set; }

    public virtual DbSet<RefTablaRango> RefTablaRangos { get; set; }

    public virtual DbSet<RefTablaServicio> RefTablaServicios { get; set; }

    public virtual DbSet<RefTenencia332> RefTenencia332s { get; set; }

    public virtual DbSet<RefTipoValoracion00> RefTipoValoracion00s { get; set; }

    public virtual DbSet<RefTipoVia5> RefTipoVia5s { get; set; }

    public virtual DbSet<RefTipologiaAsentamiento344> RefTipologiaAsentamiento344s { get; set; }

    public virtual DbSet<RefTopografia304> RefTopografia304s { get; set; }

    public virtual DbSet<RefUsoPredom346> RefUsoPredom346s { get; set; }

    public virtual DbSet<RefUsosPermitidos2> RefUsosPermitidos2s { get; set; }

    public virtual DbSet<RefVariantesAlgoritmoCalculo> RefVariantesAlgoritmoCalculos { get; set; }

    public virtual DbSet<RefVidaUtilMejoras68> RefVidaUtilMejoras68s { get; set; }

    public virtual DbSet<RefZonaUbicacion343> RefZonaUbicacion343s { get; set; }

    public virtual DbSet<RefZonasValor12> RefZonasValor12s { get; set; }

    public virtual DbSet<RefvalAcabadoAceras9> RefvalAcabadoAceras9s { get; set; }

    public virtual DbSet<RefvalAcabadosParedes319> RefvalAcabadosParedes319s { get; set; }

    public virtual DbSet<RefvalAccesibilidadTerreno> RefvalAccesibilidadTerrenos { get; set; }

    public virtual DbSet<RefvalAccesibilidadVias6> RefvalAccesibilidadVias6s { get; set; }

    public virtual DbSet<RefvalAlturaEdificacion312> RefvalAlturaEdificacion312s { get; set; }

    public virtual DbSet<RefvalAptitudSuelo339> RefvalAptitudSuelo339s { get; set; }

    public virtual DbSet<RefvalArquitectura311> RefvalArquitectura311s { get; set; }

    public virtual DbSet<RefvalArtefactosIluminacion> RefvalArtefactosIluminacions { get; set; }

    public virtual DbSet<RefvalCalidadConstruccion314> RefvalCalidadConstruccion314s { get; set; }

    public virtual DbSet<RefvalCbuMaquinarias345> RefvalCbuMaquinarias345s { get; set; }

    public virtual DbSet<RefvalCieloRaso313> RefvalCieloRaso313s { get; set; }

    public virtual DbSet<RefvalCubiertaTechos322> RefvalCubiertaTechos322s { get; set; }

    public virtual DbSet<RefvalCultivosPermanente> RefvalCultivosPermanentes { get; set; }

    public virtual DbSet<RefvalDestinoEdif346> RefvalDestinoEdif346s { get; set; }

    public virtual DbSet<RefvalDisponibilidadAgua337> RefvalDisponibilidadAgua337s { get; set; }

    public virtual DbSet<RefvalDrenaje305> RefvalDrenaje305s { get; set; }

    public virtual DbSet<RefvalElectricidad315> RefvalElectricidad315s { get; set; }

    public virtual DbSet<RefvalEntrepiso323> RefvalEntrepiso323s { get; set; }

    public virtual DbSet<RefvalEstadoEdificacion310> RefvalEstadoEdificacion310s { get; set; }

    public virtual DbSet<RefvalEstadoVia10> RefvalEstadoVia10s { get; set; }

    public virtual DbSet<RefvalEstructuraParedes318> RefvalEstructuraParedes318s { get; set; }

    public virtual DbSet<RefvalEstructuraTecho320> RefvalEstructuraTecho320s { get; set; }

    public virtual DbSet<RefvalFormasTerreno303> RefvalFormasTerreno303s { get; set; }

    public virtual DbSet<RefvalHidrosanitarios327> RefvalHidrosanitarios327s { get; set; }

    public virtual DbSet<RefvalHuertasPotreros342> RefvalHuertasPotreros342s { get; set; }

    public virtual DbSet<RefvalInfraestructura341> RefvalInfraestructura341s { get; set; }

    public virtual DbSet<RefvalMejorasEdificacione> RefvalMejorasEdificaciones { get; set; }

    public virtual DbSet<RefvalMejorasTerreno308> RefvalMejorasTerreno308s { get; set; }

    public virtual DbSet<RefvalMejorasTerreno308Resp> RefvalMejorasTerreno308Resps { get; set; }

    public virtual DbSet<RefvalMejorasVias13> RefvalMejorasVias13s { get; set; }

    public virtual DbSet<RefvalNivelTerreno306> RefvalNivelTerreno306s { get; set; }

    public virtual DbSet<RefvalParedesExteriores316> RefvalParedesExteriores316s { get; set; }

    public virtual DbSet<RefvalParedesInteriores317> RefvalParedesInteriores317s { get; set; }

    public virtual DbSet<RefvalPisos321> RefvalPisos321s { get; set; }

    public virtual DbSet<RefvalPorcientoCbuedificio> RefvalPorcientoCbuedificios { get; set; }

    public virtual DbSet<RefvalPuertasVentanas324> RefvalPuertasVentanas324s { get; set; }

    public virtual DbSet<RefvalRendimientoSuelo338> RefvalRendimientoSuelo338s { get; set; }

    public virtual DbSet<RefvalRevestimientoVias8> RefvalRevestimientoVias8s { get; set; }

    public virtual DbSet<RefvalSanitarios325> RefvalSanitarios325s { get; set; }

    public virtual DbSet<RefvalTipoVia5> RefvalTipoVia5s { get; set; }

    public virtual DbSet<RefvalTopografia304> RefvalTopografia304s { get; set; }

    public virtual DbSet<RefvalUsosPermitidos2> RefvalUsosPermitidos2s { get; set; }

    public virtual DbSet<RefvalZonaUbicacion343> RefvalZonaUbicacion343s { get; set; }

    public virtual DbSet<RefvalZonasValor12> RefvalZonasValor12s { get; set; }

    public virtual DbSet<Scn4ControlProduccion> Scn4ControlProduccions { get; set; }

    public virtual DbSet<Scn4SuamIdcontrib> Scn4SuamIdcontribs { get; set; }

    public virtual DbSet<Scn5Config> Scn5Configs { get; set; }

    public virtual DbSet<Scn5UserInfo> Scn5UserInfos { get; set; }

    public virtual DbSet<TblCertificadosEmitidosIneter> TblCertificadosEmitidosIneters { get; set; }

    public virtual DbSet<TblCertificadosInscritosIneter> TblCertificadosInscritosIneters { get; set; }

    public virtual DbSet<TempSuamDeuda> TempSuamDeudas { get; set; }

    public virtual DbSet<VConsolidadoPredioManzana> VConsolidadoPredioManzanas { get; set; }

    public virtual DbSet<VIbiDeuda> VIbiDeudas { get; set; }

    public virtual DbSet<VNotificacion> VNotificacions { get; set; }

    public virtual DbSet<VNotificacionMultianno> VNotificacionMultiannos { get; set; }

    public virtual DbSet<VSuamCertificadosEmitidosIneter> VSuamCertificadosEmitidosIneters { get; set; }

    public virtual DbSet<VSuamCertificadosInscritosIneter> VSuamCertificadosInscritosIneters { get; set; }

    public virtual DbSet<VSuamDeuda> VSuamDeudas { get; set; }

    public virtual DbSet<VSuamRegistroConbtribuyente> VSuamRegistroConbtribuyentes { get; set; }

    public virtual DbSet<VcalcEdificacione> VcalcEdificaciones { get; set; }

    public virtual DbSet<VcalcEdificacionesMejora> VcalcEdificacionesMejoras { get; set; }

    public virtual DbSet<VcalcIbi> VcalcIbis { get; set; }

    public virtual DbSet<VcalcMaquinaria> VcalcMaquinarias { get; set; }

    public virtual DbSet<VcalcPropiedade> VcalcPropiedades { get; set; }

    public virtual DbSet<VcalcPropiedadesMejora> VcalcPropiedadesMejoras { get; set; }

    public virtual DbSet<VcalcRetencione> VcalcRetenciones { get; set; }

    public virtual DbSet<VrEdificacione> VrEdificaciones { get; set; }

    public virtual DbSet<VrMaquinaria> VrMaquinarias { get; set; }

    public virtual DbSet<VrMejorasedif> VrMejorasedifs { get; set; }

    public virtual DbSet<VrMejorasterreno> VrMejorasterrenos { get; set; }

    public virtual DbSet<VrPredio> VrPredios { get; set; }

    public virtual DbSet<VrViascolindante> VrViascolindantes { get; set; }

    public virtual DbSet<XHEdEdificacione> XHEdEdificaciones { get; set; }

    public virtual DbSet<XHEdMejora> XHEdMejoras { get; set; }

    public virtual DbSet<XHLnkPhBcc> XHLnkPhBccs { get; set; }

    public virtual DbSet<XHLnkPropiedadesColindancia> XHLnkPropiedadesColindancias { get; set; }

    public virtual DbSet<XHLnkPropiedadesPropietario> XHLnkPropiedadesPropietarios { get; set; }

    public virtual DbSet<XHMzBarrio> XHMzBarrios { get; set; }

    public virtual DbSet<XHMzManzana> XHMzManzanas { get; set; }

    public virtual DbSet<XHMzMejorasVia> XHMzMejorasVias { get; set; }

    public virtual DbSet<XHMzUsosPermitido> XHMzUsosPermitidos { get; set; }

    public virtual DbSet<XHMzViasLugare> XHMzViasLugares { get; set; }

    public virtual DbSet<XHOprDelineadore> XHOprDelineadores { get; set; }

    public virtual DbSet<XHOprOperadoresAlfanumerico> XHOprOperadoresAlfanumericos { get; set; }

    public virtual DbSet<XHOprOperadoresGrafico> XHOprOperadoresGraficos { get; set; }

    public virtual DbSet<XHOprSupervisore> XHOprSupervisores { get; set; }

    public virtual DbSet<XHOprValuadore> XHOprValuadores { get; set; }

    public virtual DbSet<XHPdBienesComune> XHPdBienesComunes { get; set; }

    public virtual DbSet<XHPdCodigosExterno> XHPdCodigosExternos { get; set; }

    public virtual DbSet<XHPdDatosTerreno> XHPdDatosTerrenos { get; set; }

    public virtual DbSet<XHPdExencionesTributaria> XHPdExencionesTributarias { get; set; }

    public virtual DbSet<XHPdHistoriaDetalle> XHPdHistoriaDetalles { get; set; }

    public virtual DbSet<XHPdHistorium> XHPdHistoria { get; set; }

    public virtual DbSet<XHPdMaquinaria> XHPdMaquinarias { get; set; }

    public virtual DbSet<XHPdMejora> XHPdMejoras { get; set; }

    public virtual DbSet<XHPdParticionesRurale> XHPdParticionesRurales { get; set; }

    public virtual DbSet<XHPdPropiedade> XHPdPropiedades { get; set; }

    public virtual DbSet<XHVcalcIbi> XHVcalcIbis { get; set; }

    public virtual DbSet<XHVcalcPropiedade> XHVcalcPropiedades { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-CV4M2LHU;Database=SISCAT_V5;Trusted_Connection=True;User Id=Juan Jose;Password=asd@123;Encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("SQL_Latin1_General_CP1_CI_AI");

        modelBuilder.Entity<EdEdificacione>(entity =>
        {
            entity.ToTable("ED_Edificaciones");

            entity.HasIndex(e => e.CodigoSisCat, "IX_ED_CODSISCAT");

            entity.HasIndex(e => e.RefInstalHidrosanitaria326, "IX_ED_GVUE");

            entity.HasIndex(e => e.IdPropiedad, "IX_PDEDIF_IDPROP");

            entity.Property(e => e.AccesoAgua).HasColumnName("Acceso_Agua");
            entity.Property(e => e.AccesoAlcantarillado).HasColumnName("Acceso_Alcantarillado");
            entity.Property(e => e.AccesoCableTv).HasColumnName("Acceso_CableTV");
            entity.Property(e => e.AccesoElectricidad).HasColumnName("Acceso_Electricidad");
            entity.Property(e => e.AccesoTelefono).HasColumnName("Acceso_Telefono");
            entity.Property(e => e.AnnoConstruccion).HasColumnName("Anno_Construccion");
            entity.Property(e => e.AnnoRemodelacion).HasColumnName("Anno_Remodelacion");
            entity.Property(e => e.CantAseos).HasColumnName("Cant_Aseos");
            entity.Property(e => e.CantBannos).HasColumnName("Cant_Bannos");
            entity.Property(e => e.CantHabitaciones).HasColumnName("Cant_Habitaciones");
            entity.Property(e => e.CbuedifDirecto).HasColumnName("CBUEdifDirecto");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.EsComercial).HasColumnName("esComercial");
            entity.Property(e => e.EsMejora).HasColumnName("esMejora");
            entity.Property(e => e.EsResidencial).HasColumnName("esResidencial");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaDelineacion).HasColumnType("date");
            entity.Property(e => e.FechaGrafico).HasColumnType("date");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.IdBcc).HasColumnName("IdBCC");
            entity.Property(e => e.IdOperadorGrafico).HasColumnName("IdOperador_Grafico");
            entity.Property(e => e.Nombre)
                .HasMaxLength(500)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.PorcientoRemodelacion309).HasColumnName("Porciento_Remodelacion_309");
            entity.Property(e => e.RefAcabadoExterior318).HasColumnName("Ref_AcabadoExterior_318");
            entity.Property(e => e.RefAcabadoExteriorCalidad).HasColumnName("Ref_AcabadoExterior_Calidad");
            entity.Property(e => e.RefAcabadoInterior318).HasColumnName("Ref_AcabadoInterior_318");
            entity.Property(e => e.RefAcabadoInteriorCalidad).HasColumnName("Ref_AcabadoInterior_Calidad");
            entity.Property(e => e.RefAcabadoPisos320).HasColumnName("Ref_AcabadoPisos320");
            entity.Property(e => e.RefAcabadoPisosCalidad314).HasColumnName("Ref_AcabadoPisos_Calidad_314");
            entity.Property(e => e.RefAltura312).HasColumnName("Ref_Altura_312");
            entity.Property(e => e.RefArquitectura311).HasColumnName("Ref_Arquitectura311");
            entity.Property(e => e.RefArtefactosElectricos325).HasColumnName("Ref_ArtefactosElectricos_325");
            entity.Property(e => e.RefArtefactosSaniatrios324).HasColumnName("Ref_ArtefactosSaniatrios_324");
            entity.Property(e => e.RefCieloRaso313).HasColumnName("Ref_CieloRaso_313");
            entity.Property(e => e.RefCieloRasoCalidad314).HasColumnName("Ref_CieloRaso_Calidad_314");
            entity.Property(e => e.RefCubiertaTecho321).HasColumnName("Ref_CubiertaTecho_321");
            entity.Property(e => e.RefCubiertaTechoCalidad314).HasColumnName("Ref_CubiertaTecho_Calidad_314");
            entity.Property(e => e.RefDeseabilidad343).HasColumnName("Ref_Deseabilidad_343");
            entity.Property(e => e.RefDestino326).HasColumnName("Ref_Destino_326");
            entity.Property(e => e.RefEntrePisosCalidad314).HasColumnName("Ref_EntrePisos_Calidad_314");
            entity.Property(e => e.RefEntrepisos322).HasColumnName("Ref_Entrepisos_322");
            entity.Property(e => e.RefEstadoConservacion310).HasColumnName("Ref_Estado_Conservacion_310");
            entity.Property(e => e.RefEstructuraParedExt318).HasColumnName("Ref_EstructuraParedExt_318");
            entity.Property(e => e.RefEstructuraParedExtCalidad).HasColumnName("Ref_EstructuraParedExt_Calidad");
            entity.Property(e => e.RefEstructuraParedInt318).HasColumnName("Ref_EstructuraParedInt_318");
            entity.Property(e => e.RefEstructuraParedIntCalidad).HasColumnName("Ref_EstructuraParedInt_Calidad");
            entity.Property(e => e.RefEstructuraTecho319).HasColumnName("Ref_EstructuraTecho_319");
            entity.Property(e => e.RefEstructuraTechoCalidad).HasColumnName("Ref_EstructuraTecho_Calidad");
            entity.Property(e => e.RefGrupoValorEdifUniforme).HasColumnName("Ref_GrupoValorEdifUniforme");
            entity.Property(e => e.RefInstalHidrosanitaria326).HasColumnName("Ref_InstalHidrosanitaria_326");
            entity.Property(e => e.RefInstalacionElectrica315).HasColumnName("Ref_InstalacionElectrica_315");
            entity.Property(e => e.RefParedesExteriores316).HasColumnName("Ref_ParedesExteriores_316");
            entity.Property(e => e.RefParedesExterioresCalidad).HasColumnName("Ref_ParedesExteriores_Calidad");
            entity.Property(e => e.RefParedesInteriores317).HasColumnName("Ref_ParedesInteriores_317");
            entity.Property(e => e.RefParedesInterioresCalidad).HasColumnName("Ref_ParedesInteriores_Calidad");
            entity.Property(e => e.RefPuertas323).HasColumnName("Ref_Puertas_323");
            entity.Property(e => e.RefUsoPredominante346).HasColumnName("Ref_UsoPredominante346");
            entity.Property(e => e.RefVentanas323).HasColumnName("Ref_Ventanas_323");

            entity.HasOne(d => d.IdBccNavigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.IdBcc)
                .HasConstraintName("FK_ED_Edificaciones_PD_BienesComunes");

            entity.HasOne(d => d.IdEdificacionMatrizNavigation).WithMany(p => p.InverseIdEdificacionMatrizNavigation)
                .HasForeignKey(d => d.IdEdificacionMatriz)
                .HasConstraintName("FK_IDEDIFICACIONMATRIZ_ED_EDIF");

            entity.HasOne(d => d.IdPropiedadNavigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.IdPropiedad)
                .HasConstraintName("FK_ED_Edificaciones_PD_Propiedades");

            entity.HasOne(d => d.RefAcabadoExterior318Navigation).WithMany(p => p.EdEdificacioneRefAcabadoExterior318Navigations)
                .HasForeignKey(d => d.RefAcabadoExterior318)
                .HasConstraintName("FK_Ref_AcabadoExterior_318_ED_");

            entity.HasOne(d => d.RefAcabadoExteriorCalidadNavigation).WithMany(p => p.EdEdificacioneRefAcabadoExteriorCalidadNavigations)
                .HasForeignKey(d => d.RefAcabadoExteriorCalidad)
                .HasConstraintName("FK_Ref_AcabadoExterior_Calid");

            entity.HasOne(d => d.RefAcabadoInterior318Navigation).WithMany(p => p.EdEdificacioneRefAcabadoInterior318Navigations)
                .HasForeignKey(d => d.RefAcabadoInterior318)
                .HasConstraintName("FK_Ref_AcabadoInterior_318_ED_");

            entity.HasOne(d => d.RefAcabadoInteriorCalidadNavigation).WithMany(p => p.EdEdificacioneRefAcabadoInteriorCalidadNavigations)
                .HasForeignKey(d => d.RefAcabadoInteriorCalidad)
                .HasConstraintName("FK_Ref_AcabadoInterior_Calid");

            entity.HasOne(d => d.RefAcabadoPisos320Navigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.RefAcabadoPisos320)
                .HasConstraintName("FK_Ref_AcabadoPisos320_ED_Edif");

            entity.HasOne(d => d.RefAcabadoPisosCalidad314Navigation).WithMany(p => p.EdEdificacioneRefAcabadoPisosCalidad314Navigations)
                .HasForeignKey(d => d.RefAcabadoPisosCalidad314)
                .HasConstraintName("FK_Ref_AcabadoPisos_Calidad");

            entity.HasOne(d => d.RefArquitectura311Navigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.RefArquitectura311)
                .HasConstraintName("FK_REF_Arquitectura311_ED");

            entity.HasOne(d => d.RefArtefactosElectricos325Navigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.RefArtefactosElectricos325)
                .HasConstraintName("FK_Ref_ArtefactosElectricos");

            entity.HasOne(d => d.RefArtefactosSaniatrios324Navigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.RefArtefactosSaniatrios324)
                .HasConstraintName("FK_Ref_ArtefactosSaniatrios");

            entity.HasOne(d => d.RefCieloRaso313Navigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.RefCieloRaso313)
                .HasConstraintName("FK_Ref_CieloRaso_313_ED_Edific");

            entity.HasOne(d => d.RefCieloRasoCalidad314Navigation).WithMany(p => p.EdEdificacioneRefCieloRasoCalidad314Navigations)
                .HasForeignKey(d => d.RefCieloRasoCalidad314)
                .HasConstraintName("FK_Ref_CieloRaso_Calidad_314");

            entity.HasOne(d => d.RefCubiertaTecho321Navigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.RefCubiertaTecho321)
                .HasConstraintName("FK_Ref_CubiertaTecho_321_ED");

            entity.HasOne(d => d.RefCubiertaTechoCalidad314Navigation).WithMany(p => p.EdEdificacioneRefCubiertaTechoCalidad314Navigations)
                .HasForeignKey(d => d.RefCubiertaTechoCalidad314)
                .HasConstraintName("FK_Ref_CubiertaTecho_Calidad");

            entity.HasOne(d => d.RefDeseabilidad343Navigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.RefDeseabilidad343)
                .HasConstraintName("FK_REF_Deseabilidad_ED_Edifica");

            entity.HasOne(d => d.RefDestino326Navigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.RefDestino326)
                .HasConstraintName("FK_REF_DestinoEdif326_ED");

            entity.HasOne(d => d.RefEntrePisosCalidad314Navigation).WithMany(p => p.EdEdificacioneRefEntrePisosCalidad314Navigations)
                .HasForeignKey(d => d.RefEntrePisosCalidad314)
                .HasConstraintName("FK_Ref_EntrePisos_Calidad");

            entity.HasOne(d => d.RefEntrepisos322Navigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.RefEntrepisos322)
                .HasConstraintName("FK_Ref_Entrepisos_322_ED");

            entity.HasOne(d => d.RefEstadoConservacion310Navigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.RefEstadoConservacion310)
                .HasConstraintName("FK_Ref_Estado_Conservacion");

            entity.HasOne(d => d.RefEstructuraParedExt318Navigation).WithMany(p => p.EdEdificacioneRefEstructuraParedExt318Navigations)
                .HasForeignKey(d => d.RefEstructuraParedExt318)
                .HasConstraintName("FK_REF_EstrucParedExt_ED");

            entity.HasOne(d => d.RefEstructuraParedExtCalidadNavigation).WithMany(p => p.EdEdificacioneRefEstructuraParedExtCalidadNavigations)
                .HasForeignKey(d => d.RefEstructuraParedExtCalidad)
                .HasConstraintName("FK_Ref_EstructuraParedExt_Calidadd");

            entity.HasOne(d => d.RefEstructuraParedInt318Navigation).WithMany(p => p.EdEdificacioneRefEstructuraParedInt318Navigations)
                .HasForeignKey(d => d.RefEstructuraParedInt318)
                .HasConstraintName("FK_EF_EstrParedInt_ED");

            entity.HasOne(d => d.RefEstructuraParedIntCalidadNavigation).WithMany(p => p.EdEdificacioneRefEstructuraParedIntCalidadNavigations)
                .HasForeignKey(d => d.RefEstructuraParedIntCalidad)
                .HasConstraintName("FK_Ref_EstructuraParedInt_Calidad");

            entity.HasOne(d => d.RefEstructuraTecho319Navigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.RefEstructuraTecho319)
                .HasConstraintName("FK_Ref_EstructuraTecho_319");

            entity.HasOne(d => d.RefEstructuraTechoCalidadNavigation).WithMany(p => p.EdEdificacioneRefEstructuraTechoCalidadNavigations)
                .HasForeignKey(d => d.RefEstructuraTechoCalidad)
                .HasConstraintName("FK_Ref_EstructuraTecho_Calid");

            entity.HasOne(d => d.RefInstalacionElectrica315Navigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.RefInstalacionElectrica315)
                .HasConstraintName("FK_Ref_InstalacionElectrica");

            entity.HasOne(d => d.RefParedesExteriores316Navigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.RefParedesExteriores316)
                .HasConstraintName("FK_Ref_ParedesExteriores_316_E");

            entity.HasOne(d => d.RefParedesExterioresCalidadNavigation).WithMany(p => p.EdEdificacioneRefParedesExterioresCalidadNavigations)
                .HasForeignKey(d => d.RefParedesExterioresCalidad)
                .HasConstraintName("FK_Ref_ParedesExteriores_Calid");

            entity.HasOne(d => d.RefParedesInteriores317Navigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.RefParedesInteriores317)
                .HasConstraintName("FK_Ref_ParedesInteriores_317_E");

            entity.HasOne(d => d.RefParedesInterioresCalidadNavigation).WithMany(p => p.EdEdificacioneRefParedesInterioresCalidadNavigations)
                .HasForeignKey(d => d.RefParedesInterioresCalidad)
                .HasConstraintName("FK_Ref_ParedesInteriores_Calid");

            entity.HasOne(d => d.RefPuertas323Navigation).WithMany(p => p.EdEdificacioneRefPuertas323Navigations)
                .HasForeignKey(d => d.RefPuertas323)
                .HasConstraintName("FK_Ref_Puertas_323_ED_Edificac");

            entity.HasOne(d => d.RefUsoPredominante346Navigation).WithMany(p => p.EdEdificaciones)
                .HasForeignKey(d => d.RefUsoPredominante346)
                .HasConstraintName("FK_ED_UsoPredom346_ED");

            entity.HasOne(d => d.RefVentanas323Navigation).WithMany(p => p.EdEdificacioneRefVentanas323Navigations)
                .HasForeignKey(d => d.RefVentanas323)
                .HasConstraintName("FK_Ref_Ventanas_323_ED_Edifica");
        });

        modelBuilder.Entity<EdMejora>(entity =>
        {
            entity.ToTable("ED_Mejoras", tb =>
                {
                    tb.HasTrigger("TD_ED_Mejoras");
                    tb.HasTrigger("TI_ED_Mejoras");
                    tb.HasTrigger("TU_ED_Mejoras");
                });

            entity.HasIndex(e => e.IdEdificacion, "IX_EDMEJORAS_IDEDIF");

            entity.Property(e => e.AnnoConstruccion).HasColumnName("Anno_Construccion");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RefCalidad314).HasColumnName("Ref_Calidad_314");
            entity.Property(e => e.RefMejora).HasColumnName("REF_Mejora");

            entity.HasOne(d => d.IdEdificacionNavigation).WithMany(p => p.EdMejoras)
                .HasForeignKey(d => d.IdEdificacion)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Mejora_Edificacion");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.EdMejoras)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_ED_Mejoras");

            entity.HasOne(d => d.IdPropiedadNavigation).WithMany(p => p.EdMejoras)
                .HasForeignKey(d => d.IdPropiedad)
                .HasConstraintName("FK_ED_Mejoras_PD_Propiedades");

            entity.HasOne(d => d.IdValuadorNavigation).WithMany(p => p.EdMejoras)
                .HasForeignKey(d => d.IdValuador)
                .HasConstraintName("FK_ED_Mejoras_OPR_Valuadores");

            entity.HasOne(d => d.RefCalidad314Navigation).WithMany(p => p.EdMejoras)
                .HasForeignKey(d => d.RefCalidad314)
                .HasConstraintName("FK_Ref_Calidad_314_ED_Mejoras");

            entity.HasOne(d => d.RefMejoraNavigation).WithMany(p => p.EdMejoras)
                .HasForeignKey(d => d.RefMejora)
                .HasConstraintName("FK_Ref_Mejora_ED_Mejoras");
        });

        modelBuilder.Entity<LnkPhBcc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PH_BCC");

            entity.ToTable("LNK_PH_BCC", tb =>
                {
                    tb.HasTrigger("TD_LNK_PH_BCC");
                    tb.HasTrigger("TI_LNK_PH_BCC");
                    tb.HasTrigger("TU_LNK_PH_BCC");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.IdBcc).HasColumnName("IdBCC");
            entity.Property(e => e.IdPh).HasColumnName("IdPH");

            entity.HasOne(d => d.IdBccNavigation).WithMany(p => p.LnkPhBccs)
                .HasForeignKey(d => d.IdBcc)
                .HasConstraintName("FK_LNK_PH_BCC_PD_BienesComunes");

            entity.HasOne(d => d.IdPhNavigation).WithMany(p => p.LnkPhBccs)
                .HasForeignKey(d => d.IdPh)
                .HasConstraintName("FK_LNK_PH_BCC_PD_Propiedades");
        });

        modelBuilder.Entity<LnkPropiedadesColindancia>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LNKPropiedadesColindancias");

            entity.ToTable("LNK_Propiedades_Colindancias", tb =>
                {
                    tb.HasTrigger("TD_LNK_Propiedades_Colindancia");
                    tb.HasTrigger("TI_LNK_Propiedades_Colindancia");
                    tb.HasTrigger("TU_LNK_Propiedades_Colindancia");
                });

            entity.HasIndex(e => e.IdPropiedad, "IX_LNKCOLIND_IDPROP");

            entity.Property(e => e.AccesoPrincipal).HasColumnName("Acceso_Principal");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.LongitudFrente).HasColumnName("Longitud_Frente");
            entity.Property(e => e.RefRevestimientoCalzada).HasColumnName("Ref_Revestimiento_Calzada");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.LnkPropiedadesColindancia)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_Propiedades_Coli");

            entity.HasOne(d => d.IdPropiedadNavigation).WithMany(p => p.LnkPropiedadesColindancia)
                .HasForeignKey(d => d.IdPropiedad)
                .HasConstraintName("FK_LNK_Propiedades_Colindancias_PD_Propiedades");

            entity.HasOne(d => d.IdViaNavigation).WithMany(p => p.LnkPropiedadesColindancia)
                .HasForeignKey(d => d.IdVia)
                .HasConstraintName("FK_LNK_Propiedades_Colindancias_MZ_Vias_Lugares");

            entity.HasOne(d => d.RefRevestimientoCalzadaNavigation).WithMany(p => p.LnkPropiedadesColindancia)
                .HasForeignKey(d => d.RefRevestimientoCalzada)
                .HasConstraintName("FK_Ref_Revestimiento_Calzada_P");
        });

        modelBuilder.Entity<LnkPropiedadesPropietario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LNKPropiedadesPropietarios");

            entity.ToTable("LNK_Propiedades_Propietarios", tb =>
                {
                    tb.HasTrigger("TD_LNK_Propiedades_Propietario");
                    tb.HasTrigger("TI_LNK_Propiedades_Propietario");
                    tb.HasTrigger("TU_LNK_Propiedades_Propietario");
                });

            entity.HasIndex(e => e.IdPropiedad, "IX_LNKPROPIET_IDPROP");

            entity.Property(e => e.Asiento)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaInscripciOn)
                .HasColumnType("datetime")
                .HasColumnName("FechaInscripciON");
            entity.Property(e => e.Fechadquisicion).HasColumnType("datetime");
            entity.Property(e => e.Finca)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Folio)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Nap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("NAP");
            entity.Property(e => e.Tomo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.LnkPropiedadesPropietarios)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_Propiedades_Prop");

            entity.HasOne(d => d.IdPropiedadNavigation).WithMany(p => p.LnkPropiedadesPropietarios)
                .HasForeignKey(d => d.IdPropiedad)
                .HasConstraintName("FK_LNK_Propiedades_Propietarios_PD_Propiedades");
        });

        modelBuilder.Entity<LogMigracion>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("LogMigracion", "BITACORAS");

            entity.Property(e => e.CodigoSiscat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Mensaje)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<MzBarrio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Barrios");

            entity.ToTable("MZ_Barrios", tb =>
                {
                    tb.HasTrigger("TD_MZ_Barrios");
                    tb.HasTrigger("TI_MZ_Barrios");
                    tb.HasTrigger("TU_MZ_Barrios");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaGrafico).HasColumnType("date");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.NombreAbreviado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RefTipoBarrio).HasColumnName("Ref_TipoBarrio");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.MzBarrios)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_MZ_Barrios");

            entity.HasOne(d => d.RefTipoBarrioNavigation).WithMany(p => p.MzBarrios)
                .HasForeignKey(d => d.RefTipoBarrio)
                .HasConstraintName("FK_Ref_TipoBarrio_MZ_Barrios");
        });

        modelBuilder.Entity<MzManzana>(entity =>
        {
            entity.ToTable("MZ_Manzanas", tb =>
                {
                    tb.HasTrigger("TD_MZ_Manzanas");
                    tb.HasTrigger("TI_MZ_Manzanas");
                    tb.HasTrigger("TU_MZ_Manzanas");
                });

            entity.HasIndex(e => e.CodigoSisCat, "IX_MANZANA_CODSISCAT");

            entity.HasIndex(e => e.CodigoSisCat, "IX_MZMANZ_CODIGO");

            entity.Property(e => e.AreaMinima).HasColumnName("Area_Minima");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FactorOcupacionSuelo).HasColumnName("Factor_Ocupacion_Suelo");
            entity.Property(e => e.FactorOcupacionTotal).HasColumnName("Factor_Ocupacion_Total");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaDelineado).HasColumnType("date");
            entity.Property(e => e.FechaGrafico).HasColumnType("date");
            entity.Property(e => e.IdOperadorGrafico).HasColumnName("IdOperador_Grafico");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdBarrioNavigation).WithMany(p => p.MzManzanas)
                .HasForeignKey(d => d.IdBarrio)
                .HasConstraintName("FK_MZ_Manzanas_MZ_Barrios");

            entity.HasOne(d => d.IdDelineadorNavigation).WithMany(p => p.MzManzanas)
                .HasForeignKey(d => d.IdDelineador)
                .HasConstraintName("FK_IdDelineador_MZ_Manzanas");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.MzManzanas)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_MZ_Manzanas");

            entity.HasOne(d => d.IdOperadorGraficoNavigation).WithMany(p => p.MzManzanas)
                .HasForeignKey(d => d.IdOperadorGrafico)
                .HasConstraintName("FK_IdOperador_Grafico_MZ_Manza");
        });

        modelBuilder.Entity<MzMejorasVia>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_MejorasVias");

            entity.ToTable("MZ_MejorasVias", tb =>
                {
                    tb.HasTrigger("TD_MZ_MejorasVias");
                    tb.HasTrigger("TI_MZ_MejorasVias");
                    tb.HasTrigger("TU_MZ_MejorasVias");
                });

            entity.Property(e => e.AnnoConstruccion).HasColumnName("Anno_Construccion");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RefCalidad).HasColumnName("Ref_Calidad");
            entity.Property(e => e.RefMejora).HasColumnName("Ref_Mejora");
        });

        modelBuilder.Entity<MzUsosPermitido>(entity =>
        {
            entity.ToTable("MZ_Usos_Permitidos", tb =>
                {
                    tb.HasTrigger("TD_MZ_Usos_Permitidos");
                    tb.HasTrigger("TI_MZ_Usos_Permitidos");
                    tb.HasTrigger("TU_MZ_Usos_Permitidos");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.RefUsoPermitido).HasColumnName("Ref_UsoPermitido");
        });

        modelBuilder.Entity<MzViasLugare>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ViasLugares");

            entity.ToTable("MZ_Vias_Lugares", tb =>
                {
                    tb.HasTrigger("TD_MZ_Vias_Lugares");
                    tb.HasTrigger("TI_MZ_Vias_Lugares");
                    tb.HasTrigger("TU_MZ_Vias_Lugares");
                });

            entity.HasIndex(e => e.CodigoSisCat, "IX_VIAS_CODSISCAT");

            entity.Property(e => e.AlturaFachada).HasColumnName("Altura_Fachada");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaDelineado).HasColumnType("date");
            entity.Property(e => e.FechaGrafico).HasColumnType("date");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.FrenteMinimo).HasColumnName("Frente_Minimo");
            entity.Property(e => e.IdOperadorGrafico).HasColumnName("IdOperador_Grafico");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Orientacion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RedAgua).HasColumnName("Red_Agua");
            entity.Property(e => e.RedAlcantarillado).HasColumnName("Red_Alcantarillado");
            entity.Property(e => e.RedElectrica).HasColumnName("Red_Electrica");
            entity.Property(e => e.RedPluvial).HasColumnName("Red_Pluvial");
            entity.Property(e => e.RedTelefonica).HasColumnName("Red_Telefonica");
            entity.Property(e => e.RefAcabadoAcera).HasColumnName("Ref_Acabado_Acera");
            entity.Property(e => e.RefAcabadoCalle).HasColumnName("Ref_Acabado_Calle");
            entity.Property(e => e.RefAccesibilidad).HasColumnName("Ref_Accesibilidad");
            entity.Property(e => e.RefEstadoVia).HasColumnName("Ref_Estado_Via");
            entity.Property(e => e.RefTipoVia).HasColumnName("Ref_Tipo_Via");
            entity.Property(e => e.RefZonaValor12).HasColumnName("Ref_ZonaValor_12");
            entity.Property(e => e.RetiroFachada).HasColumnName("Retiro_Fachada");
            entity.Property(e => e.Sentido)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ServicioAlumbradoPublico).HasColumnName("Servicio_Alumbrado_Publico");
            entity.Property(e => e.ServicioContraIncendios).HasColumnName("Servicio_Contra_Incendios");
            entity.Property(e => e.ServicioLimpiezaCalles).HasColumnName("Servicio_Limpieza_Calles");
            entity.Property(e => e.ServicioRecogidaBasura).HasColumnName("Servicio_Recogida_Basura");
            entity.Property(e => e.ServicioTransporteMasivo).HasColumnName("Servicio_Transporte_Masivo");

            entity.HasOne(d => d.IdDelineadorNavigation).WithMany(p => p.MzViasLugares)
                .HasForeignKey(d => d.IdDelineador)
                .HasConstraintName("FK_IdDelineador_MZ_Vias_Lugare");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.MzViasLugares)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_MZ_Vias_Lugares");

            entity.HasOne(d => d.IdOperadorGraficoNavigation).WithMany(p => p.MzViasLugares)
                .HasForeignKey(d => d.IdOperadorGrafico)
                .HasConstraintName("FK_IdOperador_Grafico_MZ_Vias_");

            entity.HasOne(d => d.IdValuadorNavigation).WithMany(p => p.MzViasLugares)
                .HasForeignKey(d => d.IdValuador)
                .HasConstraintName("FK_IdValuador_MZ_Vias_Lugares");

            entity.HasOne(d => d.RefAcabadoAceraNavigation).WithMany(p => p.MzViasLugares)
                .HasForeignKey(d => d.RefAcabadoAcera)
                .HasConstraintName("FK_Ref_Acabado_Acera_MZ_Vias_L");

            entity.HasOne(d => d.RefAcabadoCalleNavigation).WithMany(p => p.MzViasLugares)
                .HasForeignKey(d => d.RefAcabadoCalle)
                .HasConstraintName("FK_Ref_Acabado_Calle_MZ_Vias_L");

            entity.HasOne(d => d.RefAccesibilidadNavigation).WithMany(p => p.MzViasLugares)
                .HasForeignKey(d => d.RefAccesibilidad)
                .HasConstraintName("FK_Ref_Accesibilidad_MZ_Vias_L");

            entity.HasOne(d => d.RefEstadoViaNavigation).WithMany(p => p.MzViasLugares)
                .HasForeignKey(d => d.RefEstadoVia)
                .HasConstraintName("FK_Ref_Estado_Via_MZ_Vias_Luga");

            entity.HasOne(d => d.RefTipoViaNavigation).WithMany(p => p.MzViasLugares)
                .HasForeignKey(d => d.RefTipoVia)
                .HasConstraintName("FK_Ref_Tipo_Via_MZ_Vias_Lugare");

            entity.HasOne(d => d.RefZonaValor12Navigation).WithMany(p => p.MzViasLugares)
                .HasForeignKey(d => d.RefZonaValor12)
                .HasConstraintName("FK_Ref_ZonaValor_12_MZ_Vias_Lu");
        });

        modelBuilder.Entity<OprDelineadore>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Delineadores");

            entity.ToTable("OPR_Delineadores");

            entity.Property(e => e.Cargo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaAlta)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Alta");
            entity.Property(e => e.FechaBaja)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Baja");
            entity.Property(e => e.Idrole).HasColumnName("IDROLE");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Siglas)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.OprDelineadores)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_OPR_Delineadores");
        });

        modelBuilder.Entity<OprOperadoresAlfanumerico>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Alfanumericos");

            entity.ToTable("OPR_Operadores_Alfanumericos");

            entity.Property(e => e.AlfaConnectionString)
                .HasMaxLength(500)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Alfa_ConnectionString");
            entity.Property(e => e.DefAnnoFiscal).HasColumnName("Def_AnnoFiscal");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaAlta).HasColumnType("date");
            entity.Property(e => e.FechaBaja).HasColumnType("date");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Password).HasMaxLength(256);
            entity.Property(e => e.Permisos).HasMaxLength(512);
            entity.Property(e => e.Siglas)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.WindowsUserKey)
                .HasMaxLength(300)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.WindowsUserName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<OprOperadoresGrafico>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_OpGraficos");

            entity.ToTable("OPR_Operadores_Graficos");

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaAlta).HasColumnType("date");
            entity.Property(e => e.FechaBaja).HasColumnType("date");
            entity.Property(e => e.Idrole).HasColumnName("IDROLE");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Siglas)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.OprOperadoresGraficos)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_OPR_Operadores_G");
        });

        modelBuilder.Entity<OprSupervisore>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Supervisores");

            entity.ToTable("OPR_SUPERVISORES");

            entity.Property(e => e.Cargo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaAlta)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Alta");
            entity.Property(e => e.FechaBaja)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Baja");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Siglas)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<OprValuadore>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Valuadores");

            entity.ToTable("OPR_Valuadores");

            entity.Property(e => e.Cargo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.FechaBaja).HasColumnType("datetime");
            entity.Property(e => e.Idrole).HasColumnName("IDROLE");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Siglas)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.OprValuadores)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_OPR_Valuadores");
        });

        modelBuilder.Entity<PcPropietariosContribuyente>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PC_PropietariosContribuyentes", "MIGRACION");

            entity.Property(e => e.ApartadoPostal)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Apartado_Postal");
            entity.Property(e => e.ApellidoCasada)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Cedula)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CedulaApoderado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cedula_Apoderado");
            entity.Property(e => e.CodigoPropietario)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CodigoRecaudacion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Codigo_Recaudacion");
            entity.Property(e => e.Contribuyente)
                .HasMaxLength(803)
                .IsUnicode(false)
                .HasColumnName("_contribuyente");
            entity.Property(e => e.DocumentoPoder)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Documento_Poder");
            entity.Property(e => e.DomicilioFiscal)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("Domicilio_Fiscal");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMail");
            entity.Property(e => e.Fax)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaDelineacion).HasColumnType("date");
            entity.Property(e => e.FechaGrafico).HasColumnType("date");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.IdOperadorGrafico).HasColumnName("IdOperador_Grafico");
            entity.Property(e => e.NombreApoderado)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Nombre_Apoderado");
            entity.Property(e => e.NumeroInss)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NumeroINSS");
            entity.Property(e => e.PrimerApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.PrimerNombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.RefCiudad).HasColumnName("Ref_Ciudad");
            entity.Property(e => e.RefMunicipio).HasColumnName("Ref_Municipio");
            entity.Property(e => e.RefPersoneria).HasColumnName("Ref_Personeria");
            entity.Property(e => e.Ruc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RUC");
            entity.Property(e => e.SegundoApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SegundoNombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Telefonos)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PdBienesComune>(entity =>
        {
            entity.ToTable("PD_BienesComunes", tb =>
                {
                    tb.HasTrigger("TD_PD_BienesComunes");
                    tb.HasTrigger("TI_PD_BienesComunes");
                    tb.HasTrigger("TU_PD_BienesComunes");
                });

            entity.Property(e => e.CodigoBcc)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("CodigoBCC");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.RefFactorDistribucion).HasColumnName("REF_FactorDistribucion");
            entity.Property(e => e.SuperficieCartografica).HasColumnName("Superficie_Cartografica");
            entity.Property(e => e.SuperficieEdificada).HasColumnName("Superficie_Edificada");

            entity.HasOne(d => d.IdPropiedadNavigation).WithMany(p => p.PdBienesComunes)
                .HasForeignKey(d => d.IdPropiedad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PD_BienesComunes_PD_Propiedades");
        });

        modelBuilder.Entity<PdCodigosExterno>(entity =>
        {
            entity.ToTable("PD_CODIGOS_EXTERNOS", tb =>
                {
                    tb.HasTrigger("TD_PD_CODIGOS_EXTERNOS");
                    tb.HasTrigger("TI_PD_CODIGOS_EXTERNOS");
                    tb.HasTrigger("TU_PD_CODIGOS_EXTERNOS");
                });

            entity.Property(e => e.Codigo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Estado)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(500)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Origen)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<PdDatosTerreno>(entity =>
        {
            entity.HasKey(e => e.IdPropiedad).HasName("PK_PDDatosFisicos");

            entity.ToTable("PD_DatosTerreno");

            entity.Property(e => e.IdPropiedad).ValueGeneratedNever();
            entity.Property(e => e.Cbudirecto).HasColumnName("CBUDirecto");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FrenteCalle).HasColumnName("Frente_Calle");
            entity.Property(e => e.LongitudFachada).HasColumnName("Longitud_Fachada");
            entity.Property(e => e.LongitudFondo).HasColumnName("Longitud_Fondo");
            entity.Property(e => e.RefDisponibilidadAgua337).HasColumnName("Ref_DisponibilidadAgua_337");
            entity.Property(e => e.RefDrenaje305).HasColumnName("Ref_Drenaje_305");
            entity.Property(e => e.RefForma303).HasColumnName("Ref_Forma_303");
            entity.Property(e => e.RefGrupoValorUniforme).HasColumnName("Ref_GrupoValorUniforme");
            entity.Property(e => e.RefNivel306).HasColumnName("Ref_Nivel_306");
            entity.Property(e => e.RefPoligonoValor).HasColumnName("Ref_PoligonoValor");
            entity.Property(e => e.RefRendimiento338).HasColumnName("Ref_Rendimiento_338");
            entity.Property(e => e.RefTecnologia339).HasColumnName("Ref_Tecnologia_339");
            entity.Property(e => e.RefTipoValoracion).HasColumnName("Ref_TipoValoracion");
            entity.Property(e => e.RefTopografia304).HasColumnName("Ref_Topografia_304");
            entity.Property(e => e.SuperficieCartografica).HasColumnName("Superficie_Cartografica");
            entity.Property(e => e.SuperficieCompartidaPh).HasColumnName("SuperficieCompartidaPH");
            entity.Property(e => e.SuperficieEdificada).HasColumnName("Superficie_Edificada");
            entity.Property(e => e.SuperficieLegal).HasColumnName("Superficie_Legal");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.PdDatosTerrenos)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_PD_DatosTerreno");

            entity.HasOne(d => d.IdPropiedadNavigation).WithOne(p => p.PdDatosTerreno)
                .HasForeignKey<PdDatosTerreno>(d => d.IdPropiedad)
                .HasConstraintName("FK_PD_DatosTerreno_Propiedades");

            entity.HasOne(d => d.RefDisponibilidadAgua337Navigation).WithMany(p => p.PdDatosTerrenos)
                .HasForeignKey(d => d.RefDisponibilidadAgua337)
                .HasConstraintName("FK_Ref_DisponAgua_PDFisicos");

            entity.HasOne(d => d.RefDrenaje305Navigation).WithMany(p => p.PdDatosTerrenos)
                .HasForeignKey(d => d.RefDrenaje305)
                .HasConstraintName("FK_REF_Accesibilidad349_PD_Terreno");

            entity.HasOne(d => d.RefDrenaje3051).WithMany(p => p.PdDatosTerrenos)
                .HasForeignKey(d => d.RefDrenaje305)
                .HasConstraintName("FK_PD_DatosTerreno_REF_Drenaje_305");

            entity.HasOne(d => d.RefForma303Navigation).WithMany(p => p.PdDatosTerrenos)
                .HasForeignKey(d => d.RefForma303)
                .HasConstraintName("FK_REF_FORMA_303_PD_FISICOS");

            entity.HasOne(d => d.RefGrupoValorUniformeNavigation).WithMany(p => p.PdDatosTerrenos)
                .HasForeignKey(d => d.RefGrupoValorUniforme)
                .HasConstraintName("FK_PD_DatosTerreno_REF_GruposValorUniforme");

            entity.HasOne(d => d.RefNivel306Navigation).WithMany(p => p.PdDatosTerrenos)
                .HasForeignKey(d => d.RefNivel306)
                .HasConstraintName("FK_Ref_Nivel_306_PD_Fisicos");

            entity.HasOne(d => d.RefPoligonoValorNavigation).WithMany(p => p.PdDatosTerrenos)
                .HasForeignKey(d => d.RefPoligonoValor)
                .HasConstraintName("FK_PD_Fisicos_REF_ZV70");

            entity.HasOne(d => d.RefTecnologia339Navigation).WithMany(p => p.PdDatosTerrenos)
                .HasForeignKey(d => d.RefTecnologia339)
                .HasConstraintName("FK_Ref_Tecnologia_PDFisicos");

            entity.HasOne(d => d.RefTipoValoracionNavigation).WithMany(p => p.PdDatosTerrenos)
                .HasForeignKey(d => d.RefTipoValoracion)
                .HasConstraintName("FK_Ref_TipoValor_PD_Fisicos");

            entity.HasOne(d => d.RefTopografia304Navigation).WithMany(p => p.PdDatosTerrenos)
                .HasForeignKey(d => d.RefTopografia304)
                .HasConstraintName("FK_Ref_Topografia_PDFisicos");
        });

        modelBuilder.Entity<PdExencionesTributaria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PDExencionesTributarias");

            entity.ToTable("PD_ExencionesTributarias", tb =>
                {
                    tb.HasTrigger("TD_PD_ExencionesTributarias");
                    tb.HasTrigger("TI_PD_ExencionesTributarias");
                    tb.HasTrigger("TU_PD_ExencionesTributarias");
                });

            entity.HasIndex(e => e.IdPropiedad, "IX_PDEXEN_IDPROP");

            entity.HasIndex(e => e.RefBeneficio, "IX_PD_EXENCIONES_REF_BENEFICIO");

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaFinBeneficio)
                .HasColumnType("date")
                .HasColumnName("Fecha_Fin_Beneficio");
            entity.Property(e => e.PorcientoBeneficio).HasColumnName("Porciento_Beneficio");
            entity.Property(e => e.RefBeneficio).HasColumnName("Ref_Beneficio");
            entity.Property(e => e.Resolucion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.PdExencionesTributaria)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_PD_ExencionesTri");

            entity.HasOne(d => d.IdPropiedadNavigation).WithMany(p => p.PdExencionesTributaria)
                .HasForeignKey(d => d.IdPropiedad)
                .HasConstraintName("FK_PD_ExencionesTributarias_PD_Propiedades");

            entity.HasOne(d => d.RefBeneficioNavigation).WithMany(p => p.PdExencionesTributaria)
                .HasForeignKey(d => d.RefBeneficio)
                .HasConstraintName("FK_Ref_Beneficio_PD_Exenciones");
        });

        modelBuilder.Entity<PdHistoriaDetalle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PDHistoriaDetalle");

            entity.ToTable("PD_HistoriaDetalle", tb =>
                {
                    tb.HasTrigger("TD_PD_HistoriaDetalle");
                    tb.HasTrigger("TI_PD_HistoriaDetalle");
                    tb.HasTrigger("TU_PD_HistoriaDetalle");
                });

            entity.Property(e => e.CodigoSisCatOrigen)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.IdPropiedadOrigenNavigation).WithMany(p => p.PdHistoriaDetalles)
                .HasForeignKey(d => d.IdPropiedadOrigen)
                .HasConstraintName("FK_PD_HistoriaDetalle_PD_Propiedades");

            entity.HasOne(d => d.IdTransaccionNavigation).WithMany(p => p.PdHistoriaDetalles)
                .HasForeignKey(d => d.IdTransaccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PD_HistoriaDetalle_PD_Historia");
        });

        modelBuilder.Entity<PdHistorium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PDHistoria");

            entity.ToTable("PD_Historia", tb =>
                {
                    tb.HasTrigger("TD_PD_Historia");
                    tb.HasTrigger("TI_PD_Historia");
                    tb.HasTrigger("TU_PD_Historia");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.IdTransaccionIneter).HasColumnName("IdTransaccionINETER");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(500)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdPropiedadNavigation).WithMany(p => p.PdHistoria)
                .HasForeignKey(d => d.IdPropiedad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PD_Historia_PD_Propiedades");
        });

        modelBuilder.Entity<PdMaquinaria>(entity =>
        {
            entity.ToTable("PD_Maquinarias", tb =>
                {
                    tb.HasTrigger("TD_PD_Maquinarias");
                    tb.HasTrigger("TI_PD_Maquinarias");
                    tb.HasTrigger("TU_PD_Maquinarias");
                });

            entity.HasIndex(e => e.IdPropiedad, "IX_PDMAQ_IDPROP");

            entity.Property(e => e.AnnoInstalacion).HasColumnName("Anno_Instalacion");
            entity.Property(e => e.AnnoRefaccion).HasColumnName("Anno_Refaccion");
            entity.Property(e => e.Capacidad)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.FuenteEnergia)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Fuente_Energia");
            entity.Property(e => e.IdBcc).HasColumnName("IdBCC");
            entity.Property(e => e.Marca)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.MesInstalacion).HasColumnName("Mes_Instalacion");
            entity.Property(e => e.MesRefaccion).HasColumnName("Mes_Refaccion");
            entity.Property(e => e.Modelo)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.NumeroSerie)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Numero_Serie");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.PorcientoRefaccion).HasColumnName("Porciento_Refaccion");
            entity.Property(e => e.RefEstado).HasColumnName("Ref_Estado");
            entity.Property(e => e.RefMoneda).HasColumnName("REF_Moneda");
            entity.Property(e => e.VidaUtil).HasColumnName("Vida_Util");

            entity.HasOne(d => d.IdBccNavigation).WithMany(p => p.PdMaquinaria)
                .HasForeignKey(d => d.IdBcc)
                .HasConstraintName("FK_PD_Maquinarias_PD_BienesComunes");

            entity.HasOne(d => d.IdEdificacionNavigation).WithMany(p => p.PdMaquinaria)
                .HasForeignKey(d => d.IdEdificacion)
                .HasConstraintName("FK_PD_Maquinarias_ED_Edificaciones");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.PdMaquinaria)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_PD_Maquinarias");

            entity.HasOne(d => d.IdPropiedadNavigation).WithMany(p => p.PdMaquinaria)
                .HasForeignKey(d => d.IdPropiedad)
                .HasConstraintName("FK_PD_Maquinarias_PD_Propiedades");

            entity.HasOne(d => d.IdValuadorNavigation).WithMany(p => p.PdMaquinaria)
                .HasForeignKey(d => d.IdValuador)
                .HasConstraintName("FK_IdValuador_PD_Maquinarias");

            entity.HasOne(d => d.RefEstadoNavigation).WithMany(p => p.PdMaquinaria)
                .HasForeignKey(d => d.RefEstado)
                .HasConstraintName("FK_PD_Maquinarias_REF_Estado");

            entity.HasOne(d => d.RefMonedaNavigation).WithMany(p => p.PdMaquinaria)
                .HasForeignKey(d => d.RefMoneda)
                .HasConstraintName("FK_MaqMoneda");
        });

        modelBuilder.Entity<PdMejora>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_MejorasTerreno");

            entity.ToTable("PD_Mejoras", tb =>
                {
                    tb.HasTrigger("TD_PD_Mejoras");
                    tb.HasTrigger("TI_PD_Mejoras");
                    tb.HasTrigger("TU_PD_Mejoras");
                });

            entity.HasIndex(e => e.IdPropiedad, "IX_PDMEJOTER_IDPROP");

            entity.Property(e => e.AnnoConstruccion).HasColumnName("Anno_Construccion");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.IdBcc).HasColumnName("IdBCC");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RefCalidad).HasColumnName("Ref_Calidad");
            entity.Property(e => e.RefMejora).HasColumnName("Ref_Mejora");

            entity.HasOne(d => d.IdBccNavigation).WithMany(p => p.PdMejoras)
                .HasForeignKey(d => d.IdBcc)
                .HasConstraintName("FK_PD_Mejoras_PD_BienesComunes");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.PdMejoras)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_PD_Mejoras");

            entity.HasOne(d => d.IdPropiedadNavigation).WithMany(p => p.PdMejoras)
                .HasForeignKey(d => d.IdPropiedad)
                .HasConstraintName("FK_PD_Mejoras_PD_Propiedades");

            entity.HasOne(d => d.IdValuadorNavigation).WithMany(p => p.PdMejoras)
                .HasForeignKey(d => d.IdValuador)
                .HasConstraintName("FK_PD_Mejoras_OPR_Valuadores");

            entity.HasOne(d => d.RefCalidadNavigation).WithMany(p => p.PdMejoras)
                .HasForeignKey(d => d.RefCalidad)
                .HasConstraintName("FK_Ref_Calidad_PD_Mejoras");

            entity.HasOne(d => d.RefMejoraNavigation).WithMany(p => p.PdMejoras)
                .HasForeignKey(d => d.RefMejora)
                .HasConstraintName("FK_PDMejoras_REFMejorasTerreno");
        });

        modelBuilder.Entity<PdParticionesRurale>(entity =>
        {
            entity.ToTable("PD_ParticionesRurales", tb =>
                {
                    tb.HasTrigger("TD_PD_ParticionesRurales");
                    tb.HasTrigger("TI_PD_ParticionesRurales");
                    tb.HasTrigger("TU_PD_ParticionesRurales");
                });

            entity.Property(e => e.Cbudirecto).HasColumnName("CBUDirecto");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaDelineacion).HasColumnType("date");
            entity.Property(e => e.FechaGrafico).HasColumnType("date");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RefAccesibilidad340).HasColumnName("Ref_Accesibilidad_340");
            entity.Property(e => e.RefCodigoZv308).HasColumnName("Ref_CodigoZV_308");
            entity.Property(e => e.RefDisponibilidadAgua337).HasColumnName("Ref_DisponibilidadAgua_337");
            entity.Property(e => e.RefGruposValoriforme).HasColumnName("REF_GruposValoriforme");
            entity.Property(e => e.RefInfraestructura341).HasColumnName("Ref_Infraestructura_341");
            entity.Property(e => e.RefRendimiento338).HasColumnName("Ref_Rendimiento_338");
            entity.Property(e => e.RefTecnologia339).HasColumnName("Ref_Tecnologia_339");
            entity.Property(e => e.RefTipoHuertasPotreros342).HasColumnName("Ref_TipoHuertasPotreros_342");
            entity.Property(e => e.RefTopografia304).HasColumnName("Ref_Topografia_304");

            entity.HasOne(d => d.IdPropiedadNavigation).WithMany(p => p.PdParticionesRurales)
                .HasForeignKey(d => d.IdPropiedad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PD_ParticionesRurales_PD_Propiedades");

            entity.HasOne(d => d.RefAccesibilidad340Navigation).WithMany(p => p.PdParticionesRurales)
                .HasForeignKey(d => d.RefAccesibilidad340)
                .HasConstraintName("FK_PD_ParticionesRurales_REF_Accesibilidad_Terreno_340");

            entity.HasOne(d => d.RefCodigoZv308Navigation).WithMany(p => p.PdParticionesRurales)
                .HasForeignKey(d => d.RefCodigoZv308)
                .HasConstraintName("FK_PD_ParticionesRurales_REF_Zonas_Valor_12");

            entity.HasOne(d => d.RefDisponibilidadAgua337Navigation).WithMany(p => p.PdParticionesRurales)
                .HasForeignKey(d => d.RefDisponibilidadAgua337)
                .HasConstraintName("FK_PD_ParticionesRurales_REF_Disponibilidad_Agua_337");

            entity.HasOne(d => d.RefGruposValoriformeNavigation).WithMany(p => p.PdParticionesRurales)
                .HasForeignKey(d => d.RefGruposValoriforme)
                .HasConstraintName("FK_PD_ParticionesRurales_REF_GruposValorUniforme");

            entity.HasOne(d => d.RefInfraestructura341Navigation).WithMany(p => p.PdParticionesRurales)
                .HasForeignKey(d => d.RefInfraestructura341)
                .HasConstraintName("FK_PD_ParticionesRurales_REF_Infraestructura_341");

            entity.HasOne(d => d.RefTecnologia339Navigation).WithMany(p => p.PdParticionesRurales)
                .HasForeignKey(d => d.RefTecnologia339)
                .HasConstraintName("FK_PD_ParticionesRurales_REF_Aptitud_Suelo_339");

            entity.HasOne(d => d.RefTipoHuertasPotreros342Navigation).WithMany(p => p.PdParticionesRurales)
                .HasForeignKey(d => d.RefTipoHuertasPotreros342)
                .HasConstraintName("FK_PD_ParticionesRurales_REF_Huertas_Potreros_342");

            entity.HasOne(d => d.RefTopografia304Navigation).WithMany(p => p.PdParticionesRurales)
                .HasForeignKey(d => d.RefTopografia304)
                .HasConstraintName("FK_PD_ParticionesRurales_REF_Topografia_304");
        });

        modelBuilder.Entity<PdPropiedade>(entity =>
        {
            entity.ToTable("PD_Propiedades");

            entity.HasIndex(e => e.DireccionComun, "IX_DIERCCION");

            entity.HasIndex(e => e.CodigoSisCat, "IX_PDPropiedades_CodSisCat");

            entity.Property(e => e.Bloque)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CodigoSisCatScn4)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("CodigoSisCat_SCN4");
            entity.Property(e => e.DireccionComun)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Direccion_Comun");
            entity.Property(e => e.DireccionNormalizada)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Direccion_Normalizada");
            entity.Property(e => e.EsComercial).HasColumnName("esComercial");
            entity.Property(e => e.EsIndemnizacion).HasColumnName("esIndemnizacion");
            entity.Property(e => e.EsResidencial).HasColumnName("esResidencial");
            entity.Property(e => e.EsTramite).HasColumnName("esTramite");
            entity.Property(e => e.EsUrbano).HasColumnName("esUrbano");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaDelineacion).HasColumnType("date");
            entity.Property(e => e.FechaGrafico).HasColumnType("date");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.IdOperadorGrafico).HasColumnName("IdOperador_Grafico");
            entity.Property(e => e.Local)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.LocalizacionGoogleMaps)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ManzanaUrbanizador)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Modulo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Mpineter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("MPIneter");
            entity.Property(e => e.Nap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NAP");
            entity.Property(e => e.Ncineter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("NCIneter");
            entity.Property(e => e.NombrePopularRazonComercial)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.NumTramite)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ObservacionesAlContribuyente)
                .HasMaxLength(400)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ObservacionesInternas)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Planta)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.PropietarioDescripcion)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RefConceptoAvaluo).HasColumnName("Ref_ConceptoAvaluo");
            entity.Property(e => e.RefEstado).HasColumnName("REF_Estado");
            entity.Property(e => e.RefOrigenAvaluo).HasColumnName("Ref_Origen_Avaluo");
            entity.Property(e => e.RefUsoPredominante).HasColumnName("Ref_UsoPredominante");
            entity.Property(e => e.RegimenPh).HasColumnName("RegimenPH");
            entity.Property(e => e.SujetoPasivoDescripcion)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Vivienda)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdEdificacionMatrizNavigation).WithMany(p => p.PdPropiedades)
                .HasForeignKey(d => d.IdEdificacionMatriz)
                .HasConstraintName("FK_IdEdificacionMatriz_PD_Prop");

            entity.HasOne(d => d.IdPropiedadMatrizNavigation).WithMany(p => p.InverseIdPropiedadMatrizNavigation)
                .HasForeignKey(d => d.IdPropiedadMatriz)
                .HasConstraintName("FK_IDPROPIEDADMATRIZ_PD_PROPIE");
        });

        modelBuilder.Entity<PdReplStatement>(entity =>
        {
            entity.ToTable("PD_REPL_STATEMENTS", "BITACORAS");

            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.IdSesion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Sqlreplicado)
                .HasMaxLength(4000)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SQLReplicado");
        });

        modelBuilder.Entity<PdUpdateLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PropiedadesTrackTable");

            entity.ToTable("PD_UPDATE_LOGS", "BITACORAS");

            entity.Property(e => e.Columnas)
                .HasMaxLength(6000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Entidad)
                .HasMaxLength(150)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.IdSesion)
                .HasMaxLength(150)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Modificacion)
                .HasMaxLength(150)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<RefAcabadoAceras9>(entity =>
        {
            entity.ToTable("REF_Acabado_Aceras_9", tb =>
                {
                    tb.HasTrigger("TD_REF_Acabado_Aceras_9");
                    tb.HasTrigger("TI_REF_Acabado_Aceras_9");
                    tb.HasTrigger("TU_REF_Acabado_Aceras_9");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefAcabadoAceras9s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Acabado_Acer");
        });

        modelBuilder.Entity<RefAcabadosParedes319>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Acabados_Paredes_32");

            entity.ToTable("REF_Acabados_Paredes_319", tb =>
                {
                    tb.HasTrigger("TD_REF_Acabados_Paredes_319");
                    tb.HasTrigger("TI_REF_Acabados_Paredes_319");
                    tb.HasTrigger("TU_REF_Acabados_Paredes_319");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefAcabadosParedes319s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Acabados_Par");
        });

        modelBuilder.Entity<RefAccesibilidadTerreno340>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Accesibilidad_Terreno");

            entity.ToTable("REF_Accesibilidad_Terreno_340", tb =>
                {
                    tb.HasTrigger("TD_REF_Accesibilidad_Terreno_3");
                    tb.HasTrigger("TI_REF_Accesibilidad_Terreno_3");
                    tb.HasTrigger("TU_REF_Accesibilidad_Terreno_3");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefAccesibilidadTerreno340s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_REF_Accesibilidad_OpAlfa");
        });

        modelBuilder.Entity<RefAccesibilidadVias6>(entity =>
        {
            entity.ToTable("REF_Accesibilidad_Vias_6", tb =>
                {
                    tb.HasTrigger("TD_REF_Accesibilidad_Vias_6");
                    tb.HasTrigger("TI_REF_Accesibilidad_Vias_6");
                    tb.HasTrigger("TU_REF_Accesibilidad_Vias_6");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefAccesibilidadVias6s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Accesibilida");
        });

        modelBuilder.Entity<RefAlturaEdificacion312>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Altura_Edificacion_65");

            entity.ToTable("REF_Altura_Edificacion_312", tb =>
                {
                    tb.HasTrigger("TD_REF_Altura_Edificacion_312");
                    tb.HasTrigger("TI_REF_Altura_Edificacion_312");
                    tb.HasTrigger("TU_REF_Altura_Edificacion_312");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefAlturaEdificacion312s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Altura_Edifi");
        });

        modelBuilder.Entity<RefAptitudSuelo339>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Aptitud_Suelo_55");

            entity.ToTable("REF_Aptitud_Suelo_339", tb =>
                {
                    tb.HasTrigger("TD_REF_Aptitud_Suelo_339");
                    tb.HasTrigger("TI_REF_Aptitud_Suelo_339");
                    tb.HasTrigger("TU_REF_Aptitud_Suelo_339");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefAptitudSuelo339s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Aptitud_Suel");
        });

        modelBuilder.Entity<RefArquitectura311>(entity =>
        {
            entity.ToTable("REF_Arquitectura311", tb =>
                {
                    tb.HasTrigger("TD_REF_Arquitectura311");
                    tb.HasTrigger("TI_REF_Arquitectura311");
                    tb.HasTrigger("TU_REF_Arquitectura311");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefArquitectura311s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOper_REF_Arquit");
        });

        modelBuilder.Entity<RefArtefactosIluminacion326>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_ArtefactosIluminacion");

            entity.ToTable("REF_ArtefactosIluminacion_326", tb =>
                {
                    tb.HasTrigger("TD_REF_ArtefactosIluminacion_3");
                    tb.HasTrigger("TI_REF_ArtefactosIluminacion_3");
                    tb.HasTrigger("TU_REF_ArtefactosIluminacion_3");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefArtefactosIluminacion326s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_REF_Iluminacion_OpAlfa");
        });

        modelBuilder.Entity<RefCalidadConstruccion314>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Calidad_Construccion_66");

            entity.ToTable("REF_Calidad_Construccion_314", tb =>
                {
                    tb.HasTrigger("TD_REF_Calidad_Construccion_31");
                    tb.HasTrigger("TI_REF_Calidad_Construccion_31");
                    tb.HasTrigger("TU_REF_Calidad_Construccion_31");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefCalidadConstruccion314s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Calidad_Cons");
        });

        modelBuilder.Entity<RefCbuMaquinarias345>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_CBU_Maquinarias_345_0");

            entity.ToTable("REF_CBU_Maquinarias_345", tb =>
                {
                    tb.HasTrigger("TD_REF_CBU_Maquinarias_345");
                    tb.HasTrigger("TI_REF_CBU_Maquinarias_345");
                    tb.HasTrigger("TU_REF_CBU_Maquinarias_345");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefCbuMaquinarias345s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_REF_CBUMaq_OpAlfanumericos");
        });

        modelBuilder.Entity<RefCbuxTipologia32840>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Tipologia_40");

            entity.ToTable("REF_CBUxTipologia_328_40", tb =>
                {
                    tb.HasTrigger("TD_REF_CBUxTipologia_328_40");
                    tb.HasTrigger("TI_REF_CBUxTipologia_328_40");
                    tb.HasTrigger("TU_REF_CBUxTipologia_328_40");
                });

            entity.Property(e => e.Cbu).HasColumnName("CBU");
            entity.Property(e => e.CbuMercado).HasColumnName("CBU_MERCADO");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaValor).HasColumnType("datetime");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefCbuxTipologia32840s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_CBUxTipologi");
        });

        modelBuilder.Entity<RefCieloRaso313>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Cielo_Raso_28");

            entity.ToTable("REF_Cielo_Raso_313", tb =>
                {
                    tb.HasTrigger("TD_REF_Cielo_Raso_313");
                    tb.HasTrigger("TI_REF_Cielo_Raso_313");
                    tb.HasTrigger("TU_REF_Cielo_Raso_313");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefCieloRaso313s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Cielo_Raso_3");
        });

        modelBuilder.Entity<RefCiudades00>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Ciudad");

            entity.ToTable("Ref_Ciudades_0_0", tb =>
                {
                    tb.HasTrigger("TD_Ref_Ciudades_0_0");
                    tb.HasTrigger("TI_Ref_Ciudades_0_0");
                    tb.HasTrigger("TU_Ref_Ciudades_0_0");
                });

            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<RefClaseVia4>(entity =>
        {
            entity.ToTable("REF_Clase_Via_4", tb =>
                {
                    tb.HasTrigger("TD_REF_Clase_Via_4");
                    tb.HasTrigger("TI_REF_Clase_Via_4");
                    tb.HasTrigger("TU_REF_Clase_Via_4");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefClaseVia4s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_REF_Clase_Via_4_OPERADORES");
        });

        modelBuilder.Entity<RefConceptoAvaluo>(entity =>
        {
            entity.ToTable("REF_ConceptoAvaluo", tb =>
                {
                    tb.HasTrigger("TD_REF_ConceptoAvaluo");
                    tb.HasTrigger("TI_REF_ConceptoAvaluo");
                    tb.HasTrigger("TU_REF_ConceptoAvaluo");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefConceptoAvaluos)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOper_ConceptoAvaluo");
        });

        modelBuilder.Entity<RefCubiertaTechos322>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Cubierta_Techos_321_33");

            entity.ToTable("REF_Cubierta_Techos_322", tb =>
                {
                    tb.HasTrigger("TD_REF_Cubierta_Techos_322");
                    tb.HasTrigger("TI_REF_Cubierta_Techos_322");
                    tb.HasTrigger("TU_REF_Cubierta_Techos_322");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefCubiertaTechos322s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Cubierta_Tec");
        });

        modelBuilder.Entity<RefCultivosPermanentes336>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Cultivos_Permanentes");

            entity.ToTable("REF_Cultivos_Permanentes_336", tb =>
                {
                    tb.HasTrigger("TD_REF_Cultivos_Permanentes_33");
                    tb.HasTrigger("TI_REF_Cultivos_Permanentes_33");
                    tb.HasTrigger("TU_REF_Cultivos_Permanentes_33");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefCultivosPermanentes336s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Cultivos_Per");
        });

        modelBuilder.Entity<RefDestinoEdif326>(entity =>
        {
            entity.ToTable("REF_DestinoEdif326", tb =>
                {
                    tb.HasTrigger("TD_REF_DestinoEdif326");
                    tb.HasTrigger("TI_REF_DestinoEdif326");
                    tb.HasTrigger("TU_REF_DestinoEdif326");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefDestinoEdif326s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IDOPERADOR_REF_DESTINO_EDIF");
        });

        modelBuilder.Entity<RefDisponibilidadAgua337>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Disponibilidad_Agua_53");

            entity.ToTable("REF_Disponibilidad_Agua_337", tb =>
                {
                    tb.HasTrigger("TD_REF_Disponibilidad_Agua_337");
                    tb.HasTrigger("TI_REF_Disponibilidad_Agua_337");
                    tb.HasTrigger("TU_REF_Disponibilidad_Agua_337");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefDisponibilidadAgua337s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Disponibilid");
        });

        modelBuilder.Entity<RefDocumentoTenencia334>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Documento_Tenencia_48");

            entity.ToTable("REF_Documento_Tenencia_334", tb =>
                {
                    tb.HasTrigger("TD_REF_Documento_Tenencia_334");
                    tb.HasTrigger("TI_REF_Documento_Tenencia_334");
                    tb.HasTrigger("TU_REF_Documento_Tenencia_334");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefDocumentoTenencia334s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Documento_Te");
        });

        modelBuilder.Entity<RefDrenaje305>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Drenaje_305_0");

            entity.ToTable("REF_Drenaje_305", tb =>
                {
                    tb.HasTrigger("TD_REF_Drenaje_305");
                    tb.HasTrigger("TI_REF_Drenaje_305");
                    tb.HasTrigger("TU_REF_Drenaje_305");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefDrenaje305s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Drenaje_305_");
        });

        modelBuilder.Entity<RefEdificacionTipicaxTipologium>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("REF_EdificacionTipicaxTipologia");

            entity.Property(e => e.AcabadoExterior)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.AcabadoInterior)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.AcabadoPisos)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CieloRaso)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CubiertaTecho)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.DiseñoOriginal)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Entrepisos)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.EstadoConservacion)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.EstructuraParedExt)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.EstructuraParedInt)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.EstructuraTecho)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FuncionalidadArquitectura)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.InstalacionElectrica)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.NoAseos).HasColumnName("No#Aseos");
            entity.Property(e => e.NoBaños).HasColumnName("No#Baños");
            entity.Property(e => e.NoHabitaciones).HasColumnName("No#Habitaciones");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ParedesExteriores)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ParedesInteriores)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Puertas)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Tipologia)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Ventanas)
                .HasMaxLength(255)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<RefElectricidad315>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Electrricidad_29");

            entity.ToTable("REF_Electricidad_315", tb =>
                {
                    tb.HasTrigger("TD_REF_Electricidad_315");
                    tb.HasTrigger("TI_REF_Electricidad_315");
                    tb.HasTrigger("TU_REF_Electricidad_315");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefElectricidad315s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Electricidad");
        });

        modelBuilder.Entity<RefEntrepiso323>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Entrepiso_322_0");

            entity.ToTable("REF_Entrepiso_323", tb =>
                {
                    tb.HasTrigger("TD_REF_Entrepiso_323");
                    tb.HasTrigger("TI_REF_Entrepiso_323");
                    tb.HasTrigger("TU_REF_Entrepiso_323");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefEntrepiso323s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Entrepiso_32");
        });

        modelBuilder.Entity<RefEstadoEdificacion310>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Estado_Edificacion_35");

            entity.ToTable("REF_Estado_Edificacion_310", tb =>
                {
                    tb.HasTrigger("TD_REF_Estado_Edificacion_310");
                    tb.HasTrigger("TI_REF_Estado_Edificacion_310");
                    tb.HasTrigger("TU_REF_Estado_Edificacion_310");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefEstadoEdificacion310s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Estado_Edifi");
        });

        modelBuilder.Entity<RefEstadoPropiedad>(entity =>
        {
            entity.ToTable("REF_EstadoPropiedad");

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
        });

        modelBuilder.Entity<RefEstadoVia10>(entity =>
        {
            entity.ToTable("REF_Estado_Via_10", tb =>
                {
                    tb.HasTrigger("TD_REF_Estado_Via_10");
                    tb.HasTrigger("TI_REF_Estado_Via_10");
                    tb.HasTrigger("TU_REF_Estado_Via_10");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefEstadoVia10s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Estado_Via_1");
        });

        modelBuilder.Entity<RefEstructuraParedes318>(entity =>
        {
            entity.ToTable("REF_Estructura_Paredes_318", tb =>
                {
                    tb.HasTrigger("TD_REF_Estructura_Paredes_318");
                    tb.HasTrigger("TI_REF_Estructura_Paredes_318");
                    tb.HasTrigger("TU_REF_Estructura_Paredes_318");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefEstructuraParedes318s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Estruct_Par");
        });

        modelBuilder.Entity<RefEstructuraTecho320>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_EstructuraTecho_319_0");

            entity.ToTable("REF_EstructuraTecho_320", tb =>
                {
                    tb.HasTrigger("TD_REF_EstructuraTecho_320");
                    tb.HasTrigger("TI_REF_EstructuraTecho_320");
                    tb.HasTrigger("TU_REF_EstructuraTecho_320");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefEstructuraTecho320s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_EstructuraTe");
        });

        modelBuilder.Entity<RefExencionesPropiedad335>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Exenciones_Propiedad_45");

            entity.ToTable("REF_Exenciones_Propiedad_335", tb =>
                {
                    tb.HasTrigger("TD_REF_Exenciones_Propiedad_33");
                    tb.HasTrigger("TI_REF_Exenciones_Propiedad_33");
                    tb.HasTrigger("TU_REF_Exenciones_Propiedad_33");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Articulo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefExencionesPropiedad335s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Exenciones_P");
        });

        modelBuilder.Entity<RefFactorDistrib>(entity =>
        {
            entity.ToTable("REF_FactorDistrib", tb =>
                {
                    tb.HasTrigger("TD_REF_FactorDistrib");
                    tb.HasTrigger("TI_REF_FactorDistrib");
                    tb.HasTrigger("TU_REF_FactorDistrib");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefFactorDistribs)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOper_FactorDistrib");
        });

        modelBuilder.Entity<RefFinanciamiento333>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Tipo_Financiamiento_44");

            entity.ToTable("REF_Financiamiento_333", tb =>
                {
                    tb.HasTrigger("TD_REF_Financiamiento_333");
                    tb.HasTrigger("TI_REF_Financiamiento_333");
                    tb.HasTrigger("TU_REF_Financiamiento_333");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefFinanciamiento333s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Financiamien");
        });

        modelBuilder.Entity<RefFormasTerreno303>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Formas_Terreno_23");

            entity.ToTable("REF_Formas_Terreno_303", tb =>
                {
                    tb.HasTrigger("TD_REF_Formas_Terreno_303");
                    tb.HasTrigger("TI_REF_Formas_Terreno_303");
                    tb.HasTrigger("TU_REF_Formas_Terreno_303");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefFormasTerreno303s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Formas_Terre");
        });

        modelBuilder.Entity<RefGruposValorEdifUniforme>(entity =>
        {
            entity.ToTable("REF_GruposValorEdifUniforme");

            entity.Property(e => e.Cbu).HasColumnName("CBU");
            entity.Property(e => e.Cbuav).HasColumnName("CBUAV");
            entity.Property(e => e.Cbubv).HasColumnName("CBUBV");
            entity.Property(e => e.Cbumv).HasColumnName("CBUMV");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<RefGruposValorUniforme>(entity =>
        {
            entity.ToTable("REF_GruposValorUniforme");

            entity.Property(e => e.Cbu).HasColumnName("CBU");
            entity.Property(e => e.Cbuav).HasColumnName("CBUAV");
            entity.Property(e => e.Cbubv).HasColumnName("CBUBV");
            entity.Property(e => e.Cbumv).HasColumnName("CBUMV");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<RefGvPorciento>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("REF_GV_PORCIENTOS");

            entity.Property(e => e.IdGv).HasColumnName("IdGV");
            entity.Property(e => e.PcEXepcionalMayor).HasColumnName("PC_eXepcional_Mayor");
            entity.Property(e => e.PcEXepcionalMenor).HasColumnName("PC_eXepcional_Menor");
            entity.Property(e => e.PcEspecialMayor).HasColumnName("PC_Especial_Mayor");
            entity.Property(e => e.PcEspecialMenor).HasColumnName("PC_Especial_Menor");
            entity.Property(e => e.PcNormalMayor).HasColumnName("PC_Normal_Mayor");
            entity.Property(e => e.PcNormalMenor).HasColumnName("PC_Normal_Menor");
            entity.Property(e => e.UmbralIbiEXcepcional).HasColumnName("Umbral_IBI_eXcepcional");
            entity.Property(e => e.UmbralIbiEspecial).HasColumnName("Umbral_IBI_Especial");
            entity.Property(e => e.UmbralIbiNormal).HasColumnName("Umbral_IBI_Normal");
            entity.Property(e => e.ValorEXepcionalPavMayor).HasColumnName("Valor_eXepcional_PavMayor");
            entity.Property(e => e.ValorEXepcionalPavMenor).HasColumnName("Valor_eXepcional_PavMenor");
            entity.Property(e => e.ValorEXepcionalSueMayor).HasColumnName("Valor_eXepcional_SueMayor");
            entity.Property(e => e.ValorEXepcionalSueMenor).HasColumnName("Valor_eXepcional_SueMenor");
        });

        modelBuilder.Entity<RefHidrosanitarios327>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Hidrosanitarios_326_0");

            entity.ToTable("REF_Hidrosanitarios_327");

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefHidrosanitarios327s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Hidrosanitar");
        });

        modelBuilder.Entity<RefHuertasPotreros342>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Huertas_Potreros_342_0");

            entity.ToTable("REF_Huertas_Potreros_342", tb =>
                {
                    tb.HasTrigger("TD_REF_Huertas_Potreros_342");
                    tb.HasTrigger("TI_REF_Huertas_Potreros_342");
                    tb.HasTrigger("TU_REF_Huertas_Potreros_342");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefHuertasPotreros342s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Huertas_Potr");
        });

        modelBuilder.Entity<RefInfraestructura341>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Infraestructura_57");

            entity.ToTable("REF_Infraestructura_341", tb =>
                {
                    tb.HasTrigger("TD_REF_Infraestructura_341");
                    tb.HasTrigger("TI_REF_Infraestructura_341");
                    tb.HasTrigger("TU_REF_Infraestructura_341");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefInfraestructura341s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Infraestruct");
        });

        modelBuilder.Entity<RefMejorasEdificaciones328>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Mejoras_Edificaciones");

            entity.ToTable("REF_Mejoras_Edificaciones_328", tb =>
                {
                    tb.HasTrigger("TD_REF_Mejoras_Edificaciones_3");
                    tb.HasTrigger("TI_REF_Mejoras_Edificaciones_3");
                    tb.HasTrigger("TU_REF_Mejoras_Edificaciones_3");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefMejorasEdificaciones328s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Mejoras_Edif");
        });

        modelBuilder.Entity<RefMejorasTerreno308>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Mejoras_Terreno_25");

            entity.ToTable("REF_Mejoras_Terreno_308", tb =>
                {
                    tb.HasTrigger("TD_REF_Mejoras_Terreno_308");
                    tb.HasTrigger("TI_REF_Mejoras_Terreno_308");
                    tb.HasTrigger("TU_REF_Mejoras_Terreno_308");
                });

            entity.HasIndex(e => e.Siglas, "IX_REFMEJORA_SIGLAS");

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefMejorasTerreno308s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Mejoras_Terr");
        });

        modelBuilder.Entity<RefMejorasVias13>(entity =>
        {
            entity.ToTable("REF_Mejoras_Vias_13", tb =>
                {
                    tb.HasTrigger("TD_REF_Mejoras_Vias_13");
                    tb.HasTrigger("TI_REF_Mejoras_Vias_13");
                    tb.HasTrigger("TU_REF_Mejoras_Vias_13");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefMejorasVias13s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Mejoras_Vias");
        });

        modelBuilder.Entity<RefModoAdquisiscion330>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Modo_Adquisiscion_41");

            entity.ToTable("REF_Modo_Adquisiscion_330", tb =>
                {
                    tb.HasTrigger("TD_REF_Modo_Adquisiscion_330");
                    tb.HasTrigger("TI_REF_Modo_Adquisiscion_330");
                    tb.HasTrigger("TU_REF_Modo_Adquisiscion_330");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<RefMonedas331>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Monedas_42");

            entity.ToTable("REF_Monedas_331", tb =>
                {
                    tb.HasTrigger("TD_REF_Monedas_331");
                    tb.HasTrigger("TI_REF_Monedas_331");
                    tb.HasTrigger("TU_REF_Monedas_331");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<RefMunicipio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Municipio");

            entity.ToTable("REF_Municipios", tb =>
                {
                    tb.HasTrigger("TD_REF_Municipios");
                    tb.HasTrigger("TI_REF_Municipios");
                    tb.HasTrigger("TU_REF_Municipios");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<RefNivelTerreno306>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Nivel_Terreno_49");

            entity.ToTable("REF_Nivel_Terreno_306", tb =>
                {
                    tb.HasTrigger("TD_REF_Nivel_Terreno_306");
                    tb.HasTrigger("TI_REF_Nivel_Terreno_306");
                    tb.HasTrigger("TU_REF_Nivel_Terreno_306");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefNivelTerreno306s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Nivel_Terren");
        });

        modelBuilder.Entity<RefParedesExteriores316>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Paredes_Exteriores_30");

            entity.ToTable("REF_Paredes_Exteriores_316", tb =>
                {
                    tb.HasTrigger("TD_REF_Paredes_Exteriores_316");
                    tb.HasTrigger("TI_REF_Paredes_Exteriores_316");
                    tb.HasTrigger("TU_REF_Paredes_Exteriores_316");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefParedesExteriores316s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Paredes_Exte");
        });

        modelBuilder.Entity<RefParedesInteriores317>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Paredes_Interiores_31");

            entity.ToTable("REF_Paredes_Interiores_317", tb =>
                {
                    tb.HasTrigger("TD_REF_Paredes_Interiores_317");
                    tb.HasTrigger("TI_REF_Paredes_Interiores_317");
                    tb.HasTrigger("TU_REF_Paredes_Interiores_317");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefParedesInteriores317s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Paredes_Inte");
        });

        modelBuilder.Entity<RefPersoneria302>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Personeria_46");

            entity.ToTable("REF_Personeria_302", tb =>
                {
                    tb.HasTrigger("TD_REF_Personeria_302");
                    tb.HasTrigger("TI_REF_Personeria_302");
                    tb.HasTrigger("TU_REF_Personeria_302");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefPersoneria302s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Personeria_3");
        });

        modelBuilder.Entity<RefPisos321>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Pisos_37");

            entity.ToTable("REF_Pisos_321", tb =>
                {
                    tb.HasTrigger("TD_REF_Pisos_321");
                    tb.HasTrigger("TI_REF_Pisos_321");
                    tb.HasTrigger("TU_REF_Pisos_321");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefPisos321s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_REF_Pisos_37_OPERADORES");
        });

        modelBuilder.Entity<RefPoligonosZonasValor70>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Poligonos_Zonas_Valor");

            entity.ToTable("REF_Poligonos_Zonas_Valor_70", tb =>
                {
                    tb.HasTrigger("TD_REF_Poligonos_Zonas_Valor_7");
                    tb.HasTrigger("TI_REF_Poligonos_Zonas_Valor_7");
                    tb.HasTrigger("TU_REF_Poligonos_Zonas_Valor_7");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.IdZvpavimento).HasColumnName("Id_ZVPavimento");
            entity.Property(e => e.IdZvsuelo).HasColumnName("Id_ZVSuelo");
            entity.Property(e => e.PoligonoValor)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefPoligonosZonasValor70s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Poligonos_Zo");
        });

        modelBuilder.Entity<RefPorcientoCbuedificio309>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_PorcientoCBUEdificio");

            entity.ToTable("REF_PorcientoCBUEdificio_309", tb =>
                {
                    tb.HasTrigger("TD_REF_PorcientoCBUEdificio_30");
                    tb.HasTrigger("TI_REF_PorcientoCBUEdificio_30");
                    tb.HasTrigger("TU_REF_PorcientoCBUEdificio_30");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Rubro)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefPorcientoCbuedificio309s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_PorcientoCBU");
        });

        modelBuilder.Entity<RefProcedenciaValor301>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Procedencia_Valor_60");

            entity.ToTable("REF_Procedencia_Valor_301", tb =>
                {
                    tb.HasTrigger("TD_REF_Procedencia_Valor_301");
                    tb.HasTrigger("TI_REF_Procedencia_Valor_301");
                    tb.HasTrigger("TU_REF_Procedencia_Valor_301");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefProcedenciaValor301s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Procedencia_");
        });

        modelBuilder.Entity<RefPuertasVentanas324>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Puertas_Ventanas_38");

            entity.ToTable("REF_Puertas_Ventanas_324", tb =>
                {
                    tb.HasTrigger("TD_REF_Puertas_Ventanas_324");
                    tb.HasTrigger("TI_REF_Puertas_Ventanas_324");
                    tb.HasTrigger("TU_REF_Puertas_Ventanas_324");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefPuertasVentanas324s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Puertas_Vent");
        });

        modelBuilder.Entity<RefRendimientoSuelo338>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Rendimiento_Suelo_54");

            entity.ToTable("REF_Rendimiento_Suelo_338", tb =>
                {
                    tb.HasTrigger("TD_REF_Rendimiento_Suelo_338");
                    tb.HasTrigger("TI_REF_Rendimiento_Suelo_338");
                    tb.HasTrigger("TU_REF_Rendimiento_Suelo_338");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefRendimientoSuelo338s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Rendimiento_");
        });

        modelBuilder.Entity<RefRevestimientoVias8>(entity =>
        {
            entity.ToTable("REF_Revestimiento_Vias_8", tb =>
                {
                    tb.HasTrigger("TD_REF_Revestimiento_Vias_8");
                    tb.HasTrigger("TI_REF_Revestimiento_Vias_8");
                    tb.HasTrigger("TU_REF_Revestimiento_Vias_8");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefRevestimientoVias8s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Revestimient");
        });

        modelBuilder.Entity<RefRole>(entity =>
        {
            entity.ToTable("REF_Roles", tb =>
                {
                    tb.HasTrigger("TD_REF_Roles");
                    tb.HasTrigger("TI_REF_Roles");
                    tb.HasTrigger("TU_REF_Roles");
                });

            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<RefSanitarios325>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Sanitarios_39");

            entity.ToTable("REF_Sanitarios_325", tb =>
                {
                    tb.HasTrigger("TD_REF_Sanitarios_325");
                    tb.HasTrigger("TI_REF_Sanitarios_325");
                    tb.HasTrigger("TU_REF_Sanitarios_325");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefSanitarios325s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Sanitarios_3");
        });

        modelBuilder.Entity<RefTablaRango>(entity =>
        {
            entity.ToTable("REF_Tabla_Rangos", tb =>
                {
                    tb.HasTrigger("TD_REF_Tabla_Rangos");
                    tb.HasTrigger("TI_REF_Tabla_Rangos");
                    tb.HasTrigger("TU_REF_Tabla_Rangos");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.RangoId)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Rango_Id");
        });

        modelBuilder.Entity<RefTablaServicio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_CALC_Tabla_Servicios");

            entity.ToTable("REF_Tabla_Servicios", tb =>
                {
                    tb.HasTrigger("TD_REF_Tabla_Servicios");
                    tb.HasTrigger("TI_REF_Tabla_Servicios");
                    tb.HasTrigger("TU_REF_Tabla_Servicios");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FormularioId)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Formulario_Id");
            entity.Property(e => e.ServicioId)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Servicio_Id");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefTablaServicios)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Tabla_Servic");
        });

        modelBuilder.Entity<RefTenencia332>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Tipo_Tenencia_43");

            entity.ToTable("REF_Tenencia_332", tb =>
                {
                    tb.HasTrigger("TD_REF_Tenencia_332");
                    tb.HasTrigger("TI_REF_Tenencia_332");
                    tb.HasTrigger("TU_REF_Tenencia_332");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<RefTipoValoracion00>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_TipoValoracion");

            entity.ToTable("REF_TipoValoracion_0_0", tb =>
                {
                    tb.HasTrigger("TD_REF_TipoValoracion_0_0");
                    tb.HasTrigger("TI_REF_TipoValoracion_0_0");
                    tb.HasTrigger("TU_REF_TipoValoracion_0_0");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.DllAsociada)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("DLL_Asociada");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefTipoValoracion00s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_TipoValoraci");
        });

        modelBuilder.Entity<RefTipoVia5>(entity =>
        {
            entity.ToTable("REF_Tipo_Via_5", tb =>
                {
                    tb.HasTrigger("TD_REF_Tipo_Via_5");
                    tb.HasTrigger("TI_REF_Tipo_Via_5");
                    tb.HasTrigger("TU_REF_Tipo_Via_5");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.IdClaseVia).HasColumnName("Id_Clase_Via");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.SiglasClaseVia)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdClaseViaNavigation).WithMany(p => p.RefTipoVia5s)
                .HasForeignKey(d => d.IdClaseVia)
                .HasConstraintName("FK_Id_Clase_Via_REF_Tipo_Via_5");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefTipoVia5s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_REF_Tipo_Via_5_OPERADORES");
        });

        modelBuilder.Entity<RefTipologiaAsentamiento344>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_TipologiaAsentamiento");

            entity.ToTable("REF_Tipologia_Asentamiento_344", tb =>
                {
                    tb.HasTrigger("TD_REF_Tipologia_Asentamiento_");
                    tb.HasTrigger("TI_REF_Tipologia_Asentamiento_");
                    tb.HasTrigger("TU_REF_Tipologia_Asentamiento_");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefTipologiaAsentamiento344s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Tipologia_As");
        });

        modelBuilder.Entity<RefTopografia304>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Topografia_24");

            entity.ToTable("REF_Topografia_304", tb =>
                {
                    tb.HasTrigger("TD_REF_Topografia_304");
                    tb.HasTrigger("TI_REF_Topografia_304");
                    tb.HasTrigger("TU_REF_Topografia_304");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefTopografia304s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Topografia_3");
        });

        modelBuilder.Entity<RefUsoPredom346>(entity =>
        {
            entity.ToTable("REF_UsoPredom346", tb =>
                {
                    tb.HasTrigger("TD_REF_UsoPredom346");
                    tb.HasTrigger("TI_REF_UsoPredom346");
                    tb.HasTrigger("TU_REF_UsoPredom346");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefUsoPredom346s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOper_UsoPredom");
        });

        modelBuilder.Entity<RefUsosPermitidos2>(entity =>
        {
            entity.ToTable("REF_Usos_Permitidos_2", tb =>
                {
                    tb.HasTrigger("TD_REF_Usos_Permitidos_2");
                    tb.HasTrigger("TI_REF_Usos_Permitidos_2");
                    tb.HasTrigger("TU_REF_Usos_Permitidos_2");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefUsosPermitidos2s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_Usos_Permiti");
        });

        modelBuilder.Entity<RefVariantesAlgoritmoCalculo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("REF_VariantesAlgoritmoCalculo");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaAutorizo).HasColumnType("datetime");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Variante)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<RefVidaUtilMejoras68>(entity =>
        {
            entity.ToTable("REF_VidaUtil_Mejoras_68", tb =>
                {
                    tb.HasTrigger("TD_REF_VidaUtil_Mejoras_68");
                    tb.HasTrigger("TI_REF_VidaUtil_Mejoras_68");
                    tb.HasTrigger("TU_REF_VidaUtil_Mejoras_68");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefVidaUtilMejoras68s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_REF_VidaUtil_OpAlfa");
        });

        modelBuilder.Entity<RefZonaUbicacion343>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_REF_Deseabilidad_Sector_67");

            entity.ToTable("REF_ZonaUbicacion_343", tb =>
                {
                    tb.HasTrigger("TD_REF_ZonaUbicacion_343");
                    tb.HasTrigger("TI_REF_ZonaUbicacion_343");
                    tb.HasTrigger("TU_REF_ZonaUbicacion_343");
                });

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Siglas)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.RefZonaUbicacion343s)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_REF_ZonaUbicacio");
        });

        modelBuilder.Entity<RefZonasValor12>(entity =>
        {
            entity.ToTable("REF_Zonas_Valor_12");

            entity.Property(e => e.Activa).HasColumnName("ACTIVA");
            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Nombre)
                .HasMaxLength(500)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RefTipoAsentamiento).HasColumnName("REF_TipoAsentamiento");
        });

        modelBuilder.Entity<RefvalAcabadoAceras9>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Acabado_Aceras_9", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Acabado_Aceras_9");
                    tb.HasTrigger("TI_REFVAL_Acabado_Aceras_9");
                    tb.HasTrigger("TU_REFVAL_Acabado_Aceras_9");
                });

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalAcabadoAceras9s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Acabado_Aceras_9_REF_Acabado_Aceras_9");
        });

        modelBuilder.Entity<RefvalAcabadosParedes319>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Acabados_Paredes_319", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Acabados_Paredes_319");
                    tb.HasTrigger("TI_REFVAL_Acabados_Paredes_319");
                    tb.HasTrigger("TU_REFVAL_Acabados_Paredes_319");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalAcabadosParedes319s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Acabados_Paredes_319_REF_Acabados_Paredes_319");
        });

        modelBuilder.Entity<RefvalAccesibilidadTerreno>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal }).HasName("PK_REFVAL_Accesibilidad");

            entity.ToTable("REFVAL_Accesibilidad_Terreno", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Accesibilidad_Terren");
                    tb.HasTrigger("TI_REFVAL_Accesibilidad_Terren");
                    tb.HasTrigger("TU_REFVAL_Accesibilidad_Terren");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.PuntajeS5).HasColumnName("PUNTAJE_S5");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalAccesibilidadTerrenos)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Accesibilidad_Terreno_REF_Accesibilidad_Terreno_340");
        });

        modelBuilder.Entity<RefvalAccesibilidadVias6>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Accesibilidad_Vias_6", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Accesibilidad_Vias_6");
                    tb.HasTrigger("TI_REFVAL_Accesibilidad_Vias_6");
                    tb.HasTrigger("TU_REFVAL_Accesibilidad_Vias_6");
                });

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalAccesibilidadVias6s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Accesibilidad_Vias_6_REF_Accesibilidad_Vias_6");
        });

        modelBuilder.Entity<RefvalAlturaEdificacion312>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal }).HasName("PK_REFVAL_Altura_Edificacion");

            entity.ToTable("REFVAL_Altura_Edificacion_312", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Altura_Edificacion_3");
                    tb.HasTrigger("TI_REFVAL_Altura_Edificacion_3");
                    tb.HasTrigger("TU_REFVAL_Altura_Edificacion_3");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalAlturaEdificacion312s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Altura_Edificacion_312_REF_Altura_Edificacion_312");
        });

        modelBuilder.Entity<RefvalAptitudSuelo339>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Aptitud_Suelo_339", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Aptitud_Suelo_339");
                    tb.HasTrigger("TI_REFVAL_Aptitud_Suelo_339");
                    tb.HasTrigger("TU_REFVAL_Aptitud_Suelo_339");
                });

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.PuntajeS3).HasColumnName("PUNTAJE_S3");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalAptitudSuelo339s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Aptitud_Suelo_339");
        });

        modelBuilder.Entity<RefvalArquitectura311>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Arquitectura311", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Arquitectura311");
                    tb.HasTrigger("TI_REFVAL_Arquitectura311");
                    tb.HasTrigger("TU_REFVAL_Arquitectura311");
                });

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Factor).HasColumnName("FACTOR");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalArquitectura311s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Arquitectura311");
        });

        modelBuilder.Entity<RefvalArtefactosIluminacion>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal }).HasName("PK_REFVAL_ArtefactosIlumina");

            entity.ToTable("REFVAL_ArtefactosIluminacion", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_ArtefactosIluminacio");
                    tb.HasTrigger("TI_REFVAL_ArtefactosIluminacio");
                    tb.HasTrigger("TU_REFVAL_ArtefactosIluminacio");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalArtefactosIluminacions)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_ArtefactosIluminacion");
        });

        modelBuilder.Entity<RefvalCalidadConstruccion314>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal }).HasName("PK_REFVAL_CalidadConstruccion");

            entity.ToTable("REFVAL_CalidadConstruccion_314", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_CalidadConstruccion_");
                    tb.HasTrigger("TI_REFVAL_CalidadConstruccion_");
                    tb.HasTrigger("TU_REFVAL_CalidadConstruccion_");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalCalidadConstruccion314s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_CalidadConstruccion_314");
        });

        modelBuilder.Entity<RefvalCbuMaquinarias345>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_CBU_Maquinarias_345", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_CBU_Maquinarias_345");
                    tb.HasTrigger("TI_REFVAL_CBU_Maquinarias_345");
                    tb.HasTrigger("TU_REFVAL_CBU_Maquinarias_345");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalCbuMaquinarias345s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_CBU_Maquinarias_345");
        });

        modelBuilder.Entity<RefvalCieloRaso313>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Cielo_Raso_313", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Cielo_Raso_313");
                    tb.HasTrigger("TI_REFVAL_Cielo_Raso_313");
                    tb.HasTrigger("TU_REFVAL_Cielo_Raso_313");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalCieloRaso313s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Cielo_Raso_313");
        });

        modelBuilder.Entity<RefvalCubiertaTechos322>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Cubierta_Techos_322", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Cubierta_Techos_322");
                    tb.HasTrigger("TI_REFVAL_Cubierta_Techos_322");
                    tb.HasTrigger("TU_REFVAL_Cubierta_Techos_322");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.P6Deprecated).HasColumnName("P6_Deprecated");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalCubiertaTechos322s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Cubierta_Techos_322");
        });

        modelBuilder.Entity<RefvalCultivosPermanente>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Cultivos_Permanentes", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Cultivos_Permanentes");
                    tb.HasTrigger("TI_REFVAL_Cultivos_Permanentes");
                    tb.HasTrigger("TU_REFVAL_Cultivos_Permanentes");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Unidad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalCultivosPermanentes)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Cultivos_Permanentes");
        });

        modelBuilder.Entity<RefvalDestinoEdif346>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_DestinoEdif346", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_DestinoEdif346");
                    tb.HasTrigger("TI_REFVAL_DestinoEdif346");
                    tb.HasTrigger("TU_REFVAL_DestinoEdif346");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Xz).HasColumnName("XZ");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalDestinoEdif346s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_DestinoEdif346");
        });

        modelBuilder.Entity<RefvalDisponibilidadAgua337>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal }).HasName("PK_REFVAL_Disponibilidad_Agua");

            entity.ToTable("REFVAL_Disponibilidad_Agua_337", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Disponibilidad_Agua_");
                    tb.HasTrigger("TI_REFVAL_Disponibilidad_Agua_");
                    tb.HasTrigger("TU_REFVAL_Disponibilidad_Agua_");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.PuntajeS1).HasColumnName("PUNTAJE_S1");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalDisponibilidadAgua337s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Disponibilidad_Agua_337");
        });

        modelBuilder.Entity<RefvalDrenaje305>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Drenaje_305", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Drenaje_305");
                    tb.HasTrigger("TI_REFVAL_Drenaje_305");
                    tb.HasTrigger("TU_REFVAL_Drenaje_305");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalDrenaje305s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Drenaje_305");
        });

        modelBuilder.Entity<RefvalElectricidad315>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Electricidad_315", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Electricidad_315");
                    tb.HasTrigger("TI_REFVAL_Electricidad_315");
                    tb.HasTrigger("TU_REFVAL_Electricidad_315");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalElectricidad315s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Electricidad_315");
        });

        modelBuilder.Entity<RefvalEntrepiso323>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Entrepiso_323", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Entrepiso_323");
                    tb.HasTrigger("TI_REFVAL_Entrepiso_323");
                    tb.HasTrigger("TU_REFVAL_Entrepiso_323");
                });

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Puntaje).HasColumnName("PUNTAJE");
            entity.Property(e => e.Ubicacion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalEntrepiso323s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Entrepiso_323");
        });

        modelBuilder.Entity<RefvalEstadoEdificacion310>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal }).HasName("PK_REFVAL_Estado_Edificacion");

            entity.ToTable("REFVAL_Estado_Edificacion_310", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Estado_Edificacion_3");
                    tb.HasTrigger("TI_REFVAL_Estado_Edificacion_3");
                    tb.HasTrigger("TU_REFVAL_Estado_Edificacion_3");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalEstadoEdificacion310s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Estado_Edificacion_310");
        });

        modelBuilder.Entity<RefvalEstadoVia10>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Estado_Via_10", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Estado_Via_10");
                    tb.HasTrigger("TI_REFVAL_Estado_Via_10");
                    tb.HasTrigger("TU_REFVAL_Estado_Via_10");
                });

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalEstadoVia10s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Estado_Via_10");
        });

        modelBuilder.Entity<RefvalEstructuraParedes318>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal }).HasName("PK_REFVAL_Estructura_Paredes");

            entity.ToTable("REFVAL_Estructura_Paredes_318", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Estructura_Paredes_3");
                    tb.HasTrigger("TI_REFVAL_Estructura_Paredes_3");
                    tb.HasTrigger("TU_REFVAL_Estructura_Paredes_3");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalEstructuraParedes318s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Estructura_Paredes_318");
        });

        modelBuilder.Entity<RefvalEstructuraTecho320>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_EstructuraTecho_320", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_EstructuraTecho_320");
                    tb.HasTrigger("TI_REFVAL_EstructuraTecho_320");
                    tb.HasTrigger("TU_REFVAL_EstructuraTecho_320");
                });

            entity.Property(e => e.EstructuraLamina)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Estructura_Lamina");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalEstructuraTecho320s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_EstructuraTecho_320");
        });

        modelBuilder.Entity<RefvalFormasTerreno303>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Formas_Terreno_303", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Formas_Terreno_303");
                    tb.HasTrigger("TI_REFVAL_Formas_Terreno_303");
                    tb.HasTrigger("TU_REFVAL_Formas_Terreno_303");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalFormasTerreno303s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Formas_Terreno_303");
        });

        modelBuilder.Entity<RefvalHidrosanitarios327>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Hidrosanitarios_327", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Hidrosanitarios_327");
                    tb.HasTrigger("TI_REFVAL_Hidrosanitarios_327");
                    tb.HasTrigger("TU_REFVAL_Hidrosanitarios_327");
                });

            entity.Property(e => e.Clase)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalHidrosanitarios327s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Hidrosanitarios");
        });

        modelBuilder.Entity<RefvalHuertasPotreros342>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Huertas_Potreros_342", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Huertas_Potreros_342");
                    tb.HasTrigger("TI_REFVAL_Huertas_Potreros_342");
                    tb.HasTrigger("TU_REFVAL_Huertas_Potreros_342");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalHuertasPotreros342s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Huertas_Potreros_342");
        });

        modelBuilder.Entity<RefvalInfraestructura341>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Infraestructura_341", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Infraestructura_341");
                    tb.HasTrigger("TI_REFVAL_Infraestructura_341");
                    tb.HasTrigger("TU_REFVAL_Infraestructura_341");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.PuntajeS6).HasColumnName("PUNTAJE_S6");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalInfraestructura341s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Infraestructura_341");
        });

        modelBuilder.Entity<RefvalMejorasEdificacione>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal }).HasName("PK_REFVAL_Mejoras_Edificacion");

            entity.ToTable("REFVAL_Mejoras_Edificaciones", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Mejoras_Edificacione");
                    tb.HasTrigger("TI_REFVAL_Mejoras_Edificacione");
                    tb.HasTrigger("TU_REFVAL_Mejoras_Edificacione");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Unidad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ValorMercado).HasColumnName("VALOR_MERCADO");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalMejorasEdificaciones)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Mejoras_Edificaciones");
        });

        modelBuilder.Entity<RefvalMejorasTerreno308>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Mejoras_Terreno_308", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Mejoras_Terreno_308");
                    tb.HasTrigger("TI_REFVAL_Mejoras_Terreno_308");
                    tb.HasTrigger("TU_REFVAL_Mejoras_Terreno_308");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Unidad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ValorMercado).HasColumnName("VALOR_MERCADO");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalMejorasTerreno308s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Mejoras_Terreno_308");
        });

        modelBuilder.Entity<RefvalMejorasTerreno308Resp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("REFVAL_Mejoras_Terreno_308_RESP");

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Unidad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ValorMercado).HasColumnName("VALOR_MERCADO");
        });

        modelBuilder.Entity<RefvalMejorasVias13>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Mejoras_Vias_13", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Mejoras_Vias_13");
                    tb.HasTrigger("TI_REFVAL_Mejoras_Vias_13");
                    tb.HasTrigger("TU_REFVAL_Mejoras_Vias_13");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Unidad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalMejorasVias13s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Mejoras_Vias_13");
        });

        modelBuilder.Entity<RefvalNivelTerreno306>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Nivel_Terreno_306", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Nivel_Terreno_306");
                    tb.HasTrigger("TI_REFVAL_Nivel_Terreno_306");
                    tb.HasTrigger("TU_REFVAL_Nivel_Terreno_306");
                });

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalNivelTerreno306s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Nivel_Terreno_306");
        });

        modelBuilder.Entity<RefvalParedesExteriores316>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal }).HasName("PK_REFVAL_Paredes_Exteriores");

            entity.ToTable("REFVAL_Paredes_Exteriores_316", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Paredes_Exteriores_3");
                    tb.HasTrigger("TI_REFVAL_Paredes_Exteriores_3");
                    tb.HasTrigger("TU_REFVAL_Paredes_Exteriores_3");
                });

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalParedesExteriores316s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Paredes_Exteriores_316");
        });

        modelBuilder.Entity<RefvalParedesInteriores317>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal }).HasName("PK_REFVAL_Paredes_Interiores");

            entity.ToTable("REFVAL_Paredes_Interiores_317", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Paredes_Interiores_3");
                    tb.HasTrigger("TI_REFVAL_Paredes_Interiores_3");
                    tb.HasTrigger("TU_REFVAL_Paredes_Interiores_3");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalParedesInteriores317s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Paredes_Interiores_317");
        });

        modelBuilder.Entity<RefvalPisos321>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Pisos_321", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Pisos_321");
                    tb.HasTrigger("TI_REFVAL_Pisos_321");
                    tb.HasTrigger("TU_REFVAL_Pisos_321");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalPisos321s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Pisos_321");
        });

        modelBuilder.Entity<RefvalPorcientoCbuedificio>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_PorcientoCBUEdificio", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_PorcientoCBUEdificio");
                    tb.HasTrigger("TI_REFVAL_PorcientoCBUEdificio");
                    tb.HasTrigger("TU_REFVAL_PorcientoCBUEdificio");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Rubro)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalPorcientoCbuedificios)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_PorcientoCBUEdificio");
        });

        modelBuilder.Entity<RefvalPuertasVentanas324>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Puertas_Ventanas_324", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Puertas_Ventanas_324");
                    tb.HasTrigger("TI_REFVAL_Puertas_Ventanas_324");
                    tb.HasTrigger("TU_REFVAL_Puertas_Ventanas_324");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalPuertasVentanas324s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Puertas_Ventanas_324");
        });

        modelBuilder.Entity<RefvalRendimientoSuelo338>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal }).HasName("PK_REFVAL_Rendimiento_Suelo");

            entity.ToTable("REFVAL_Rendimiento_Suelo_338", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Rendimiento_Suelo_33");
                    tb.HasTrigger("TI_REFVAL_Rendimiento_Suelo_33");
                    tb.HasTrigger("TU_REFVAL_Rendimiento_Suelo_33");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.PuntajeS2).HasColumnName("PUNTAJE_S2");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalRendimientoSuelo338s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Rendimiento_Suelo_338");
        });

        modelBuilder.Entity<RefvalRevestimientoVias8>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Revestimiento_Vias_8", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Revestimiento_Vias_8");
                    tb.HasTrigger("TI_REFVAL_Revestimiento_Vias_8");
                    tb.HasTrigger("TU_REFVAL_Revestimiento_Vias_8");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalRevestimientoVias8s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Revestimiento_Vias_8");
        });

        modelBuilder.Entity<RefvalSanitarios325>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Sanitarios_325", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Sanitarios_325");
                    tb.HasTrigger("TI_REFVAL_Sanitarios_325");
                    tb.HasTrigger("TU_REFVAL_Sanitarios_325");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalSanitarios325s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Sanitarios_325");
        });

        modelBuilder.Entity<RefvalTipoVia5>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.Annofiscal });

            entity.ToTable("REFVAL_Tipo_Via_5", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Tipo_Via_5");
                    tb.HasTrigger("TI_REFVAL_Tipo_Via_5");
                    tb.HasTrigger("TU_REFVAL_Tipo_Via_5");
                });

            entity.Property(e => e.Annofiscal).HasColumnName("ANNOFISCAL");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalTipoVia5s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Tipo_Via_5");
        });

        modelBuilder.Entity<RefvalTopografia304>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Topografia_304", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Topografia_304");
                    tb.HasTrigger("TI_REFVAL_Topografia_304");
                    tb.HasTrigger("TU_REFVAL_Topografia_304");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.PuntajeS4).HasColumnName("PUNTAJE_S4");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalTopografia304s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Topografia_304");
        });

        modelBuilder.Entity<RefvalUsosPermitidos2>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_Usos_Permitidos_2", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_Usos_Permitidos_2");
                    tb.HasTrigger("TI_REFVAL_Usos_Permitidos_2");
                    tb.HasTrigger("TU_REFVAL_Usos_Permitidos_2");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalUsosPermitidos2s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_Usos_Permitidos_2");
        });

        modelBuilder.Entity<RefvalZonaUbicacion343>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.AnnoFiscal });

            entity.ToTable("REFVAL_ZonaUbicacion_343", tb =>
                {
                    tb.HasTrigger("TD_REFVAL_ZonaUbicacion_343");
                    tb.HasTrigger("TI_REFVAL_ZonaUbicacion_343");
                    tb.HasTrigger("TU_REFVAL_ZonaUbicacion_343");
                });

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.RefvalZonaUbicacion343s)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REFVAL_ZonaUbicacion_343");
        });

        modelBuilder.Entity<RefvalZonasValor12>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("REFVAL_Zonas_Valor_12");

            entity.Property(e => e.CodigoPavimento)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CodigoSuelo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.ValorArriendo).HasColumnName("VALOR_ARRIENDO");
            entity.Property(e => e.ValorArriendoTemporal).HasColumnName("VALOR_ARRIENDO_TEMPORAL");
            entity.Property(e => e.ValorpavimentoMercado).HasColumnName("VALORPAVIMENTO_MERCADO");
            entity.Property(e => e.ValorsueloMercado).HasColumnName("VALORSUELO_MERCADO");
        });

        modelBuilder.Entity<Scn4ControlProduccion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_CtrlProduccion");

            entity.ToTable("SCN4_Control_Produccion");

            entity.Property(e => e.Accion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Fecha).HasColumnType("datetime");
        });

        modelBuilder.Entity<Scn4SuamIdcontrib>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SCN4_SUA__3214EC274CA34D7D");

            entity.ToTable("SCN4_SUAM_IDCONTRIB", "SUAM");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdScn4).HasColumnName("ID_SCN4");
            entity.Property(e => e.IdSuam).HasColumnName("ID_SUAM");
        });

        modelBuilder.Entity<Scn5Config>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SCN5_CON__3214EC2778071641");

            entity.ToTable("SCN5_CONFIG", tb => tb.HasTrigger("TI_CONFIG_SINGLETON"));

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AnnoFiscal).HasColumnName("ANNO_FISCAL");
            entity.Property(e => e.CantidadAños).HasColumnName("CANTIDAD_AÑOS");
            entity.Property(e => e.DbVersion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("DB_VERSION");
            entity.Property(e => e.DesktopVersion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("DESKTOP_VERSION");
            entity.Property(e => e.FechaCorteFiscal)
                .HasColumnType("date")
                .HasColumnName("FECHA_CORTE_FISCAL");
            entity.Property(e => e.WebVersion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("WEB_VERSION");
        });

        modelBuilder.Entity<Scn5UserInfo>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK_UserInfo");

            entity.ToTable("SCN5_UserInfo");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FirstName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.LastName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Password)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.UserName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<TblCertificadosEmitidosIneter>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TBL_CERTIFICADOS_EMITIDOS_INETER", "SUAM");

            entity.Property(e => e.ActualizadoAlma).HasColumnName("Actualizado_Alma");
            entity.Property(e => e.ActualizarAlma).HasColumnName("Actualizar_Alma");
            entity.Property(e => e.Adquirente).HasMaxLength(500);
            entity.Property(e => e.AreaMatriz)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Area_Matriz");
            entity.Property(e => e.AreaNueva)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Area_Nueva");
            entity.Property(e => e.CatAnalisisAlma).HasColumnName("CatAnalisis_Alma");
            entity.Property(e => e.DireccionMatriz).HasColumnName("Direccion_Matriz");
            entity.Property(e => e.DireccionNueva).HasColumnName("Direccion_Nueva");
            entity.Property(e => e.Drasiento)
                .HasMaxLength(255)
                .HasColumnName("DRAsiento");
            entity.Property(e => e.Drfinca)
                .HasMaxLength(255)
                .HasColumnName("DRFinca");
            entity.Property(e => e.Drnap)
                .HasMaxLength(255)
                .HasColumnName("DRNAP");
            entity.Property(e => e.Enajenante).HasMaxLength(500);
            entity.Property(e => e.FechaActualizacionAlma)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Actualizacion_Alma");
            entity.Property(e => e.FechaEmision).HasColumnType("date");
            entity.Property(e => e.FechaUpload)
                .HasColumnType("datetime")
                .HasColumnName("fechaUpload");
            entity.Property(e => e.IdLote).HasColumnName("idLote");
            entity.Property(e => e.IdentificacionA).HasMaxLength(255);
            entity.Property(e => e.IdentificacionE).HasMaxLength(255);
            entity.Property(e => e.MapaParcelaMatriz)
                .HasMaxLength(255)
                .HasColumnName("MapaParcela_Matriz");
            entity.Property(e => e.MapaParcelaNueva)
                .HasMaxLength(255)
                .HasColumnName("MapaParcela_Nueva");
            entity.Property(e => e.Municipio).HasMaxLength(255);
            entity.Property(e => e.NcMatriz)
                .HasMaxLength(255)
                .HasColumnName("NC_Matriz");
            entity.Property(e => e.NcNueva)
                .HasMaxLength(255)
                .HasColumnName("NC_Nueva");
            entity.Property(e => e.NumeroCertificado).HasMaxLength(255);
            entity.Property(e => e.NumeroTransaccion).HasMaxLength(255);
            entity.Property(e => e.ObjTramite).HasMaxLength(255);
            entity.Property(e => e.ObservacionAlma).HasColumnName("Observacion_Alma");
            entity.Property(e => e.PkRegistro).HasColumnName("pkRegistro");
            entity.Property(e => e.TipoActualizacionAlma).HasColumnName("TipoActualizacion_Alma");
            entity.Property(e => e.TipoCertificado).HasMaxLength(255);
            entity.Property(e => e.TipoIdentificacionA).HasMaxLength(255);
            entity.Property(e => e.TipoIdentificacionE).HasMaxLength(255);
            entity.Property(e => e.UserRevisa)
                .HasMaxLength(255)
                .HasColumnName("User_Revisa");
            entity.Property(e => e.UserUpload)
                .HasMaxLength(255)
                .HasColumnName("userUpload");
        });

        modelBuilder.Entity<TblCertificadosInscritosIneter>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TBL_CERTIFICADOS_INSCRITOS_INETER", "SUAM");

            entity.Property(e => e.ActualizadoAlma).HasColumnName("Actualizado_Alma");
            entity.Property(e => e.ActualizarAlma).HasColumnName("Actualizar_Alma");
            entity.Property(e => e.Adquirente).HasMaxLength(500);
            entity.Property(e => e.AreaMatriz)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Area_Matriz");
            entity.Property(e => e.AreaNueva)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Area_Nueva");
            entity.Property(e => e.Asiento)
                .HasMaxLength(255)
                .HasColumnName("asiento");
            entity.Property(e => e.CatAnalisisAlma).HasColumnName("CatAnalisis_Alma");
            entity.Property(e => e.DireccionMatriz).HasColumnName("Direccion_Matriz");
            entity.Property(e => e.DireccionNueva).HasColumnName("Direccion_Nueva");
            entity.Property(e => e.Drasiento)
                .HasMaxLength(255)
                .HasColumnName("DRAsiento");
            entity.Property(e => e.Drfinca)
                .HasMaxLength(255)
                .HasColumnName("DRFinca");
            entity.Property(e => e.Drnap)
                .HasMaxLength(255)
                .HasColumnName("DRNAP");
            entity.Property(e => e.Enajenante).HasMaxLength(500);
            entity.Property(e => e.FechaActualizacionAlma)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Actualizacion_Alma");
            entity.Property(e => e.FechaActualizacionCf)
                .HasColumnType("date")
                .HasColumnName("FechaActualizacionCF");
            entity.Property(e => e.FechaEmision).HasColumnType("date");
            entity.Property(e => e.FechaUpload)
                .HasColumnType("datetime")
                .HasColumnName("fechaUpload");
            entity.Property(e => e.Finca).HasMaxLength(255);
            entity.Property(e => e.Folio)
                .HasMaxLength(255)
                .HasColumnName("folio");
            entity.Property(e => e.IdLote).HasColumnName("idLote");
            entity.Property(e => e.IdentificacionA).HasMaxLength(255);
            entity.Property(e => e.IdentificacionE).HasMaxLength(255);
            entity.Property(e => e.MapaParcelaMatriz)
                .HasMaxLength(255)
                .HasColumnName("MapaParcela_Matriz");
            entity.Property(e => e.MapaParcelaNueva)
                .HasMaxLength(255)
                .HasColumnName("MapaParcela_Nueva");
            entity.Property(e => e.Municipio).HasMaxLength(255);
            entity.Property(e => e.Nap)
                .HasMaxLength(255)
                .HasColumnName("nap");
            entity.Property(e => e.NcMatriz)
                .HasMaxLength(255)
                .HasColumnName("NC_Matriz");
            entity.Property(e => e.NcNueva)
                .HasMaxLength(255)
                .HasColumnName("NC_Nueva");
            entity.Property(e => e.NumeroCertificado).HasMaxLength(255);
            entity.Property(e => e.NumeroTransaccion).HasMaxLength(255);
            entity.Property(e => e.ObjTramite).HasMaxLength(255);
            entity.Property(e => e.ObservacionAlma).HasColumnName("Observacion_Alma");
            entity.Property(e => e.PkRegistro).HasColumnName("pkRegistro");
            entity.Property(e => e.TipoActualizacionAlma).HasColumnName("TipoActualizacion_Alma");
            entity.Property(e => e.TipoCertificado).HasMaxLength(255);
            entity.Property(e => e.TipoIdentificacionA).HasMaxLength(255);
            entity.Property(e => e.TipoIdentificacionE).HasMaxLength(255);
            entity.Property(e => e.Tomo)
                .HasMaxLength(255)
                .HasColumnName("tomo");
            entity.Property(e => e.UserRevisa)
                .HasMaxLength(255)
                .HasColumnName("User_Revisa");
            entity.Property(e => e.UserUpload)
                .HasMaxLength(255)
                .HasColumnName("userUpload");
        });

        modelBuilder.Entity<TempSuamDeuda>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TEMP_SUA__3214EC0716BFEE1B");

            entity.ToTable("TEMP_SUAM_Deudas", "SUAM");

            entity.Property(e => e.AnnoFiscal).HasColumnName("annoFiscal");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Deuda).HasColumnName("deuda");
            entity.Property(e => e.Multa).HasColumnName("multa");
        });

        modelBuilder.Entity<VConsolidadoPredioManzana>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_CONSOLIDADO_PREDIO_MANZANA");

            entity.Property(e => e.CodigoManzana)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.DireccionComun)
                .HasMaxLength(1306)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Direccion_Comun");
            entity.Property(e => e.Ibi).HasColumnName("IBI");
            entity.Property(e => e.Ibipotencial).HasColumnName("IBIPotencial");
            entity.Property(e => e.MontoExencion).HasMaxLength(4000);
            entity.Property(e => e.Mpineter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("MPIneter");
            entity.Property(e => e.Nap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NAP");
            entity.Property(e => e.Ncineter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("NCIneter");
            entity.Property(e => e.NombreContribuyente)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.Procedencia)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RefOrigenAvaluo).HasColumnName("Ref_Origen_Avaluo");
            entity.Property(e => e.SuperficieEdificada).HasColumnName("Superficie_Edificada");
            entity.Property(e => e.ValorCatastral).HasColumnName("Valor_Catastral");
        });

        modelBuilder.Entity<VIbiDeuda>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_IBI_DEUDAS", "SUAM");

            entity.Property(e => e.AnnoFiscal).HasColumnName("annoFiscal");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Deuda).HasColumnName("deuda");
            entity.Property(e => e.Multa).HasColumnName("multa");
        });

        modelBuilder.Entity<VNotificacion>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_NOTIFICACION");

            entity.Property(e => e.Asiento)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CedulaApoderado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cedula_Apoderado");
            entity.Property(e => e.CedulaContrib)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CEDULA_CONTRIB");
            entity.Property(e => e.CedulaPropiet)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cedula_PROPIET");
            entity.Property(e => e.CodigoIneter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CodigoSisCatScn4)
                .HasMaxLength(52)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("CodigoSisCat_SCN4");
            entity.Property(e => e.DireccionComun)
                .HasMaxLength(1546)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Direccion_Comun");
            entity.Property(e => e.DomicilioFiscal)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("Domicilio_Fiscal");
            entity.Property(e => e.EsIndemnizacion).HasColumnName("esIndemnizacion");
            entity.Property(e => e.Exenciones)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Exenciones1)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Exenciones2)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaInscripciOn)
                .HasColumnType("datetime")
                .HasColumnName("FechaInscripciON");
            entity.Property(e => e.Fechadquisicion).HasColumnType("datetime");
            entity.Property(e => e.Finca)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Folio)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Ibi).HasColumnName("IBI");
            entity.Property(e => e.Ibi1).HasColumnName("IBI1");
            entity.Property(e => e.Ibi2).HasColumnName("IBI2");
            entity.Property(e => e.IdMarcaAgua)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.MontoBeneficioCasaHabitacion).HasColumnName("Monto_Beneficio_CasaHabitacion");
            entity.Property(e => e.MontoBeneficioCasaHabitacion1).HasColumnName("Monto_Beneficio_CasaHabitacion1");
            entity.Property(e => e.MontoBeneficioCasaHabitacion2).HasColumnName("Monto_Beneficio_CasaHabitacion2");
            entity.Property(e => e.MontoBeneficioJubilado).HasColumnName("Monto_Beneficio_Jubilado");
            entity.Property(e => e.MontoBeneficioJubilado1).HasColumnName("Monto_Beneficio_Jubilado1");
            entity.Property(e => e.MontoBeneficioJubilado2).HasColumnName("Monto_Beneficio_Jubilado2");
            entity.Property(e => e.MontoBeneficioPropiedad).HasColumnName("Monto_Beneficio_Propiedad");
            entity.Property(e => e.MontoBeneficioPropiedad1).HasColumnName("Monto_Beneficio_Propiedad1");
            entity.Property(e => e.MontoBeneficioPropiedad2).HasColumnName("Monto_Beneficio_Propiedad2");
            entity.Property(e => e.Nap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NAP");
            entity.Property(e => e.Ncineter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("NCIneter");
            entity.Property(e => e.NombreApoderado)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Nombre_Apoderado");
            entity.Property(e => e.NombreContribuyente)
                .HasMaxLength(1053)
                .IsUnicode(false);
            entity.Property(e => e.NombrePopular)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.NombrePropietario)
                .HasMaxLength(1053)
                .IsUnicode(false);
            entity.Property(e => e.ObservacionesAlContribuyente)
                .HasMaxLength(400)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ObservacionesInternas)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ObservacionesInternas1)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ObservacionesInternas2)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Pnap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("PNAP");
            entity.Property(e => e.PorcientoBeneficioPropiedad).HasColumnName("Porciento_Beneficio_Propiedad");
            entity.Property(e => e.PorcientoBeneficioPropiedad1).HasColumnName("Porciento_Beneficio_Propiedad1");
            entity.Property(e => e.PorcientoBeneficioPropiedad2).HasColumnName("Porciento_Beneficio_Propiedad2");
            entity.Property(e => e.Procedencia)
                .HasMaxLength(105)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RefOrigenAvaluo).HasColumnName("Ref_Origen_Avaluo");
            entity.Property(e => e.RefUsoPredominante).HasColumnName("Ref_UsoPredominante");
            entity.Property(e => e.RucContrib)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RUC_CONTRIB");
            entity.Property(e => e.RucPropiet)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RUC_PROPIET");
            entity.Property(e => e.SuperficieEdificada).HasColumnName("Superficie_Edificada");
            entity.Property(e => e.SuperficieEdificada1).HasColumnName("Superficie_Edificada1");
            entity.Property(e => e.SuperficieEdificada2).HasColumnName("Superficie_Edificada2");
            entity.Property(e => e.TelefonosContrib)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TELEFONOS_CONTRIB");
            entity.Property(e => e.TelefonosPropiet)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TELEFONOS_PROPIET");
            entity.Property(e => e.TipoValoracion)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Tomo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.UsoPredominante)
                .HasMaxLength(1051)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ValorCatastral).HasColumnName("Valor_Catastral");
            entity.Property(e => e.ValorMejorasEdifciaciones1).HasColumnName("ValorMejoras_Edifciaciones1");
            entity.Property(e => e.ValorMejorasEdifciaciones2).HasColumnName("ValorMejoras_Edifciaciones2");
            entity.Property(e => e.ValorMejorasEdificaciones).HasColumnName("ValorMejoras_Edificaciones");
        });

        modelBuilder.Entity<VNotificacionMultianno>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_NOTIFICACION_MULTIANNO");

            entity.Property(e => e.Asiento)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CedulaApoderado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cedula_Apoderado");
            entity.Property(e => e.CedulaContrib)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CEDULA_CONTRIB");
            entity.Property(e => e.CedulaPropiet)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cedula_PROPIET");
            entity.Property(e => e.CodigoIneter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CodigoSisCatScn4)
                .HasMaxLength(52)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("CodigoSisCat_SCN4");
            entity.Property(e => e.DireccionComun)
                .HasMaxLength(1546)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Direccion_Comun");
            entity.Property(e => e.DomicilioFiscal)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("Domicilio_Fiscal");
            entity.Property(e => e.EsIndemnizacion).HasColumnName("esIndemnizacion");
            entity.Property(e => e.Exenciones)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Exenciones1)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Exenciones2)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaInscripciOn)
                .HasColumnType("datetime")
                .HasColumnName("FechaInscripciON");
            entity.Property(e => e.Fechadquisicion).HasColumnType("datetime");
            entity.Property(e => e.Finca)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Folio)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Ibi).HasColumnName("IBI");
            entity.Property(e => e.Ibi1).HasColumnName("IBI1");
            entity.Property(e => e.Ibi2).HasColumnName("IBI2");
            entity.Property(e => e.IdMarcaAgua)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.MontoBeneficioCasaHabitacion).HasColumnName("Monto_Beneficio_CasaHabitacion");
            entity.Property(e => e.MontoBeneficioCasaHabitacion1).HasColumnName("Monto_Beneficio_CasaHabitacion1");
            entity.Property(e => e.MontoBeneficioCasaHabitacion2).HasColumnName("Monto_Beneficio_CasaHabitacion2");
            entity.Property(e => e.MontoBeneficioJubilado).HasColumnName("Monto_Beneficio_Jubilado");
            entity.Property(e => e.MontoBeneficioJubilado1).HasColumnName("Monto_Beneficio_Jubilado1");
            entity.Property(e => e.MontoBeneficioJubilado2).HasColumnName("Monto_Beneficio_Jubilado2");
            entity.Property(e => e.MontoBeneficioPropiedad).HasColumnName("Monto_Beneficio_Propiedad");
            entity.Property(e => e.MontoBeneficioPropiedad1).HasColumnName("Monto_Beneficio_Propiedad1");
            entity.Property(e => e.MontoBeneficioPropiedad2).HasColumnName("Monto_Beneficio_Propiedad2");
            entity.Property(e => e.Nap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NAP");
            entity.Property(e => e.Ncineter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("NCIneter");
            entity.Property(e => e.NombreApoderado)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Nombre_Apoderado");
            entity.Property(e => e.NombreContribuyente)
                .HasMaxLength(1053)
                .IsUnicode(false);
            entity.Property(e => e.NombrePopular)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.NombrePropietario)
                .HasMaxLength(1053)
                .IsUnicode(false);
            entity.Property(e => e.ObservacionesAlContribuyente)
                .HasMaxLength(400)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ObservacionesInternas)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ObservacionesInternas1)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ObservacionesInternas2)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Pnap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("PNAP");
            entity.Property(e => e.PorcientoBeneficioPropiedad).HasColumnName("Porciento_Beneficio_Propiedad");
            entity.Property(e => e.PorcientoBeneficioPropiedad1).HasColumnName("Porciento_Beneficio_Propiedad1");
            entity.Property(e => e.PorcientoBeneficioPropiedad2).HasColumnName("Porciento_Beneficio_Propiedad2");
            entity.Property(e => e.Procedencia)
                .HasMaxLength(105)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RefOrigenAvaluo).HasColumnName("Ref_Origen_Avaluo");
            entity.Property(e => e.RefUsoPredominante).HasColumnName("Ref_UsoPredominante");
            entity.Property(e => e.RucContrib)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RUC_CONTRIB");
            entity.Property(e => e.RucPropiet)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RUC_PROPIET");
            entity.Property(e => e.SuperficieEdificada).HasColumnName("Superficie_Edificada");
            entity.Property(e => e.SuperficieEdificada1).HasColumnName("Superficie_Edificada1");
            entity.Property(e => e.SuperficieEdificada2).HasColumnName("Superficie_Edificada2");
            entity.Property(e => e.TelefonosContrib)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TELEFONOS_CONTRIB");
            entity.Property(e => e.TelefonosPropiet)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TELEFONOS_PROPIET");
            entity.Property(e => e.TipoValoracion)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.TipoValoracion1)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.TipoValoracion2)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Tomo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.UsoPredominante)
                .HasMaxLength(1051)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ValorCatastral).HasColumnName("Valor_Catastral");
            entity.Property(e => e.ValorMejorasEdifciaciones1).HasColumnName("ValorMejoras_Edifciaciones1");
            entity.Property(e => e.ValorMejorasEdifciaciones2).HasColumnName("ValorMejoras_Edifciaciones2");
            entity.Property(e => e.ValorMejorasEdificaciones).HasColumnName("ValorMejoras_Edificaciones");
        });

        modelBuilder.Entity<VSuamCertificadosEmitidosIneter>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_SUAM_CERTIFICADOS_EMITIDOS_INETER");

            entity.Property(e => e.ActualizadoAlma).HasColumnName("Actualizado_Alma");
            entity.Property(e => e.ActualizarAlma).HasColumnName("Actualizar_Alma");
            entity.Property(e => e.Adquirente).HasMaxLength(500);
            entity.Property(e => e.AreaMatriz)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Area_Matriz");
            entity.Property(e => e.AreaNueva)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Area_Nueva");
            entity.Property(e => e.CatAnalisisAlma).HasColumnName("CatAnalisis_Alma");
            entity.Property(e => e.DireccionMatriz).HasColumnName("Direccion_Matriz");
            entity.Property(e => e.DireccionNueva).HasColumnName("Direccion_Nueva");
            entity.Property(e => e.Drasiento)
                .HasMaxLength(255)
                .HasColumnName("DRAsiento");
            entity.Property(e => e.Drfinca)
                .HasMaxLength(255)
                .HasColumnName("DRFinca");
            entity.Property(e => e.Drnap)
                .HasMaxLength(255)
                .HasColumnName("DRNAP");
            entity.Property(e => e.Enajenante).HasMaxLength(500);
            entity.Property(e => e.FechaActualizacionAlma)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Actualizacion_Alma");
            entity.Property(e => e.FechaEmision).HasColumnType("date");
            entity.Property(e => e.FechaUpload)
                .HasColumnType("datetime")
                .HasColumnName("fechaUpload");
            entity.Property(e => e.IdLote).HasColumnName("idLote");
            entity.Property(e => e.IdentificacionA).HasMaxLength(255);
            entity.Property(e => e.IdentificacionE).HasMaxLength(255);
            entity.Property(e => e.MapaParcelaMatriz)
                .HasMaxLength(255)
                .HasColumnName("MapaParcela_Matriz");
            entity.Property(e => e.MapaParcelaNueva)
                .HasMaxLength(255)
                .HasColumnName("MapaParcela_Nueva");
            entity.Property(e => e.Municipio).HasMaxLength(255);
            entity.Property(e => e.NcMatriz)
                .HasMaxLength(255)
                .HasColumnName("NC_Matriz");
            entity.Property(e => e.NcNueva)
                .HasMaxLength(255)
                .HasColumnName("NC_Nueva");
            entity.Property(e => e.NumeroCertificado).HasMaxLength(255);
            entity.Property(e => e.NumeroTransaccion).HasMaxLength(255);
            entity.Property(e => e.ObjTramite).HasMaxLength(255);
            entity.Property(e => e.ObservacionAlma).HasColumnName("Observacion_Alma");
            entity.Property(e => e.PkRegistro).HasColumnName("pkRegistro");
            entity.Property(e => e.TipoActualizacionAlma).HasColumnName("TipoActualizacion_Alma");
            entity.Property(e => e.TipoCertificado).HasMaxLength(255);
            entity.Property(e => e.TipoIdentificacionA).HasMaxLength(255);
            entity.Property(e => e.TipoIdentificacionE).HasMaxLength(255);
            entity.Property(e => e.UserRevisa)
                .HasMaxLength(255)
                .HasColumnName("User_Revisa");
            entity.Property(e => e.UserUpload)
                .HasMaxLength(255)
                .HasColumnName("userUpload");
        });

        modelBuilder.Entity<VSuamCertificadosInscritosIneter>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_SUAM_CERTIFICADOS_INSCRITOS_INETER");

            entity.Property(e => e.ActualizadoAlma).HasColumnName("Actualizado_Alma");
            entity.Property(e => e.ActualizarAlma).HasColumnName("Actualizar_Alma");
            entity.Property(e => e.Adquirente).HasMaxLength(500);
            entity.Property(e => e.AreaMatriz)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Area_Matriz");
            entity.Property(e => e.AreaNueva)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Area_Nueva");
            entity.Property(e => e.Asiento)
                .HasMaxLength(255)
                .HasColumnName("asiento");
            entity.Property(e => e.CatAnalisisAlma).HasColumnName("CatAnalisis_Alma");
            entity.Property(e => e.DireccionMatriz).HasColumnName("Direccion_Matriz");
            entity.Property(e => e.DireccionNueva).HasColumnName("Direccion_Nueva");
            entity.Property(e => e.Drasiento)
                .HasMaxLength(255)
                .HasColumnName("DRAsiento");
            entity.Property(e => e.Drfinca)
                .HasMaxLength(255)
                .HasColumnName("DRFinca");
            entity.Property(e => e.Drnap)
                .HasMaxLength(255)
                .HasColumnName("DRNAP");
            entity.Property(e => e.Enajenante).HasMaxLength(500);
            entity.Property(e => e.FechaActualizacionAlma)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Actualizacion_Alma");
            entity.Property(e => e.FechaActualizacionCf)
                .HasColumnType("date")
                .HasColumnName("FechaActualizacionCF");
            entity.Property(e => e.FechaEmision).HasColumnType("date");
            entity.Property(e => e.FechaUpload)
                .HasColumnType("datetime")
                .HasColumnName("fechaUpload");
            entity.Property(e => e.Finca).HasMaxLength(255);
            entity.Property(e => e.Folio)
                .HasMaxLength(255)
                .HasColumnName("folio");
            entity.Property(e => e.IdLote).HasColumnName("idLote");
            entity.Property(e => e.IdentificacionA).HasMaxLength(255);
            entity.Property(e => e.IdentificacionE).HasMaxLength(255);
            entity.Property(e => e.MapaParcelaMatriz)
                .HasMaxLength(255)
                .HasColumnName("MapaParcela_Matriz");
            entity.Property(e => e.MapaParcelaNueva)
                .HasMaxLength(255)
                .HasColumnName("MapaParcela_Nueva");
            entity.Property(e => e.Municipio).HasMaxLength(255);
            entity.Property(e => e.Nap)
                .HasMaxLength(255)
                .HasColumnName("nap");
            entity.Property(e => e.NcMatriz)
                .HasMaxLength(255)
                .HasColumnName("NC_Matriz");
            entity.Property(e => e.NcNueva)
                .HasMaxLength(255)
                .HasColumnName("NC_Nueva");
            entity.Property(e => e.NumeroCertificado).HasMaxLength(255);
            entity.Property(e => e.NumeroTransaccion).HasMaxLength(255);
            entity.Property(e => e.ObjTramite).HasMaxLength(255);
            entity.Property(e => e.ObservacionAlma).HasColumnName("Observacion_Alma");
            entity.Property(e => e.PkRegistro).HasColumnName("pkRegistro");
            entity.Property(e => e.TipoActualizacionAlma).HasColumnName("TipoActualizacion_Alma");
            entity.Property(e => e.TipoCertificado).HasMaxLength(255);
            entity.Property(e => e.TipoIdentificacionA).HasMaxLength(255);
            entity.Property(e => e.TipoIdentificacionE).HasMaxLength(255);
            entity.Property(e => e.Tomo)
                .HasMaxLength(255)
                .HasColumnName("tomo");
            entity.Property(e => e.UserRevisa)
                .HasMaxLength(255)
                .HasColumnName("User_Revisa");
            entity.Property(e => e.UserUpload)
                .HasMaxLength(255)
                .HasColumnName("userUpload");
        });

        modelBuilder.Entity<VSuamDeuda>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_SUAM_Deudas");

            entity.Property(e => e.AnnoFiscal).HasColumnName("annoFiscal");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Deuda).HasColumnName("deuda");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Multa).HasColumnName("multa");
        });

        modelBuilder.Entity<VSuamRegistroConbtribuyente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_SUAM_REGISTRO_CONBTRIBUYENTES", "SUAM");

            entity.Property(e => e.Cedula)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CedulaApoderado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cedula_Apoderado");
            entity.Property(e => e.CodigoScn4)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CodigoSCN4");
            entity.Property(e => e.DomicilioFiscal)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("Domicilio_Fiscal");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMail");
            entity.Property(e => e.Identificacion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Idpropietario).HasColumnName("IDPROPIETARIO");
            entity.Property(e => e.NombreApoderado)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Nombre_Apoderado");
            entity.Property(e => e.Personeria)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("PERSONERIA");
            entity.Property(e => e.Propietario)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("PROPIETARIO");
            entity.Property(e => e.RefPersoneria).HasColumnName("Ref_Personeria");
            entity.Property(e => e.Ruc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("RUC");
            entity.Property(e => e.Sigpersoneria)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGPERSONERIA");
            entity.Property(e => e.Telefonos)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VcalcEdificacione>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Calc_Edificaciones");

            entity.ToTable("VCalc_Edificaciones");

            entity.Property(e => e.C10ventanas).HasColumnName("C10Ventanas");
            entity.Property(e => e.C11sanitarios).HasColumnName("C11Sanitarios");
            entity.Property(e => e.C12agua).HasColumnName("C12Agua");
            entity.Property(e => e.C13alcantarillado).HasColumnName("C13Alcantarillado");
            entity.Property(e => e.C14electricidad).HasColumnName("C14Electricidad");
            entity.Property(e => e.C15gas).HasColumnName("C15Gas");
            entity.Property(e => e.C16telefono).HasColumnName("C16Telefono");
            entity.Property(e => e.C17habitaciones).HasColumnName("C17Habitaciones");
            entity.Property(e => e.C18aseos).HasColumnName("C18Aseos");
            entity.Property(e => e.C19bannos).HasColumnName("C19Bannos");
            entity.Property(e => e.C1cieloRaso).HasColumnName("C1CieloRaso");
            entity.Property(e => e.C20total).HasColumnName("C20Total");
            entity.Property(e => e.C25estrTecho).HasColumnName("C25EstrTecho");
            entity.Property(e => e.C26entrepiso).HasColumnName("C26Entrepiso");
            entity.Property(e => e.C2artefElectricos).HasColumnName("C2ArtefElectricos");
            entity.Property(e => e.C3paredExterior).HasColumnName("C3ParedExterior");
            entity.Property(e => e.C4paredInterior).HasColumnName("C4ParedInterior");
            entity.Property(e => e.C5acabInterior).HasColumnName("C5AcabInterior");
            entity.Property(e => e.C62estructTecho).HasColumnName("C6_2EstructTecho");
            entity.Property(e => e.C6cubierta).HasColumnName("C6Cubierta");
            entity.Property(e => e.C7acabExterior).HasColumnName("C7AcabExterior");
            entity.Property(e => e.C8pisos).HasColumnName("C8Pisos");
            entity.Property(e => e.C9puertas).HasColumnName("C9Puertas");
            entity.Property(e => e.EsCalculado).HasColumnName("esCalculado");
            entity.Property(e => e.FactorMj5).HasColumnName("FactorMJ5");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.RefTipoConstruccion).HasColumnName("Ref_TipoConstruccion");
            entity.Property(e => e.SuperficieComun).HasColumnName("Superficie_Comun");
            entity.Property(e => e.ValorBruto).HasColumnName("Valor_Bruto");
            entity.Property(e => e.ValorBrutoComun).HasColumnName("Valor_Bruto_Comun");
            entity.Property(e => e.ValorMaquinarias).HasColumnName("Valor_Maquinarias");
            entity.Property(e => e.ValorMejoras).HasColumnName("Valor_Mejoras");
            entity.Property(e => e.ValorNeto).HasColumnName("Valor_Neto");
        });

        modelBuilder.Entity<VcalcEdificacionesMejora>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_VCalc_Edificaciones_Mejoras");

            entity.ToTable("VCalc_EdificacionesMejoras");

            entity.Property(e => e.EsCalculado).HasColumnName("esCalculado");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.VidaUtil).HasColumnName("Vida_Util");
        });

        modelBuilder.Entity<VcalcIbi>(entity =>
        {
            entity.ToTable("VCalc_IBI");

            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Ibi).HasColumnName("IBI");
            entity.Property(e => e.MontoBeneficioCasaHabitacion).HasColumnName("Monto_Beneficio_CasaHabitacion");
            entity.Property(e => e.MontoBeneficioJubilado).HasColumnName("Monto_Beneficio_Jubilado");
            entity.Property(e => e.MontoBeneficioPropiedad).HasColumnName("Monto_Beneficio_Propiedad");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ObservacionesAlContribuyente)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.PorcientoBeneficioPropiedad).HasColumnName("Porciento_Beneficio_Propiedad");
            entity.Property(e => e.RefTipoValoracion).HasColumnName("Ref_TipoValoracion");
            entity.Property(e => e.ValorCatastral).HasColumnName("Valor_Catastral");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.VcalcIbis)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_IdOperador_VCalc_IBI");

            entity.HasOne(d => d.IdPropiedadNavigation).WithMany(p => p.VcalcIbis)
                .HasForeignKey(d => d.IdPropiedad)
                .HasConstraintName("FK_VCalc_IBI_PD_Propiedades");

            entity.HasOne(d => d.RefTipoValoracionNavigation).WithMany(p => p.VcalcIbis)
                .HasForeignKey(d => d.RefTipoValoracion)
                .HasConstraintName("FK_VCalc_IBI_REF_TipoValoracion_0_0");
        });

        modelBuilder.Entity<VcalcMaquinaria>(entity =>
        {
            entity.ToTable("VCalc_Maquinarias");

            entity.Property(e => e.EsCalculado).HasColumnName("esCalculado");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.XedoConser).HasColumnName("xedoConser");
        });

        modelBuilder.Entity<VcalcPropiedade>(entity =>
        {
            entity.ToTable("VCalc_Propiedades");

            entity.Property(e => e.CbuterrenoAplicado).HasColumnName("CBUTerrenoAplicado");
            entity.Property(e => e.Fact).HasColumnName("FACT");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.K55FactorUso).HasColumnName("K55_FactorUso");
            entity.Property(e => e.Mk11).HasColumnName("MK11");
            entity.Property(e => e.Mk12).HasColumnName("MK12");
            entity.Property(e => e.Mk13).HasColumnName("MK13");
            entity.Property(e => e.RefTipoValoracion).HasColumnName("Ref_TipoValoracion");
            entity.Property(e => e.SuperficieEdificada).HasColumnName("Superficie_Edificada");
            entity.Property(e => e.ValorBcc).HasColumnName("ValorBCC");
            entity.Property(e => e.ValorEdifBcc).HasColumnName("ValorEdifBCC");
            entity.Property(e => e.ValorMaquinariasBcc).HasColumnName("ValorMaquinariasBCC");
            entity.Property(e => e.ValorMejorasBcc).HasColumnName("ValorMejorasBCC");
            entity.Property(e => e.ValorMejorasEdifBcc).HasColumnName("ValorMejorasEdifBCC");
            entity.Property(e => e.ValorMejorasEdificaciones).HasColumnName("ValorMejoras_Edificaciones");
            entity.Property(e => e.ValorTerrenoBcc).HasColumnName("ValorTerrenoBCC");
            entity.Property(e => e.ValorTotalBcc).HasColumnName("ValorTotalBCC");

            entity.HasOne(d => d.IdOperadorNavigation).WithMany(p => p.VcalcPropiedades)
                .HasForeignKey(d => d.IdOperador)
                .HasConstraintName("FK_VCalc_Predios_OpAlfa");

            entity.HasOne(d => d.IdPropiedadNavigation).WithMany(p => p.VcalcPropiedades)
                .HasForeignKey(d => d.IdPropiedad)
                .HasConstraintName("FK_IdPropiedad_VCalc_Propiedad");

            entity.HasOne(d => d.RefTipoValoracionNavigation).WithMany(p => p.VcalcPropiedades)
                .HasForeignKey(d => d.RefTipoValoracion)
                .HasConstraintName("FK_Ref_TipoValoracion_VCalc_Pr");
        });

        modelBuilder.Entity<VcalcPropiedadesMejora>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_VCalc_Mejoras");

            entity.ToTable("VCalc_PropiedadesMejoras");

            entity.Property(e => e.EsCalculado).HasColumnName("esCalculado");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.VidaUtil).HasColumnName("Vida_Util");
        });

        modelBuilder.Entity<VcalcRetencione>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__VCALC_RE__3214EC276502B1F2");

            entity.ToTable("VCALC_RETENCIONES");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AnnoFiscal).HasColumnName("annoFiscal");
            entity.Property(e => e.CausaSoporte)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("causa_soporte");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("codigoSisCat");
            entity.Property(e => e.IdPropiedad).HasColumnName("idPropiedad");
            entity.Property(e => e.RetencionActiva).HasColumnName("retencionActiva");
        });

        modelBuilder.Entity<VrEdificacione>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VR_EDIFICACIONES");

            entity.Property(e => e.AccesoAgua).HasColumnName("Acceso_Agua");
            entity.Property(e => e.AccesoAlcantarillado).HasColumnName("Acceso_Alcantarillado");
            entity.Property(e => e.AccesoCableTv).HasColumnName("Acceso_CableTV");
            entity.Property(e => e.AccesoElectricidad).HasColumnName("Acceso_Electricidad");
            entity.Property(e => e.AccesoTelefono).HasColumnName("Acceso_Telefono");
            entity.Property(e => e.AnnoConstruccion).HasColumnName("Anno_Construccion");
            entity.Property(e => e.AnnoRemodelacion).HasColumnName("Anno_Remodelacion");
            entity.Property(e => e.CantAseos).HasColumnName("Cant_Aseos");
            entity.Property(e => e.CantBannos).HasColumnName("Cant_Bannos");
            entity.Property(e => e.CantHabitaciones).HasColumnName("Cant_Habitaciones");
            entity.Property(e => e.CbuedifDirecto).HasColumnName("CBUEdifDirecto");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaDelineacion).HasColumnType("date");
            entity.Property(e => e.FechaGrafico).HasColumnType("date");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.IdOperadorGrafico).HasColumnName("IdOperador_Grafico");
            entity.Property(e => e.Nombre)
                .HasMaxLength(500)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Operadores)
                .HasMaxLength(43)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.PorcientoRemodelacion309).HasColumnName("Porciento_Remodelacion_309");
            entity.Property(e => e.RefAcabadoExterior318).HasColumnName("Ref_AcabadoExterior_318");
            entity.Property(e => e.RefAcabadoExteriorCalidad).HasColumnName("Ref_AcabadoExterior_Calidad");
            entity.Property(e => e.RefAcabadoInterior318).HasColumnName("Ref_AcabadoInterior_318");
            entity.Property(e => e.RefAcabadoInteriorCalidad).HasColumnName("Ref_AcabadoInterior_Calidad");
            entity.Property(e => e.RefAcabadoPisos320).HasColumnName("Ref_AcabadoPisos320");
            entity.Property(e => e.RefAcabadoPisosCalidad314).HasColumnName("Ref_AcabadoPisos_Calidad_314");
            entity.Property(e => e.RefAltura312).HasColumnName("Ref_Altura_312");
            entity.Property(e => e.RefArtefactosElectricos325).HasColumnName("Ref_ArtefactosElectricos_325");
            entity.Property(e => e.RefArtefactosSaniatrios324).HasColumnName("Ref_ArtefactosSaniatrios_324");
            entity.Property(e => e.RefCieloRaso313).HasColumnName("Ref_CieloRaso_313");
            entity.Property(e => e.RefCieloRasoCalidad314).HasColumnName("Ref_CieloRaso_Calidad_314");
            entity.Property(e => e.RefCubiertaTecho321).HasColumnName("Ref_CubiertaTecho_321");
            entity.Property(e => e.RefCubiertaTechoCalidad314).HasColumnName("Ref_CubiertaTecho_Calidad_314");
            entity.Property(e => e.RefDestino326).HasColumnName("Ref_Destino_326");
            entity.Property(e => e.RefEntrePisosCalidad314).HasColumnName("Ref_EntrePisos_Calidad_314");
            entity.Property(e => e.RefEntrepisos322).HasColumnName("Ref_Entrepisos_322");
            entity.Property(e => e.RefEstadoConservacion310).HasColumnName("Ref_Estado_Conservacion_310");
            entity.Property(e => e.RefEstructuraParedExt318).HasColumnName("Ref_EstructuraParedExt_318");
            entity.Property(e => e.RefEstructuraParedInt318).HasColumnName("Ref_EstructuraParedInt_318");
            entity.Property(e => e.RefEstructuraTecho319).HasColumnName("Ref_EstructuraTecho_319");
            entity.Property(e => e.RefEstructuraTechoCalidad).HasColumnName("Ref_EstructuraTecho_Calidad");
            entity.Property(e => e.RefGrupoValorEdifUniforme).HasColumnName("Ref_GrupoValorEdifUniforme");
            entity.Property(e => e.RefInstalHidrosanitaria326).HasColumnName("Ref_InstalHidrosanitaria_326");
            entity.Property(e => e.RefInstalacionElectrica315).HasColumnName("Ref_InstalacionElectrica_315");
            entity.Property(e => e.RefParedesExteriores316).HasColumnName("Ref_ParedesExteriores_316");
            entity.Property(e => e.RefParedesExterioresCalidad).HasColumnName("Ref_ParedesExteriores_Calidad");
            entity.Property(e => e.RefParedesInteriores317).HasColumnName("Ref_ParedesInteriores_317");
            entity.Property(e => e.RefParedesInterioresCalidad).HasColumnName("Ref_ParedesInteriores_Calidad");
            entity.Property(e => e.RefPuertas323).HasColumnName("Ref_Puertas_323");
            entity.Property(e => e.RefVentanas323).HasColumnName("Ref_Ventanas_323");
            entity.Property(e => e.Sigacabext)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGACABEXT");
            entity.Property(e => e.Sigacabextcalidad)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGACABEXTCALIDAD");
            entity.Property(e => e.Sigacabint)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGACABINT");
            entity.Property(e => e.Sigacabintcalidad)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGACABINTCALIDAD");
            entity.Property(e => e.Sigacabpiso)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGACABPISO");
            entity.Property(e => e.Sigacabpisoscalidad)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGACABPISOSCALIDAD");
            entity.Property(e => e.Sigaltura)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGALTURA");
            entity.Property(e => e.Sigartefelectr)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGARTEFELECTR");
            entity.Property(e => e.Sigartefsanit)
                .HasMaxLength(105)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGARTEFSANIT");
            entity.Property(e => e.Sigcalidadcieloraso)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGCALIDADCIELORASO");
            entity.Property(e => e.Sigcieloraso)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGCIELORASO");
            entity.Property(e => e.Sigcubierta)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGCUBIERTA");
            entity.Property(e => e.Sigcubiertacalidad)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGCUBIERTACALIDAD");
            entity.Property(e => e.Sigdestino)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGDESTINO");
            entity.Property(e => e.Sigentrepcalidad)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGENTREPCALIDAD");
            entity.Property(e => e.Sigestado)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGESTADO");
            entity.Property(e => e.Sigestrparedext)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGESTRPAREDEXT");
            entity.Property(e => e.Sigestrparedint)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGESTRPAREDINT");
            entity.Property(e => e.Sigestrtecho)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGESTRTECHO");
            entity.Property(e => e.Sigestrtechocalidad)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGESTRTECHOCALIDAD");
            entity.Property(e => e.Sigfentrepisos)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGFENTREPISOS");
            entity.Property(e => e.Siginstalsanit)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGINSTALSANIT");
            entity.Property(e => e.Siginstelec)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGINSTELEC");
            entity.Property(e => e.Sigparext)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGPAREXT");
            entity.Property(e => e.Sigparextcalidad)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGPAREXTCALIDAD");
            entity.Property(e => e.Sigparint)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGPARINT");
            entity.Property(e => e.Sigparintcalidad)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGPARINTCALIDAD");
            entity.Property(e => e.Sigpuertas)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGPUERTAS");
            entity.Property(e => e.Sigventanas)
                .HasMaxLength(104)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGVENTANAS");
            entity.Property(e => e.SuperficieComun).HasColumnName("Superficie_Comun");
        });

        modelBuilder.Entity<VrMaquinaria>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VR_MAQUINARIAS");

            entity.Property(e => e.AnnoInstalacion).HasColumnName("Anno_Instalacion");
            entity.Property(e => e.AnnoRefaccion).HasColumnName("Anno_Refaccion");
            entity.Property(e => e.Capacidad)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Costo).HasColumnName("COSTO");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.EstadoConservacion)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Estado_Conservacion");
            entity.Property(e => e.FuenteEnergia)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Fuente_Energia");
            entity.Property(e => e.Idpredio).HasColumnName("IDPREDIO");
            entity.Property(e => e.Marca)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Modelo)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.NumeroSerie)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Numero_Serie");
            entity.Property(e => e.Operadores)
                .HasMaxLength(21)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.PorcientoRefaccion).HasColumnName("Porciento_Refaccion");
            entity.Property(e => e.ValorNeto).HasColumnName("VALOR_NETO");
            entity.Property(e => e.VidaUtil).HasColumnName("Vida_Util");
        });

        modelBuilder.Entity<VrMejorasedif>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VR_MEJORASEDIF");

            entity.Property(e => e.AnnoConstruccion).HasColumnName("Anno_Construccion");
            entity.Property(e => e.Mejora)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("MEJORA");
            entity.Property(e => e.RefCalidad314).HasColumnName("Ref_Calidad_314");
            entity.Property(e => e.RefMejora).HasColumnName("Ref_Mejora");
            entity.Property(e => e.Sigcalidad)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGCALIDAD");
            entity.Property(e => e.Sigmejora)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGMEJORA");
        });

        modelBuilder.Entity<VrMejorasterreno>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VR_MEJORASTERRENO");

            entity.Property(e => e.AnnoConstruccion).HasColumnName("Anno_Construccion");
            entity.Property(e => e.Mejora)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("MEJORA");
            entity.Property(e => e.RefCalidad).HasColumnName("Ref_Calidad");
            entity.Property(e => e.RefMejora).HasColumnName("Ref_Mejora");
            entity.Property(e => e.Sigcalidad)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGCALIDAD");
            entity.Property(e => e.Sigmejora)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGMEJORA");
        });

        modelBuilder.Entity<VrPredio>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VR_PREDIOS");

            entity.Property(e => e.Asiento)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CodMatriz)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("COD_MATRIZ");
            entity.Property(e => e.Codigosiscat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("CODIGOSISCAT");
            entity.Property(e => e.Contribuyente)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("CONTRIBUYENTE");
            entity.Property(e => e.DescOrigenAvaluo)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("DESC_ORIGEN_AVALUO");
            entity.Property(e => e.DireccionComun)
                .HasMaxLength(1349)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Direccion_Comun");
            entity.Property(e => e.EsIndemnizacion).HasColumnName("esIndemnizacion");
            entity.Property(e => e.Exencion)
                .HasMaxLength(106)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("EXENCION");
            entity.Property(e => e.FechaInscripciOn)
                .HasColumnType("datetime")
                .HasColumnName("FechaInscripciON");
            entity.Property(e => e.Fechadquisicion).HasColumnType("datetime");
            entity.Property(e => e.Finca)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("FINCA");
            entity.Property(e => e.Folio)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("FOLIO");
            entity.Property(e => e.FrenteCalle).HasColumnName("Frente_Calle");
            entity.Property(e => e.Idpredio).HasColumnName("IDPREDIO");
            entity.Property(e => e.LongitudFachada).HasColumnName("Longitud_Fachada");
            entity.Property(e => e.LongitudFondo).HasColumnName("Longitud_Fondo");
            entity.Property(e => e.Mpineter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("MPIneter");
            entity.Property(e => e.Nap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NAP");
            entity.Property(e => e.Ncineter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("NCIneter");
            entity.Property(e => e.NumTramite)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ObservacionesInternas)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Operadores)
                .HasMaxLength(43)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERADORES");
            entity.Property(e => e.Pnap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("PNAP");
            entity.Property(e => e.RefDrenaje305).HasColumnName("Ref_Drenaje_305");
            entity.Property(e => e.RefForma303).HasColumnName("Ref_Forma_303");
            entity.Property(e => e.RefNivel306).HasColumnName("Ref_Nivel_306");
            entity.Property(e => e.RefOrigenAvaluo).HasColumnName("Ref_Origen_Avaluo");
            entity.Property(e => e.RefTopografia304).HasColumnName("Ref_Topografia_304");
            entity.Property(e => e.RefUsoPredominante).HasColumnName("Ref_UsoPredominante");
            entity.Property(e => e.RegimenPh).HasColumnName("RegimenPH");
            entity.Property(e => e.Sigdispagua)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGDISPAGUA");
            entity.Property(e => e.Sigdrenaje)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGDRENAJE");
            entity.Property(e => e.Sigforma)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGFORMA");
            entity.Property(e => e.Signivel)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGNIVEL");
            entity.Property(e => e.Sigrend)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGREND");
            entity.Property(e => e.Sigtecn)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGTECN");
            entity.Property(e => e.Sigtopografia)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGTOPOGRAFIA");
            entity.Property(e => e.SuperficieCartografica).HasColumnName("Superficie_Cartografica");
            entity.Property(e => e.SuperficieEdificada).HasColumnName("Superficie_Edificada");
            entity.Property(e => e.SuperficieLegal).HasColumnName("Superficie_Legal");
            entity.Property(e => e.TipoValoracion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Tomo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Usopredominante)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("USOPREDOMINANTE");
            entity.Property(e => e.Zonavalor)
                .HasMaxLength(521)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ZONAVALOR");
        });

        modelBuilder.Entity<VrViascolindante>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VR_VIASCOLINDANTES");

            entity.Property(e => e.AccesoPrincipal).HasColumnName("Acceso_Principal");
            entity.Property(e => e.CodVia)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.LongitudFrente).HasColumnName("Longitud_Frente");
            entity.Property(e => e.RefRevestimientoCalzada).HasColumnName("Ref_Revestimiento_Calzada");
            entity.Property(e => e.Sigrevestimiento)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("SIGRevestimiento");
            entity.Property(e => e.ZonaValor)
                .HasMaxLength(521)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<XHEdEdificacione>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hED_Edificaciones");

            entity.ToTable("xH_ED_Edificaciones");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.AccesoAgua).HasColumnName("Acceso_Agua");
            entity.Property(e => e.AccesoAlcantarillado).HasColumnName("Acceso_Alcantarillado");
            entity.Property(e => e.AccesoCableTv).HasColumnName("Acceso_CableTV");
            entity.Property(e => e.AccesoElectricidad).HasColumnName("Acceso_Electricidad");
            entity.Property(e => e.AccesoTelefono).HasColumnName("Acceso_Telefono");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.AnnoConstruccion).HasColumnName("Anno_Construccion");
            entity.Property(e => e.AnnoRemodelacion).HasColumnName("Anno_Remodelacion");
            entity.Property(e => e.CantAseos).HasColumnName("Cant_Aseos");
            entity.Property(e => e.CantBannos).HasColumnName("Cant_Bannos");
            entity.Property(e => e.CantHabitaciones).HasColumnName("Cant_Habitaciones");
            entity.Property(e => e.CbuedifDirecto).HasColumnName("CBUEdifDirecto");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaDelineacion).HasColumnType("date");
            entity.Property(e => e.FechaGrafico).HasColumnType("date");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.IdBcc).HasColumnName("IdBCC");
            entity.Property(e => e.IdOperadorGrafico).HasColumnName("IdOperador_Grafico");
            entity.Property(e => e.Nombre)
                .HasMaxLength(500)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
            entity.Property(e => e.PorcientoRemodelacion309).HasColumnName("Porciento_Remodelacion_309");
            entity.Property(e => e.RefAcabadoExterior318).HasColumnName("Ref_AcabadoExterior_318");
            entity.Property(e => e.RefAcabadoExteriorCalidad).HasColumnName("Ref_AcabadoExterior_Calidad");
            entity.Property(e => e.RefAcabadoInterior318).HasColumnName("Ref_AcabadoInterior_318");
            entity.Property(e => e.RefAcabadoInteriorCalidad).HasColumnName("Ref_AcabadoInterior_Calidad");
            entity.Property(e => e.RefAcabadoPisos320).HasColumnName("Ref_AcabadoPisos320");
            entity.Property(e => e.RefAcabadoPisosCalidad314).HasColumnName("Ref_AcabadoPisos_Calidad_314");
            entity.Property(e => e.RefAltura312).HasColumnName("Ref_Altura_312");
            entity.Property(e => e.RefArquitectura311).HasColumnName("Ref_Arquitectura311");
            entity.Property(e => e.RefArtefactosElectricos325).HasColumnName("Ref_ArtefactosElectricos_325");
            entity.Property(e => e.RefArtefactosSaniatrios324).HasColumnName("Ref_ArtefactosSaniatrios_324");
            entity.Property(e => e.RefCieloRaso313).HasColumnName("Ref_CieloRaso_313");
            entity.Property(e => e.RefCieloRasoCalidad314).HasColumnName("Ref_CieloRaso_Calidad_314");
            entity.Property(e => e.RefCubiertaTecho321).HasColumnName("Ref_CubiertaTecho_321");
            entity.Property(e => e.RefCubiertaTechoCalidad314).HasColumnName("Ref_CubiertaTecho_Calidad_314");
            entity.Property(e => e.RefDeseabilidad343).HasColumnName("Ref_Deseabilidad_343");
            entity.Property(e => e.RefDestino326).HasColumnName("Ref_Destino_326");
            entity.Property(e => e.RefEntrePisosCalidad314).HasColumnName("Ref_EntrePisos_Calidad_314");
            entity.Property(e => e.RefEntrepisos322).HasColumnName("Ref_Entrepisos_322");
            entity.Property(e => e.RefEstadoConservacion310).HasColumnName("Ref_Estado_Conservacion_310");
            entity.Property(e => e.RefEstructuraParedExt318).HasColumnName("Ref_EstructuraParedExt_318");
            entity.Property(e => e.RefEstructuraParedExtCalidad).HasColumnName("Ref_EstructuraParedExt_Calidad");
            entity.Property(e => e.RefEstructuraParedInt318).HasColumnName("Ref_EstructuraParedInt_318");
            entity.Property(e => e.RefEstructuraParedIntCalidad).HasColumnName("Ref_EstructuraParedInt_Calidad");
            entity.Property(e => e.RefEstructuraTecho319).HasColumnName("Ref_EstructuraTecho_319");
            entity.Property(e => e.RefEstructuraTechoCalidad).HasColumnName("Ref_EstructuraTecho_Calidad");
            entity.Property(e => e.RefGrupoValorEdifUniforme).HasColumnName("Ref_GrupoValorEdifUniforme");
            entity.Property(e => e.RefInstalHidrosanitaria326).HasColumnName("Ref_InstalHidrosanitaria_326");
            entity.Property(e => e.RefInstalacionElectrica315).HasColumnName("Ref_InstalacionElectrica_315");
            entity.Property(e => e.RefParedesExteriores316).HasColumnName("Ref_ParedesExteriores_316");
            entity.Property(e => e.RefParedesExterioresCalidad).HasColumnName("Ref_ParedesExteriores_Calidad");
            entity.Property(e => e.RefParedesInteriores317).HasColumnName("Ref_ParedesInteriores_317");
            entity.Property(e => e.RefParedesInterioresCalidad).HasColumnName("Ref_ParedesInteriores_Calidad");
            entity.Property(e => e.RefPuertas323).HasColumnName("Ref_Puertas_323");
            entity.Property(e => e.RefUsoPredominante346).HasColumnName("Ref_UsoPredominante346");
            entity.Property(e => e.RefVentanas323).HasColumnName("Ref_Ventanas_323");
        });

        modelBuilder.Entity<XHEdMejora>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hED_Mejoras");

            entity.ToTable("xH_ED_Mejoras");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.AnnoConstruccion).HasColumnName("Anno_Construccion");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
            entity.Property(e => e.RefCalidad314).HasColumnName("Ref_Calidad_314");
            entity.Property(e => e.RefMejora).HasColumnName("REF_Mejora");
        });

        modelBuilder.Entity<XHLnkPhBcc>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hPH_BCC");

            entity.ToTable("xH_LNK_PH_BCC");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.IdBcc).HasColumnName("IdBCC");
            entity.Property(e => e.IdPh).HasColumnName("IdPH");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
        });

        modelBuilder.Entity<XHLnkPropiedadesColindancia>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hLNKPropiedadesColindancias");

            entity.ToTable("xH_LNK_Propiedades_Colindancias");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.AccesoPrincipal).HasColumnName("Acceso_Principal");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.LongitudFrente).HasColumnName("Longitud_Frente");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
            entity.Property(e => e.RefRevestimientoCalzada).HasColumnName("Ref_Revestimiento_Calzada");
        });

        modelBuilder.Entity<XHLnkPropiedadesPropietario>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hLNKPropiedadesPropietarios");

            entity.ToTable("xH_LNK_Propiedades_Propietarios");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.Asiento)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaInscripciOn)
                .HasColumnType("datetime")
                .HasColumnName("FechaInscripciON");
            entity.Property(e => e.Fechadquisicion).HasColumnType("datetime");
            entity.Property(e => e.Finca)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Folio)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Nap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("NAP");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
            entity.Property(e => e.Tomo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<XHMzBarrio>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hBarrios");

            entity.ToTable("xH_MZ_Barrios");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaGrafico).HasColumnType("date");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.NombreAbreviado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
            entity.Property(e => e.RefTipoBarrio).HasColumnName("Ref_TipoBarrio");
        });

        modelBuilder.Entity<XHMzManzana>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hMZ_Manzanas");

            entity.ToTable("xH_MZ_Manzanas");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.AreaMinima).HasColumnName("Area_Minima");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FactorOcupacionSuelo).HasColumnName("Factor_Ocupacion_Suelo");
            entity.Property(e => e.FactorOcupacionTotal).HasColumnName("Factor_Ocupacion_Total");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaDelineado).HasColumnType("date");
            entity.Property(e => e.FechaGrafico).HasColumnType("date");
            entity.Property(e => e.IdOperadorGrafico).HasColumnName("IdOperador_Grafico");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
        });

        modelBuilder.Entity<XHMzMejorasVia>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hMejorasVias");

            entity.ToTable("xH_MZ_MejorasVias");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.AnnoConstruccion).HasColumnName("Anno_Construccion");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
            entity.Property(e => e.RefCalidad).HasColumnName("Ref_Calidad");
            entity.Property(e => e.RefMejora).HasColumnName("Ref_Mejora");
        });

        modelBuilder.Entity<XHMzUsosPermitido>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hMZ_Usos_Permitidos");

            entity.ToTable("xH_MZ_Usos_Permitidos");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
            entity.Property(e => e.RefUsoPermitido).HasColumnName("Ref_UsoPermitido");
        });

        modelBuilder.Entity<XHMzViasLugare>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hViasLugares");

            entity.ToTable("xH_MZ_Vias_Lugares");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.AlturaFachada).HasColumnName("Altura_Fachada");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaDelineado).HasColumnType("date");
            entity.Property(e => e.FechaGrafico).HasColumnType("date");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.FrenteMinimo).HasColumnName("Frente_Minimo");
            entity.Property(e => e.IdOperadorGrafico).HasColumnName("IdOperador_Grafico");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
            entity.Property(e => e.Orientacion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RedAgua).HasColumnName("Red_Agua");
            entity.Property(e => e.RedAlcantarillado).HasColumnName("Red_Alcantarillado");
            entity.Property(e => e.RedElectrica).HasColumnName("Red_Electrica");
            entity.Property(e => e.RedPluvial).HasColumnName("Red_Pluvial");
            entity.Property(e => e.RedTelefonica).HasColumnName("Red_Telefonica");
            entity.Property(e => e.RefAcabadoAcera).HasColumnName("Ref_Acabado_Acera");
            entity.Property(e => e.RefAcabadoCalle).HasColumnName("Ref_Acabado_Calle");
            entity.Property(e => e.RefAccesibilidad).HasColumnName("Ref_Accesibilidad");
            entity.Property(e => e.RefEstadoVia).HasColumnName("Ref_Estado_Via");
            entity.Property(e => e.RefTipoVia).HasColumnName("Ref_Tipo_Via");
            entity.Property(e => e.RefZonaValor12).HasColumnName("Ref_ZonaValor_12");
            entity.Property(e => e.RetiroFachada).HasColumnName("Retiro_Fachada");
            entity.Property(e => e.Sentido)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ServicioAlumbradoPublico).HasColumnName("Servicio_Alumbrado_Publico");
            entity.Property(e => e.ServicioContraIncendios).HasColumnName("Servicio_Contra_Incendios");
            entity.Property(e => e.ServicioLimpiezaCalles).HasColumnName("Servicio_Limpieza_Calles");
            entity.Property(e => e.ServicioRecogidaBasura).HasColumnName("Servicio_Recogida_Basura");
            entity.Property(e => e.ServicioTransporteMasivo).HasColumnName("Servicio_Transporte_Masivo");
        });

        modelBuilder.Entity<XHOprDelineadore>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hDelineadores");

            entity.ToTable("xH_OPR_Delineadores");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.Cargo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaAlta)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Alta");
            entity.Property(e => e.FechaBaja)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Baja");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
            entity.Property(e => e.Siglas)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<XHOprOperadoresAlfanumerico>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hAlfanumericos");

            entity.ToTable("xH_OPR_Operadores_Alfanumericos");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.AlfaConnectionString)
                .HasMaxLength(500)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Alfa_ConnectionString");
            entity.Property(e => e.DefAnnoFiscal).HasColumnName("Def_AnnoFiscal");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaAlta).HasColumnType("date");
            entity.Property(e => e.FechaBaja).HasColumnType("date");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
            entity.Property(e => e.Password).HasMaxLength(256);
            entity.Property(e => e.Permisos).HasMaxLength(512);
            entity.Property(e => e.Siglas)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.WindowsUserKey)
                .HasMaxLength(300)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.WindowsUserName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<XHOprOperadoresGrafico>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hOpGraficos");

            entity.ToTable("xH_OPR_Operadores_Graficos");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaAlta).HasColumnType("date");
            entity.Property(e => e.FechaBaja).HasColumnType("date");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
            entity.Property(e => e.Siglas)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<XHOprSupervisore>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hSupervisores");

            entity.ToTable("xH_OPR_SUPERVISORES");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.Cargo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaAlta)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Alta");
            entity.Property(e => e.FechaBaja)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Baja");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
            entity.Property(e => e.Siglas)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<XHOprValuadore>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hValuadores");

            entity.ToTable("xH_OPR_Valuadores");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.Cargo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaAlta).HasColumnType("datetime");
            entity.Property(e => e.FechaBaja).HasColumnType("datetime");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
            entity.Property(e => e.Siglas)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<XHPdBienesComune>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hPD_BienesComunes");

            entity.ToTable("xH_PD_BienesComunes");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.CodigoBcc)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("CodigoBCC");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
            entity.Property(e => e.RefFactorDistribucion).HasColumnName("REF_FactorDistribucion");
            entity.Property(e => e.SuperficieCartografica).HasColumnName("Superficie_Cartografica");
            entity.Property(e => e.SuperficieEdificada).HasColumnName("Superficie_Edificada");
        });

        modelBuilder.Entity<XHPdCodigosExterno>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hCODIGOS_EXTERNOS");

            entity.ToTable("xH_PD_CODIGOS_EXTERNOS");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.Codigo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Estado)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(500)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("OPERATOR");
            entity.Property(e => e.Origen)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<XHPdDatosTerreno>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hDatosTerreno");

            entity.ToTable("xH_PD_DatosTerreno");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Cbudirecto).HasColumnName("CBUDirecto");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FrenteCalle).HasColumnName("Frente_Calle");
            entity.Property(e => e.LongitudFachada).HasColumnName("Longitud_Fachada");
            entity.Property(e => e.LongitudFondo).HasColumnName("Longitud_Fondo");
            entity.Property(e => e.RefDisponibilidadAgua337).HasColumnName("Ref_DisponibilidadAgua_337");
            entity.Property(e => e.RefDrenaje305).HasColumnName("Ref_Drenaje_305");
            entity.Property(e => e.RefForma303).HasColumnName("Ref_Forma_303");
            entity.Property(e => e.RefGrupoValorUniforme).HasColumnName("Ref_GrupoValorUniforme");
            entity.Property(e => e.RefNivel306).HasColumnName("Ref_Nivel_306");
            entity.Property(e => e.RefPoligonoValor).HasColumnName("Ref_PoligonoValor");
            entity.Property(e => e.RefRendimiento338).HasColumnName("Ref_Rendimiento_338");
            entity.Property(e => e.RefTecnologia339).HasColumnName("Ref_Tecnologia_339");
            entity.Property(e => e.RefTipoValoracion).HasColumnName("Ref_TipoValoracion");
            entity.Property(e => e.RefTopografia304).HasColumnName("Ref_Topografia_304");
            entity.Property(e => e.SuperficieCartografica).HasColumnName("Superficie_Cartografica");
            entity.Property(e => e.SuperficieCompartidaPh).HasColumnName("SuperficieCompartidaPH");
            entity.Property(e => e.SuperficieEdificada).HasColumnName("Superficie_Edificada");
            entity.Property(e => e.SuperficieLegal).HasColumnName("Superficie_Legal");
        });

        modelBuilder.Entity<XHPdExencionesTributaria>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hExencionesTributarias");

            entity.ToTable("xH_PD_ExencionesTributarias");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.FechaFinBeneficio)
                .HasColumnType("date")
                .HasColumnName("Fecha_Fin_Beneficio");
            entity.Property(e => e.PorcientoBeneficio).HasColumnName("Porciento_Beneficio");
            entity.Property(e => e.RefBeneficio).HasColumnName("Ref_Beneficio");
            entity.Property(e => e.Resolucion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<XHPdHistoriaDetalle>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hPDHistoriaDetalle");

            entity.ToTable("xH_PD_HistoriaDetalle");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.CodigoSisCatOrigen)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<XHPdHistorium>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hPDHistoria");

            entity.ToTable("xH_PD_Historia");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.IdTransaccionIneter).HasColumnName("IdTransaccionINETER");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(500)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RefTipoMovimiento).HasColumnName("REF_TipoMovimiento");
        });

        modelBuilder.Entity<XHPdMaquinaria>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hPD_Maquinarias");

            entity.ToTable("xH_PD_Maquinarias");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.AnnoInstalacion).HasColumnName("Anno_Instalacion");
            entity.Property(e => e.AnnoRefaccion).HasColumnName("Anno_Refaccion");
            entity.Property(e => e.Capacidad)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.FuenteEnergia)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Fuente_Energia");
            entity.Property(e => e.IdBcc).HasColumnName("IdBCC");
            entity.Property(e => e.Marca)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.MesInstalacion).HasColumnName("Mes_Instalacion");
            entity.Property(e => e.MesRefaccion).HasColumnName("Mes_Refaccion");
            entity.Property(e => e.Modelo)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.NumeroSerie)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Numero_Serie");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.PorcientoRefaccion).HasColumnName("Porciento_Refaccion");
            entity.Property(e => e.RefEstado).HasColumnName("Ref_Estado");
            entity.Property(e => e.RefMoneda).HasColumnName("REF_Moneda");
            entity.Property(e => e.VidaUtil).HasColumnName("Vida_Util");
        });

        modelBuilder.Entity<XHPdMejora>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hMejorasTerreno");

            entity.ToTable("xH_PD_Mejoras");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.AnnoConstruccion).HasColumnName("Anno_Construccion");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.IdBcc).HasColumnName("IdBCC");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RefCalidad).HasColumnName("Ref_Calidad");
            entity.Property(e => e.RefMejora).HasColumnName("Ref_Mejora");
        });

        modelBuilder.Entity<XHPdParticionesRurale>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hPD_ParticionesRurales");

            entity.ToTable("xH_PD_ParticionesRurales");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Cbudirecto).HasColumnName("CBUDirecto");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaDelineacion).HasColumnType("date");
            entity.Property(e => e.FechaGrafico).HasColumnType("date");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RefAccesibilidad340).HasColumnName("Ref_Accesibilidad_340");
            entity.Property(e => e.RefCodigoZv308).HasColumnName("Ref_CodigoZV_308");
            entity.Property(e => e.RefDisponibilidadAgua337).HasColumnName("Ref_DisponibilidadAgua_337");
            entity.Property(e => e.RefGruposValoriforme).HasColumnName("REF_GruposValoriforme");
            entity.Property(e => e.RefInfraestructura341).HasColumnName("Ref_Infraestructura_341");
            entity.Property(e => e.RefRendimiento338).HasColumnName("Ref_Rendimiento_338");
            entity.Property(e => e.RefTecnologia339).HasColumnName("Ref_Tecnologia_339");
            entity.Property(e => e.RefTipoHuertasPotreros342).HasColumnName("Ref_TipoHuertasPotreros_342");
            entity.Property(e => e.RefTopografia304).HasColumnName("Ref_Topografia_304");
        });

        modelBuilder.Entity<XHPdPropiedade>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hPD_Propiedades");

            entity.ToTable("xH_PD_Propiedades");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.Bloque)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CodigoSisCat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.DireccionComun)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Direccion_Comun");
            entity.Property(e => e.DireccionNormalizada)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("Direccion_Normalizada");
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaDelineacion).HasColumnType("date");
            entity.Property(e => e.FechaGrafico).HasColumnType("date");
            entity.Property(e => e.FechaValuacion).HasColumnType("date");
            entity.Property(e => e.IdCcineter).HasColumnName("IdCCINETER");
            entity.Property(e => e.IdOperadorGrafico).HasColumnName("IdOperador_Grafico");
            entity.Property(e => e.Local)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.LocalizacionGoogleMaps)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ManzanaUrbanizador)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Modulo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Mpineter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("MPIneter");
            entity.Property(e => e.Nap)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NAP");
            entity.Property(e => e.Ncineter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("NCIneter");
            entity.Property(e => e.NombrePopularRazonComercial)
                .HasMaxLength(200)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ObservacionesAlContribuyente)
                .HasMaxLength(400)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ObservacionesInternas)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("OPERATOR");
            entity.Property(e => e.Planta)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.PropietarioDescripcion)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.RefConceptoAvaluo).HasColumnName("Ref_ConceptoAvaluo");
            entity.Property(e => e.RefEstado).HasColumnName("REF_Estado");
            entity.Property(e => e.RefOrigenAvaluo).HasColumnName("Ref_Origen_Avaluo");
            entity.Property(e => e.RefUsoPredominante).HasColumnName("Ref_UsoPredominante");
            entity.Property(e => e.RegimenPh).HasColumnName("RegimenPH");
            entity.Property(e => e.SujetoPasivoDescripcion)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Vivienda)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<XHVcalcIbi>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hVCalc_IBI");

            entity.ToTable("xH_VCalc_IBI");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACTION");
            entity.Property(e => e.Actiondate)
                .HasColumnType("datetime")
                .HasColumnName("ACTIONDATE");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.Ibi).HasColumnName("IBI");
            entity.Property(e => e.MontoBeneficioCasaHabitacion).HasColumnName("Monto_Beneficio_CasaHabitacion");
            entity.Property(e => e.MontoBeneficioJubilado).HasColumnName("Monto_Beneficio_Jubilado");
            entity.Property(e => e.MontoBeneficioPropiedad).HasColumnName("Monto_Beneficio_Propiedad");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.ObservacionesAlContribuyente)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("OPERATOR");
            entity.Property(e => e.PorcientoBeneficioPropiedad).HasColumnName("Porciento_Beneficio_Propiedad");
            entity.Property(e => e.RefTipoValoracion).HasColumnName("Ref_TipoValoracion");
            entity.Property(e => e.ValorCatastral).HasColumnName("Valor_Catastral");
        });

        modelBuilder.Entity<XHVcalcPropiedade>(entity =>
        {
            entity.HasKey(e => e.AId).HasName("PK_hVCalc_Propiedades");

            entity.ToTable("xH_VCalc_Propiedades");

            entity.Property(e => e.AId).HasColumnName("aId");
            entity.Property(e => e.CbuterrenoAplicado).HasColumnName("CBUTerrenoAplicado");
            entity.Property(e => e.Fact).HasColumnName("FACT");
            entity.Property(e => e.FechaActualizacion).HasColumnType("date");
            entity.Property(e => e.K55FactorUso).HasColumnName("K55_FactorUso");
            entity.Property(e => e.Mk11).HasColumnName("MK11");
            entity.Property(e => e.Mk12).HasColumnName("MK12");
            entity.Property(e => e.Mk13).HasColumnName("MK13");
            entity.Property(e => e.RefTipoValoracion).HasColumnName("Ref_TipoValoracion");
            entity.Property(e => e.SuperficieEdificada).HasColumnName("Superficie_Edificada");
            entity.Property(e => e.ValorBcc).HasColumnName("ValorBCC");
            entity.Property(e => e.ValorEdifBcc).HasColumnName("ValorEdifBCC");
            entity.Property(e => e.ValorMaquinariasBcc).HasColumnName("ValorMaquinariasBCC");
            entity.Property(e => e.ValorMejorasBcc).HasColumnName("ValorMejorasBCC");
            entity.Property(e => e.ValorMejorasEdifBcc).HasColumnName("ValorMejorasEdifBCC");
            entity.Property(e => e.ValorMejorasEdificaciones).HasColumnName("ValorMejoras_Edificaciones");
            entity.Property(e => e.ValorTerrenoBcc).HasColumnName("ValorTerrenoBCC");
            entity.Property(e => e.ValorTotalBcc).HasColumnName("ValorTotalBCC");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
