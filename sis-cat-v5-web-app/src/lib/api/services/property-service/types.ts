export type Property = {
  id: number;
  codigoSisCat?: string;
  codigoSisCat_SCN4?: string;
  mpIneter?: string;
  ncIneter?: string;
  annoFiscal?: number;
  estado?: string;
  nombreContribuyente?: string;
};
  
export type PropertyPreview = {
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
};