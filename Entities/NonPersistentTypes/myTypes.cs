using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.NonPersistentTypes
{
    public static partial class myTypes
    {
        public enum SisCatPermisos
        {
            None = 0,
            Admin = 1,
            Baja = 2,
            Alta = 4,
            BajaManzana = 8,
            Modificar = 16,
            Reportes = 32,
            CalculoIBI = 64,
            ControlProduccion = 128,
            Cartografia = 256,
            CasosEspeciales = 512,
            PermisosExtras = 1024,
            ForzarRecalculoTotal = 2048,        //NUEVO
            IniciarTramites = 4096,        //DEPRECATED
            FinalizarTramites = 8192,        //DEPRECATED
            PrintNotificacionEnTramite = 16384,
            ConsultaAlfanumerica = 32768,
            ManejoHistoricos = 65536,
            Recaudacion = 131072,
            Indemnizaciones = 262144,
            CACEdicionLimitada = 524288,
            CACNoNotifica2023 = 1048576,
            ArriendosFicha4 = 2097152,        //DEPRECATED
            ArriendosFicha5 = 4194304,        //DEPRECATED
            EditarCamposAlteranIBI = 8388608,
            EditarCamposAlteranIBI_Nivel2 = 16777216,
            VerAccesoRestringido = 33554432,
            Replicar = 67108864,
            CambiarTipoValoracion = 134217728,
            GestionarTramites = 268435456,         //DEPRECATED
            GestionarAlertas = 536870912,        //DEPRECATED
            SetCompatibilidadINETER = 1073741824
            // 2147483648
        }

        public class cls_Configuracion
        {
            public int? annoFiscal { get; set; }
            public string? dbVersion { get; set; }
            public string? webVersion { get; set; }
            
            // Nuevas propiedades para usuario autenticado
            public string? userName { get; set; }
            public SisCatPermisos userPermissions { get; set; } = SisCatPermisos.Admin; // Por defecto Admin
            public bool isAuthenticated { get; set; } = true; // Por defecto siempre autenticado
        }

        //Informacion a mostrar como resultado de una busqueda de propiedad en el datagrid
        public class clsEncontradas
        {
            public int Id { get; set; }
            public string? CodigoSisCat { get; set; }
            public string? CodigoSisCat_SCN4 { get; set; }
            public string? MPIneter { get; set; }
            public string? NCIneter { get; set; }
            public int? AnnoFiscal { get; set; }
            public string? Estado { get; set; }
            public string? NombreContribuyente { get; set; }
            public string? LtnId { get; set; }
        }

        //Informacion a mostrar en el preview (detalle) de la busqueda
        public class clsPreviewPropiedad
        {
            public int Id { get; set; }
            public string? CodigoSisCat { get; set; }
            public int? AnnoFiscal { get; set; }
            public string? CodigoSisCat_SCN4 { get; set; }
            public string? MPIneter { get; set; }
            public string? NCIneter { get; set; }
            public string? NAP { get; set; }
            public string? Estado { get; set; }
            public string? NombreContribuyente { get; set; }
            public string? IdentificacionContribuyente { get; set; }
            public string? Direccion_Comun { get; set; }
            public string? NombreBarrioSector { get; set; }
            public string? Manzana { get; set; }
            public double? SuperficieTerreno { get; set; }
            public double? SuperficieEdificada { get; set; }
            public double? IBI { get; set; }
            public double? IBIPotencial { get; set; }
            public double? ValorCatastral { get; set; }
            public double? DeudaTotal { get; set; }
            public string? ExencionAplicada { get; set; }
        }

        public class clsPropiedadValoresCatastrales
        {
            public int? IdPropiedad { get; set; }
            public int? AnnoFiscal { get; set; }
            public double ValorCatastral { get; set; }
            public double ValorTerreno { get; set; }
            public double ValorMejoras { get; set; }
            public double ValorEdificaciones { get; set; }
            public double ValorMejorasEdficiaciones { get; set; }
            public double ValorMaquinarias { get; set; }
        }

        public class clsPropiedadCBU
        {
            public int? IdPropiedad { get; set; }
            public int? AnnoFiscal { get; set; }
            public double CBUTerreno { get; set; }
            public double CBUEdificacion { get; set; }
        }

        public class clsPropiedadDeuda
        {
            public string? codigoSisCat { get; set; }
            public int annoFiscal { get; set; } //Anno fiscal de la deuda
            public double deuda { get; set; }
            public double multa { get; set; }
        }

        public class clsCambioFisico
        {
            public string? entidad { get; set; }     //terreno, edificio, mejora, maquinaria, terreno
            public int? id { get; set; }             //id de la entidad cambiada
            public string? descripcion { get; set; } //descripcion de laentidad (siscat de edificio, siglas de mejora, descrip ce maquinaria, ...)
            public string? tipoCambio { get; set; }  //INSERT, DELETE, UPDATE(campos)
            public string? observaciones { get; set; }
        }

        public class clsCambioLegal
        {
            public string? entidad { get; set; }     //contribuyente, propietario, exencion
            public string? id { get; set; }          //UID del propiet/contrib o sigla de la exencion
            public string? descripcion { get; set; } //descripcion de la entidad (nombre contrib o propiet, descripcion exencion)
            public string? tipoCambio { get; set; }  //INSERT, DELETE, UPDATE(campos)
            public string? observaciones { get; set; }
        }

        public class infoValuador //NECESARIA???
        {
            public int? Id { get; set; }
            public DateTime? Fecha { get; set; }
        }

        public class clsPropIdent
        {
            public int Id { get; set; }
            public string? codsiscat { get; set; }
        }

        public class clsInfoReplicacion //former REPL_INFO
        {
            public int IdPropiedad { get; set; }
            public string? IdSesion { get; set; }
            public string? Estado { get; set; }
            public string? EntidadesAfectadas { get; set; }
        }

        public class clsCBUEdifHelpInfo
        {
            public int Orden { get; set; }
            public int Cantidad { get; set; }
            public double CBU { get; set; }
            public double Min { get; set; }
            public double Max { get; set; }
        }

        public class clsTypeEdifHelpInfo
        {
            public int Orden { get; set; }
            public int Cantidad { get; set; }
            public double? Promedio { get; set; }
            public int Min { get; set; }
            public int Max { get; set; }
        }

        public class infoLastUpdates
        {
            public int IdPropiedad { get; set; }
            public int IdOperador { get; set; }
            public string? Operador { get; set; }
            public DateTime FechaUpdate { get; set; }
            public string? tipoUpdate { get; set; }
        }

        public class clsCertificadosINETERSearchInfo
        {
            public string? NumeroTransaccion { get; set; }
            public string? NumeroCertificado { get; set; }
            public string? FechaEmision { get; set; }
            public string? ObjTramite { get; set; }
            public string? NC_Matriz { get; set; }
            public string? NC_Nueva { get; set; }
            public string? Adquiriente { get; set; }
            public string? Enajenante { get; set; }
        }

        public class clsCertificadosINETERPreview
        {
            public string? NumeroTransaccion { get; set; }
            public string? NumeroCertificado { get; set; }
            public string? FechaEmision { get; set; }
            public string? ObjTramite { get; set; }
            public string? NC_Matriz { get; set; }
            public string? MapaParcela_Matriz { get; set; }
            public string? NC_Nueva { get; set; }
            public string? MapaParcela_Nueva { get; set; }
            public float? Area_Matriz { get; set; }
            public float? Area_Nueva { get; set; }
            public string? Direccion { get; set; }
            public string? Adquirientes { get; set; }
            public string? Enajenantes { get; set; }
            public string? DRFinca { get; set; }
            public string? DRNAP { get; set; }
            public string? DRAsiento { get; set; }
            public string? Nota { get; set; }
        }

        public class clsEstadisticasResumen
        {
            public string? Item { get; set; }
            public int? AnnoFiscal { get; set; }
            public double? Cantidad { get; set; }
            public double? Total { get; set; }
            public double? Minimo { get; set; }
            public double? Maximo { get; set; }
            public double? Promedio { get; set; }
            public double? DevEstandar { get; set; }
            public double? Varianza { get; set; }
            public double? Moda { get; set; }
            public int? CantModa { get; set; }
        }

        public class clsInfoResumenBarrio
        {
            public string? Nombre { get; set; }
            public int? CantTotal { get; set; }
            public double? CBUPredominante { get; set; }

            public int? CBUPredominanteCant { get; set; }
            public int? CBUNoCalculado { get; set; }
            public int? CBUTerrenoBajo { get; set; }
            public int? CBUTerrenoMedio { get; set; }
            public int? CBUTerrenoAlto { get; set; }
            public int? Baldios { get; set; }
            public double? CBUEdifPredominante { get; set; }
            public int? CBUEdifPredominanteCant { get; set; }
            public int? CBUEdificioBajo { get; set; }
            public int? CBUEdificioMedio { get; set; }
            public int? CBUEdificioAlto { get; set; }
            public double? ValorTotalTerreno { get; set; }
            public double? ValorTotalEdificaciones { get; set; }
            public double? ValorTotalMaquinarias { get; set; }
            public double? ValorTotalIBI { get; set; }
            public double? ValorTotalIBIPotencial { get; set; }

            public int? CantJubilados { get; set; }
            public int? CantCasaHabitacion { get; set; }
            public int? CantExentos { get; set; }

            public double? DeudaTotal { get; set; }
            public int? CantDeudores { get; set; }
            public int? CantSolventes { get; set; }

            public int? CantViviendas { get; set; }
            public int? CantOtrosUsos { get; set; }
            public int? CantUnknown { get; set; }
        }

        public class clsPropsBarrioInfo
        {
            public string Nombre { get; set; }
            public int AnnoFiscal { get; set; }
            public string CodigoSisCat { get; set; }
            public string NombreContrib { get; set; }
            public float IBIDeuda { get; set; }
            public string Cedula { get; set; }
            public string RUC { get; set; }
            public string Direccion { get; set; }
        }

    }
}
