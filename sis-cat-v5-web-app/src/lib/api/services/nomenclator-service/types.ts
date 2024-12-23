export type State = {
    id: number;
    descripcion?: string;
    idOperador?: number;
    fechaActualizacion?: Date;
    activa?: number;
  }
  
  export type Neighborhood = {
    id: number;
    nombreAbreviado?: string;
    nombre?: string;
    ltnId?: number;
    refTipoBarrio?: number;
    superficie?: number;
    poblacion?: number;
    observaciones?: string;
    idOperador?: number;
    fechaActualizacion?: Date;
    idOperadorGrafico?: number;
    fechaGrafico?: Date;
  }
  
  export type Block = {
    id: number;
    codigoSisCat?: string;
    idBarrio?: number;
    ltnId?: number;
    areaMinima?: number;
    factorOcupacionTotal?: number;
    factorOcupacionSuelo?: number;
    observaciones?: string;
    idDelineador?: number;
    fechaDelineado?: Date;
    idOperador?: number;
    fechaActualizacion?: Date;
    idOperadorGrafico?: number;
    fechaGrafico?: Date;
  }