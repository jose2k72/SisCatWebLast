/**
 * Parámetros de consulta para obtener el resumen de un barrio.
 */
export interface NeighborhoodSummaryQueryParams {
  /**
   * IDs de propiedades.
   */
  idProps?: string;
  /**
   * Año fiscal.
   */
  annoFiscal: number;
  /**
   * Identificador del barrio.
   */
  idBarrio?: number;
}

/**
 * Información general sobre un barrio.
 */
export interface BarrioGenerales {
  /**
   * Nombre del Barrio.
   */
  nombre?: string;
  /**
   * Total de Propiedades
   */
  cantTotal?: number;
  /**
   * Superficie Total
   */
  superficieTotal?: number;
  /**
   * Superficie Predio Promedio
   */
  superficiePredioPromedio?: number;
  /**
   * Superficie Mas Pequeño
   */
  superficiePredioMasPequenno?: number;
  /**
   * Superficie Mas Grande
   */
  superficiePredioMasGrande?: number;
  /**
   * Total de Viviendas
   */
  cantViviendas?: number;
  /**
   * Total No Determinados
   */
  cantUnknown?: number;
  /**
   * Total Otros
   */
  cantOtrosUsos?: number;
  /**
   * Cantidad de Jubilados (Bajo la sección 'Exenciones')
   */
  cantJubilados?: number;
  /**
   * Casa Habitación (Bajo la sección 'Exenciones')
   */
  cantCasaHabitacion?: number;
  /**
   * Otros Exentos (Bajo la sección 'Exenciones')
   */
  cantExentos?: number;
}

/**
 * Información relacionada con los valores del Impuesto sobre Bienes Inmuebles (IBI).
 * (Textos extraídos de GetIBIInfo)
 */
export interface BarrioIBIInfo {
  /**
   * Total IBI C$
   */
  valorTotalIBI?: number;
  /**
   * Total IBI Potencial C$
   */
  valorTotalIBIPotencial?: number;
  /**
   * Total Terreno C$
   */
  valorTotalTerreno?: number;
  /**
   * Total Edificaciones C$
   */
  valorTotalEdificaciones?: number;
  /**
   * Total Maquinarias C$
   */
  valorTotalMaquinarias?: number;
}

/**
 * Información sobre los valores de terreno (CBU - Costo Base Unitario).
 * (Textos extraídos de ValoresTerreno)
 */
export interface BarrioTerrenoInfo {
  /**
   * CBU Predominante C$
   */
  cbuPredominante?: number;
  /**
   * Cantidad de propiedades alrededor del CBU Predominante
   */
  cbuPredominanteCant?: number;
  /**
   * Cantidad con Terreno CBU Bajo(menos de 5USD)
   */
  cbuTerrenoBajo?: number;
  /**
   * Cantidad con Terreno CBU Medio(entre 5 y 20 USD)
   */
  cbuTerrenoMedio?: number;
  /**
   * Cantidad con Terreno CBU Alto(mayor de 20 USD)
   */
  cbuTerrenoAlto?: number;
  /**
   * Cantidad de Terrenos Baldíos
   */
  baldios?: number;
}

/**
 * Información sobre el CBU predominante de las edificaciones.
 * (Texto extraído de la primera parte de ValoresEdificaciones)
 */
export interface BarrioEdificaciones1Info {
  /**
   * CBU Predominante C$ (Texto completo: "CBU Predominante C$ ... Cantidad de Edificaciones alrededor del CBU")
   */
  cbuEdifPredominante?: number;
  /**
   * Cantidad de Edificaciones alrededor del CBU (Texto completo: "CBU Predominante C$ ... Cantidad de Edificaciones alrededor del CBU")
   */
  cbuEdifPredominanteCant?: number;
}

/**
 * Información sobre edificaciones con CBU bajo.
 * (Texto extraído de la segunda parte de ValoresEdificaciones)
 */
export interface BarrioEdificaciones2Info {
  /**
   * con Tipologia Baja (< C$ 2500)
   */
  cbuEdificioBajo?: number;
}

/**
 * Información sobre edificaciones con CBU medio.
 * (Texto extraído de la tercera parte de ValoresEdificaciones)
 */
export interface BarrioEdificaciones3Info {
  /**
   * con Tipologia Media (entre C$ 2,500 y 5,074)
   */
  cbuEdificioMedio?: number;
}

/**
 * Información sobre edificaciones con CBU alto.
 * (Texto extraído de la cuarta parte de ValoresEdificaciones)
 */
export interface BarrioEdificaciones4Info {
  /**
   * con Tipologia Alta (> C$ 5,074)
   */
  cbuEdificioAlto?: number;
}

/**
 * Información sobre la solvencia y deudas de IBI.
 */
export interface BarrioDeudasInfo {
  /**
   * Deuda Total C$
   */
  deudaTotal?: number;
  /**
   * Cantidad de Deudores
   */
  cantDeudores?: number;
  /**
   * Cantidad de Solventes
   */
  cantSolventes?: number;
}

/**
 * Representa una propiedad individual según la estructura JSON recibida del servidor.
 */
export interface Property {
  /**
   * Nombre del barrio
   */
  nombre?: string;
  
  /**
   * Año fiscal de la propiedad
   */
  annoFiscal?: number;
  
  /**
   * Código del Sistema Catastral
   */
  codigoSisCat?: string;
  
  /**
   * Nombre del contribuyente
   */
  nombreContrib?: string;
  
  /**
   * Monto de la deuda de IBI
   */
  ibiDeuda?: number;
  
  /**
   * Número de cédula del contribuyente
   */
  cedula?: string;
  
  /**
   * Registro Único del Contribuyente
   */
  ruc?: string | null;
  
  /**
   * Dirección física de la propiedad
   */
  direccion?: string;
  
  /**
   * Identificador de la propiedad (mantenido para compatibilidad)
   */
  id?: number;
  
  /**
   * MP de Ineter (mantenido para compatibilidad)
   */
  mpIneter?: string;
  
  /**
   * NC de Ineter (mantenido para compatibilidad)
   */
  ncIneter?: string;
  
  /**
   * Estado de la propiedad (mantenido para compatibilidad)
   */
  estado?: string;
}
