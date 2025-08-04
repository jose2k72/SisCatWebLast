// Tipos que reflejan exactamente clsEncontradas del backend
export interface Property {
  id: number;
  codigoSisCat?: string;
  codigoSisCat_SCN4?: string;
  mpIneter?: string;
  ncIneter?: string;
  annoFiscal?: number;
  estado?: string;
  nombreContribuyente?: string;
  ltnId?: string; // ¡Faltaba este campo importante!
}

// Tipo que refleja exactamente clsPreviewPropiedad del backend  
export interface PropertyPreview {
  id: number;
  codigoSisCat?: string;
  annoFiscal?: number;
  codigoSisCat_SCN4?: string;
  mpIneter?: string;
  ncIneter?: string;
  nap?: string;
  estado?: string;
  nombreContribuyente?: string;
  identificacionContribuyente?: string;
  direccion_Comun?: string;
  nombreBarrioSector?: string;
  manzana?: string;
  superficieTerreno?: number;
  superficieEdificada?: number;
  ibi?: number;
  ibiPotencial?: number;
  valorCatastral?: number;
  deudaTotal?: number;
  exencionAplicada?: string;
}

// Tipo para parámetros del mapa que refleja MapParams del backend
export interface MapParams {
  ids: string;
}

// Enums que reflejan exactamente los del backend C#
export enum SearchField {
  None = "None",
  Codes = "Codes", 
  Address = "Address",
  Contributor = "Contributor",
  Owner = "Owner",
  LandArea = "LandArea",
  BuiltArea = "BuiltArea",
  IBIValue = "IBIValue"
}

export enum FilterOperator {
  Equal = "Equal",
  GreaterThan = "GreaterThan", 
  LessThan = "LessThan",
  Between = "Between",
  Like = "Like"
}

export enum LogicalOperator {
  AND = "AND",
  OR = "OR"
}

// Criterio de búsqueda avanzada que refleja AdvancedFilterCriteria del backend
export interface AdvancedFilterCriteria {
  Field: SearchField;
  Operator: FilterOperator;
  Value1: string;
  Value2?: string; // Solo usado para operador Between
}