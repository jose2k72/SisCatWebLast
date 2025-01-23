export type clsEstadisticasResumen = {
    item?: string;
    annoFiscal?: number;
    cantidad?: number;
    total?: number;
    minimo?: number;
    maximo?: number;
    promedio?: number;
    devEstandar?: number;
    varianza?: number;
    moda?: number;
    cantModa?: number;
};

export type clsCBUEdifHelpInfo = {
    orden: number;
    cantidad: number;
    cbu: number;
    min: number;
    max: number;
};

export type VCalc_IBI = {
    id: number;
    idPropiedad?: number;
    idContribuyente?: string;
    annoFiscal?: number;
    ref_TipoValoracion?: number;
    esIndemnizacion?: boolean;
    valor_Catastral?: number;
    baseImpositiva?: number;
    monto_Beneficio_CasaHabitacion?: number;
    monto_Beneficio_Jubilado?: number;
    porciento_Beneficio_Propiedad?: number;
    monto_Beneficio_Propiedad?: number;
    ibi?: number;
    observaciones?: string;
    observacionesAlContribuyente?: string;
    idOperador?: number;
    fechaActualizacion?: Date;
};
  
export type V_SUAM_Deudas = {
    id: number;
    codigoSisCat?: string;
    annoFiscal?: number;
    deuda?: number;
    multa?: number;
};
  
export type clsPropiedadValoresCatastrales = {
    idPropiedad?: number;
    annoFiscal?: number;
    valorCatastral: number;
    valorTerreno: number;
    valorMejoras: number;
    valorEdificaciones: number;
    valorMejorasEdficiaciones: number;
    valorMaquinarias: number;
};
  
export type clsPropiedadCBU = {
    idPropiedad?: number;
    annoFiscal?: number;
    cbuTerreno: number;
    cbuEdificacion: number;
};