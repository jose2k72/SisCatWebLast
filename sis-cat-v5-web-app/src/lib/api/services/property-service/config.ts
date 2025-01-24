import { BASE_API_URL } from "../../request";

export const PropertyEndpoints = {
  searchProperties: () => BASE_API_URL + "Property/properties",
  likeSearchProperties: () => BASE_API_URL + "Property/like-properties",
  searchByContribuyente: () => BASE_API_URL + "Property/contribuyente",
  searchByPropietario: () => BASE_API_URL + "Property/propietario",
  searchByContribuyenteOrPropietario: () => BASE_API_URL + "Property/propietario-contribuyente",
  getPropertyById: (id: number) => `${BASE_API_URL}Property/properties/${id}`,
  getMapProperties: () => BASE_API_URL + "Property/Map",
};