export const PropertyEndpoints = {
  searchProperties: () => "/api/Property/properties",
  likeSearchProperties: () => "/api/Property/like-properties",
  searchByContribuyente: () => "/api/Property/contribuyente",
  searchByPropietario: () => "/api/Property/propietario",
  searchByContribuyenteOrPropietario: () => "/api/Property/propietario-contribuyente",
  getPropertyById: (id: number) => `/api/Property/properties/${id}`,
  getMapProperties: () => "/api/Property/Map",
};