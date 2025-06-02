/**
 * Collection of endpoints for the Property service.
 */
export const PropertyEndpoints = {
  searchProperties: () => "/Property/properties",
  getNeighborhoodProperties: () => "/Property/neighborhood",
  searchByContribuyente: () => "/Property/contribuyente",
  searchByPropietario: () => "/Property/propietario",
  searchByContribuyenteOrPropietario: () => "/Property/propietario-contribuyente",
  getPropertyById: (id: number) => `/Property/properties/${id}`,
  getMapProperties: () => "/Property/Map",
  advancedSearch: () => "/Property/advanced-search",
};