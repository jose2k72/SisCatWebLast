export const PropertyEndpoints = {
  searchProperties: () => "/Property/properties",
  searchByContribuyente: () => "/Property/contribuyente",
  searchByPropietario: () => "/Property/propietario",
  searchByContribuyenteOrPropietario: () => "/Property/propietario-contribuyente",
  getPropertyById: (id: number) => `/Property/properties/${id}`,
  getMapProperties: () => "/Property/Map",
  getNeighborhoodProperties: () => "/Property/neighborhood",
};