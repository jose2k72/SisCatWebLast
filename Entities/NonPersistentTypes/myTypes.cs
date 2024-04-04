using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.NonPersistentTypes
{
    public  static partial class myTypes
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
            Arriendo = 2048,        //DEPRECATED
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
            public int? annoFiscal;
            public string? dbVersion;
            public string? webVersion;
        }

        //Informacion a mostrar como resultado de una busqueda de propiedad en el datagrid
        public class clsEncontradas
        {
            public int Id {  get; set; }
            public string? CodigoSisCat { get; set; }
            public string? CodigoSisCat_SCN4 { get; set; }
            public string? MPIneter {  get; set; }
            public string? NCIneter {  get; set; }
            public string? NAP {  get; set; }
            public string? Estado {  get; set; }
            public string? NombreContribuyente {  get; set; }
        }

        //Informacion a mostrar en el preview (detalle) de la busqueda
        public class clsPreviewPropiedad
        {
            public int Id;
            public string? CodigoSisCat;
            public string? CodigoSisCat_SCN4;
            public string? MPIneter;
            public string? NCIneter;
            public string? NAP;
            public string? Estado;
            public string? NombreContribuyente;
            public string? IdentificacionContribuyente;
            public string? Direccion_Comun;
            public string? NombreBarrioSector;
            public double? SuperficieTerreno;
            public double? SuperficieEdificada;
            public double? IBI;
            public double? IBIPotencial;
            public double? ValorCatastral;
            public string? ExencionAplicada;
        }

        public class clsPropiedadDeuda
        {
            public string? codigoSisCat;
            public int annoFiscal; //Anno fiscal de la deuda
            public double deuda;
            public double multa;
        }

        public class clsCambioFisico
        {
            public string? entidad;     //terreno, edificio, mejora, maquinaria, terreno
            public int? id;             //id de la entidad cambiada
            public string? descripcion; //descripcion de laentidad (siscat de edificio, siglas de mejora, descrip ce maquinaria, ...)
            public string? tipoCambio;  //INSERT, DELETE, UPDATE(campos)
            public string? observaciones;
        }

        public class clsCambioLegal
        {
            public string? entidad;     //contribuyente, propietario, exencion
            public string? id;          //UID del propiet/contrib o sigla de la exencion
            public string? descripcion; //descripcion de la entidad (nombre contrib o propiet, descripcion exencion)
            public string? tipoCambio;  //INSERT, DELETE, UPDATE(campos)
            public string? observaciones;
        }

        public class infoValuador //NECESARIA???
        {
            public int? Id;
            public DateTime? Fecha;
        }

        public class clsPropIdent
        {
            public int Id;
            public string? codsiscat;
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
            public int Orden;
            public int Cantidad;
            public double CBU;
            public double Min;
            public double Max;
        }

        public class clsTypeEdifHelpInfo
        {
            public int Orden;
            public int Cantidad;
            public double? Promedio;
            public int Min;
            public int Max;
        }

        public class infoLastUpdates
        {
            public int IdPropiedad;
            public int IdOperador;
            public string? Operador;
            public DateTime FechaUpdate;
            public string? tipoUpdate;
        }

        public class clsCertificadosINETERSearchInfo
        {
            public string? NumeroTransaccion;
            public string? NumeroCertificado;
            public string? FechaEmision;
            public string? ObjTramite;
            public string? NC_Matriz;
            public string? NC_Nueva;
            public string? Adquiriente;
            public string? Enajenante;
        }

        public class clsCertificadosINETERPreview
        {
            public string? NumeroTransaccion;
            public string? NumeroCertificado;
            public string? FechaEmision;
            public string? ObjTramite;
            public string? NC_Matriz;
            public string? MapaParcela_Matriz;
            public string? NC_Nueva;
            public string? MapaParcela_Nueva;
            public float? Area_Matriz;
            public float? Area_Nueva;
            public string? Direccion;
            public string? Adquirientes;
            public string? Enajenantes;
            public string? DRFinca;
            public string? DRNAP;
            public string? DRAsiento;
            public string? Nota;
        }

        public class clsEstadisticasResumen
        {
            public string? Item {  get; set; }
            public double? Cantidad {  get; set; }
            public double? Total {  get; set; }
            public double? Minimo {  get; set; }
            public double? Maximo {  get; set; }
            public double? Promedio {  get; set; }
            public double? DevEstandar {  get; set; }
            public double? Varianza {  get; set; }
            public double? Moda {  get; set; }
            public int? CantModa {  get; set; }
        }

    }
}
