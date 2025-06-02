import { FilterField, FilterOperator } from "@/components/property/property-search-params";

/**
 * Lista de campos que deben utilizar inputs numéricos
 */
export const NUMERIC_FIELDS = [
  FilterField.LandArea,
  FilterField.BuiltArea,
  FilterField.IBIValue,
];

/**
 * Etiquetas amigables para los campos de filtro
 */
export const FIELD_LABELS: Record<FilterField, string> = {
  [FilterField.None]: "Ninguno",
  [FilterField.Codes]: "Códigos",
  [FilterField.Address]: "Dirección",
  [FilterField.Contributor]: "Contribuyente",
  [FilterField.Owner]: "Propietario",
  [FilterField.LandArea]: "Superficie Terreno",
  [FilterField.BuiltArea]: "Superficie Edificaciones",
  [FilterField.IBIValue]: "Valor del IBI",
};

/**
 * Etiquetas amigables para los operadores
 */
export const OPERATOR_LABELS: Record<FilterOperator, string> = {
  [FilterOperator.Equal]: "Igual a",
  [FilterOperator.GreaterThan]: "Mayor que",
  [FilterOperator.LessThan]: "Menor que",
  [FilterOperator.Between]: "Entre",
  [FilterOperator.Like]: "Similar a",
};

/**
 * Verifica si un campo debe utilizar inputs numéricos
 * @param {FilterField} field - El campo a verificar
 * @returns {boolean} true si el campo es numérico, false si no
 */
export const isNumericField = (field: FilterField): boolean => NUMERIC_FIELDS.includes(field);
