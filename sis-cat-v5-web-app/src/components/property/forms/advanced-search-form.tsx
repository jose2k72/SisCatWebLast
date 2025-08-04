import React, { useReducer, useEffect } from "react";
import {
  TextField,
  Button,
  Grid,
  Select,
  MenuItem,
  FormControl,
  InputLabel,
  Box,
  Typography,
  Divider,
  FormHelperText,
  IconButton,
  Tooltip,
  Alert,
  Paper,
  Stack,
  Chip
} from "@mui/material";
import { Search, Plus, Minus, HelpCircle, Shield, Filter } from "lucide-react";
import { toast } from "react-toastify";
import { useQueryStates } from "nuqs";
import { useNomenclatorStates, useNomenclatorNeighborhoods } from "@/lib/api/services/nomenclator-service/queries";
import { 
  propertySearchParams, 
  FilterField, 
  FilterOperator, 
  LogicalOperator
} from "@/components/property/property-search-params";
import { useFiscalYearDefaults } from "@/lib/hooks/use-fiscal-year-defaults";
import { usePropertyPermissions } from "@/lib/hooks/use-property-permissions";

// Componentes internos para una mejor organización
import { CriteriaFieldset } from "./advanced-search/CriteriaFieldset";
import { AdditionalFiltersFieldset } from "./advanced-search/AdditionalFiltersFieldset";

/**
 * Props para el formulario de búsqueda avanzada
 */
interface AdvancedSearchFormProps {
  onComplete?: () => void;
}

// Estado inicial para el reducer
interface FormState {
  criteria1Field: FilterField;
  criteria1Operator: FilterOperator;
  criteria1Value: string;
  criteria1Value2: string;
  useCriteria2: boolean;
  logicalOperator: LogicalOperator;
  criteria2Field: FilterField;
  criteria2Operator: FilterOperator;
  criteria2Value: string;
  criteria2Value2: string;
  stateId: string;
  neighborhoodId: string;
  initialFiscalYear: string;
  finalFiscalYear: string;
  isSubmitting: boolean;
}

// Tipos de acciones para el reducer
type FormAction =
  | { type: 'SET_CRITERIA1_FIELD', payload: FilterField }
  | { type: 'SET_CRITERIA1_OPERATOR', payload: FilterOperator }
  | { type: 'SET_CRITERIA1_VALUE', payload: string }
  | { type: 'SET_CRITERIA1_VALUE2', payload: string }
  | { type: 'TOGGLE_CRITERIA2' }
  | { type: 'SET_LOGICAL_OPERATOR', payload: LogicalOperator }
  | { type: 'SET_CRITERIA2_FIELD', payload: FilterField }
  | { type: 'SET_CRITERIA2_OPERATOR', payload: FilterOperator }
  | { type: 'SET_CRITERIA2_VALUE', payload: string }
  | { type: 'SET_CRITERIA2_VALUE2', payload: string }
  | { type: 'SET_STATE_ID', payload: string }
  | { type: 'SET_NEIGHBORHOOD_ID', payload: string }
  | { type: 'SET_INITIAL_FISCAL_YEAR', payload: string }
  | { type: 'SET_FINAL_FISCAL_YEAR', payload: string }
  | { type: 'SET_SUBMITTING', payload: boolean }
  | { type: 'LOAD_FROM_PARAMS', payload: any };

// Reducer para manejar el estado del formulario
function formReducer(state: FormState, action: FormAction): FormState {
  switch (action.type) {
    case 'SET_CRITERIA1_FIELD':
      return { ...state, criteria1Field: action.payload };
    case 'SET_CRITERIA1_OPERATOR':
      return { ...state, criteria1Operator: action.payload };
    case 'SET_CRITERIA1_VALUE':
      return { ...state, criteria1Value: action.payload };
    case 'SET_CRITERIA1_VALUE2':
      return { ...state, criteria1Value2: action.payload };
    case 'TOGGLE_CRITERIA2':
      return { ...state, useCriteria2: !state.useCriteria2 };
    case 'SET_LOGICAL_OPERATOR':
      return { ...state, logicalOperator: action.payload };
    case 'SET_CRITERIA2_FIELD':
      return { ...state, criteria2Field: action.payload };
    case 'SET_CRITERIA2_OPERATOR':
      return { ...state, criteria2Operator: action.payload };
    case 'SET_CRITERIA2_VALUE':
      return { ...state, criteria2Value: action.payload };
    case 'SET_CRITERIA2_VALUE2':
      return { ...state, criteria2Value2: action.payload };
    case 'SET_STATE_ID':
      return { ...state, stateId: action.payload };
    case 'SET_NEIGHBORHOOD_ID':
      return { ...state, neighborhoodId: action.payload };
    case 'SET_INITIAL_FISCAL_YEAR':
      return { ...state, initialFiscalYear: action.payload };
    case 'SET_FINAL_FISCAL_YEAR':
      return { ...state, finalFiscalYear: action.payload };
    case 'SET_SUBMITTING':
      return { ...state, isSubmitting: action.payload };
    case 'LOAD_FROM_PARAMS':
      const params = action.payload;
      return {
        ...state,
        criteria1Field: (params.Field1 as FilterField) || FilterField.Codes,
        criteria1Operator: (params.Operator1 as FilterOperator) || FilterOperator.Equal,
        criteria1Value: params.Value1 || "",
        criteria1Value2: params.Value1b || "",
        useCriteria2: Boolean(params.Field2 && params.Operator2 && params.Value2),
        logicalOperator: (params.LogicalOp as LogicalOperator) || LogicalOperator.AND,
        criteria2Field: (params.Field2 as FilterField) || FilterField.Contributor,
        criteria2Operator: (params.Operator2 as FilterOperator) || FilterOperator.Like,
        criteria2Value: params.Value2 || "",
        criteria2Value2: params.Value2b || "",
        stateId: params.StateId?.toString() || "",
        neighborhoodId: params.NeighborhoodId?.toString() || "",
        initialFiscalYear: params.InitialFiscalYear?.toString() || new Date().getFullYear().toString(),
        finalFiscalYear: params.FinalFiscalYear?.toString() || "",
      };
    default:
      return state;
  }
}

/**
 * Componente de formulario para búsquedas avanzadas con múltiples criterios
 */
export default function AdvancedSearchForm({ onComplete }: AdvancedSearchFormProps) {
  const [queryParams, setQueryParams] = useQueryStates(propertySearchParams);
  const { data: states, isLoading: loadingStates } = useNomenclatorStates();
  const { data: neighborhoods, isLoading: loadingNeighborhoods } = useNomenclatorNeighborhoods();
  const { defaultInitialYear, defaultFinalYear } = useFiscalYearDefaults();
  const { canAdvancedSearch, getActiveRestrictions } = usePropertyPermissions();
  
  const restrictions = getActiveRestrictions();
  const hasRestrictions = restrictions.length > 0;

  // Estado inicial
  const initialState: FormState = {
    criteria1Field: FilterField.Codes,
    criteria1Operator: FilterOperator.Equal,
    criteria1Value: "",
    criteria1Value2: "",
    useCriteria2: false,
    logicalOperator: LogicalOperator.AND,
    criteria2Field: FilterField.Contributor,
    criteria2Operator: FilterOperator.Like,
    criteria2Value: "",
    criteria2Value2: "",
    stateId: "",
    neighborhoodId: "",
    initialFiscalYear: defaultInitialYear.toString(),
    finalFiscalYear: "",
    isSubmitting: false
  };

  // Crear el reducer para el estado
  const [state, dispatch] = useReducer(formReducer, initialState);

  // Cargar valores desde los parámetros de la URL cuando se monta el componente
  useEffect(() => {
    dispatch({ type: 'LOAD_FROM_PARAMS', payload: queryParams });
  }, [queryParams]);

  /**
   * Valida el formulario para asegurar que todos los campos requeridos están completos
   */
  const validateForm = (): boolean => {
    if (!state.criteria1Value) {
      toast.error("Por favor ingrese un valor para el primer criterio");
      return false;
    }
    
    if (state.criteria1Operator === FilterOperator.Between && !state.criteria1Value2) {
      toast.error("Para el operador 'Entre', debe ingresar ambos valores en el primer criterio");
      return false;
    }
    
    if (state.useCriteria2) {
      if (!state.criteria2Value) {
        toast.error("Por favor ingrese un valor para el segundo criterio");
        return false;
      }
      
      if (state.criteria2Operator === FilterOperator.Between && !state.criteria2Value2) {
        toast.error("Para el operador 'Entre', debe ingresar ambos valores en el segundo criterio");
        return false;
      }
    }
    
    if (!state.initialFiscalYear) {
      toast.error("El Año Fiscal Inicial es requerido");
      return false;
    }
    
    // Validar que el año final sea mayor o igual al inicial
    if (state.finalFiscalYear && parseInt(state.finalFiscalYear) < parseInt(state.initialFiscalYear)) {
      toast.error("El Año Fiscal Final debe ser igual o mayor al Año Fiscal Inicial");
      return false;
    }
    
    return true;
  }
  
  /**
   * Procesa el envío del formulario
   */
  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    
    // Verificar permisos primero
    if (!canAdvancedSearch()) {
      toast.error("No tiene permisos para realizar búsquedas avanzadas");
      return;
    }
    
    if (!validateForm()) return;
    
    dispatch({ type: 'SET_SUBMITTING', payload: true });
    
    try {
      setQueryParams({
        ...queryParams,
        SearchType: "advanced",
        // Criterio 1
        Field1: state.criteria1Field,
        Operator1: state.criteria1Operator,
        Value1: state.criteria1Value,
        Value1b: state.criteria1Operator === FilterOperator.Between ? state.criteria1Value2 : null,
        // Criterio 2 (opcional)
        Field2: state.useCriteria2 ? state.criteria2Field : null,
        Operator2: state.useCriteria2 ? state.criteria2Operator : null,
        Value2: state.useCriteria2 ? state.criteria2Value : null,
        Value2b: state.useCriteria2 && state.criteria2Operator === FilterOperator.Between ? state.criteria2Value2 : null,
        LogicalOp: state.useCriteria2 ? state.logicalOperator : null,
        // Filtros adicionales
        InitialFiscalYear: parseInt(state.initialFiscalYear),
        FinalFiscalYear: state.finalFiscalYear ? parseInt(state.finalFiscalYear) : null,
        StateId: state.stateId ? parseInt(state.stateId) : null,
        NeighborhoodId: state.neighborhoodId ? parseInt(state.neighborhoodId) : null,
      });
      
      if (onComplete) {
        onComplete();
      }
    } catch (error) {
      toast.error("Error al realizar la búsqueda avanzada");
      console.error("Advanced search error:", error);
    } finally {
      dispatch({ type: 'SET_SUBMITTING', payload: false });
    }
  };
  
  return (
    <Box>
      {/* Alertas de permisos */}
      {hasRestrictions && (
        <Alert severity="warning" sx={{ mb: 3 }}>
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
            <Shield size={16} />
            <Typography variant="body2">
              <strong>Acceso limitado:</strong> Sin permisos para: {restrictions.join(', ')}
            </Typography>
          </Box>
        </Alert>
      )}

      <form onSubmit={handleSubmit}>
        <Grid container spacing={3}>
          {/* Header de criterios */}
          <Grid item xs={12}>
            <Paper elevation={1} sx={{ p: 2, bgcolor: 'primary.light', color: 'primary.contrastText', borderRadius: 2 }}>
              <Stack direction="row" spacing={2} alignItems="center">
                <Filter size={20} />
                <Typography variant="h6" sx={{ fontWeight: 'bold' }}>
                  Criterios de Búsqueda
                </Typography>
                <Chip 
                  label="Avanzado" 
                  size="small" 
                  sx={{ 
                    bgcolor: 'primary.dark', 
                    color: 'white',
                    fontWeight: 'bold'
                  }} 
                />
              </Stack>
              <Typography variant="body2" sx={{ mt: 1, opacity: 0.9 }}>
                Combine múltiples criterios para búsquedas específicas y precisas
              </Typography>
            </Paper>
          </Grid>

          {/* Criterio 1 */}
          <CriteriaFieldset
          title="Criterio 1"
          fieldValue={state.criteria1Field}
          setFieldValue={(value) => dispatch({ type: 'SET_CRITERIA1_FIELD', payload: value })}
          operatorValue={state.criteria1Operator}
          setOperatorValue={(value) => dispatch({ type: 'SET_CRITERIA1_OPERATOR', payload: value })}
          value={state.criteria1Value}
          setValue={(value) => dispatch({ type: 'SET_CRITERIA1_VALUE', payload: value })}
          value2={state.criteria1Value2}
          setValue2={(value) => dispatch({ type: 'SET_CRITERIA1_VALUE2', payload: value })}
        />
        
        {/* Operador lógico y toggle para segundo criterio */}
        <Grid item xs={12}>
          <Paper elevation={0} sx={{ p: 2, bgcolor: 'grey.50', borderRadius: 2, border: '1px dashed', borderColor: 'grey.300' }}>
            <Stack direction={{ xs: 'column', sm: 'row' }} spacing={2} alignItems={{ xs: 'stretch', sm: 'center' }}>
              <Button
                variant={state.useCriteria2 ? "contained" : "outlined"}
                startIcon={state.useCriteria2 ? <Minus size={16} /> : <Plus size={16} />}
                onClick={() => dispatch({ type: 'TOGGLE_CRITERIA2' })}
                color={state.useCriteria2 ? "error" : "primary"}
                size="medium"
                sx={{ 
                  minWidth: 180,
                  fontWeight: 'bold'
                }}
              >
                {state.useCriteria2 ? "Quitar criterio adicional" : "Agregar criterio adicional"}
              </Button>
              
              {state.useCriteria2 && (
                <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
                  <Typography variant="body2" color="text.secondary" sx={{ fontWeight: 500 }}>
                    Combinar con:
                  </Typography>
                  <FormControl sx={{ minWidth: 120 }}>
                    <Select
                      value={state.logicalOperator}
                      onChange={(e) => dispatch({ type: 'SET_LOGICAL_OPERATOR', payload: e.target.value as LogicalOperator })}
                      size="small"
                      sx={{ bgcolor: 'white' }}
                    >
                      <MenuItem value={LogicalOperator.AND}>
                        <Chip label="Y (AND)" size="small" color="primary" />
                      </MenuItem>
                      <MenuItem value={LogicalOperator.OR}>
                        <Chip label="O (OR)" size="small" color="secondary" />
                      </MenuItem>
                    </Select>
                    <FormHelperText>Operador lógico entre criterios</FormHelperText>
                  </FormControl>
                </Box>
              )}
            </Stack>
          </Paper>
        </Grid>
        
        {/* Criterio 2 - Solo visible cuando está activado */}
        {state.useCriteria2 && (
          <CriteriaFieldset
            title="Criterio 2"
            fieldValue={state.criteria2Field}
            setFieldValue={(value) => dispatch({ type: 'SET_CRITERIA2_FIELD', payload: value })}
            operatorValue={state.criteria2Operator}
            setOperatorValue={(value) => dispatch({ type: 'SET_CRITERIA2_OPERATOR', payload: value })}
            value={state.criteria2Value}
            setValue={(value) => dispatch({ type: 'SET_CRITERIA2_VALUE', payload: value })}
            value2={state.criteria2Value2}
            setValue2={(value) => dispatch({ type: 'SET_CRITERIA2_VALUE2', payload: value })}
            showDivider
          />
        )}
        
        {/* Filtros adicionales */}
        <AdditionalFiltersFieldset
          stateId={state.stateId}
          setStateId={(value) => dispatch({ type: 'SET_STATE_ID', payload: value })}
          neighborhoodId={state.neighborhoodId}
          setNeighborhoodId={(value) => dispatch({ type: 'SET_NEIGHBORHOOD_ID', payload: value })}
          initialFiscalYear={state.initialFiscalYear}
          setInitialFiscalYear={(value) => dispatch({ type: 'SET_INITIAL_FISCAL_YEAR', payload: value })}
          finalFiscalYear={state.finalFiscalYear}
          setFinalFiscalYear={(value) => dispatch({ type: 'SET_FINAL_FISCAL_YEAR', payload: value })}
          states={states}
          loadingStates={loadingStates}
          neighborhoods={neighborhoods}
          loadingNeighborhoods={loadingNeighborhoods}
        />
        
        {/* Nota informativa */}
        <Grid item xs={12}>
          <Box 
            sx={{ 
              bgcolor: 'info.light', 
              borderRadius: 1, 
              p: 1.5, 
              display: 'flex',
              alignItems: 'flex-start',
              gap: 1,
            }}
          >
            <HelpCircle size={20} color="#0288d1" />
            <Typography variant="body2" color="info.dark">
              Esta búsqueda avanzada permite filtrar propiedades utilizando criterios específicos.
              Los resultados pueden variar según la combinación de filtros aplicados. Los parámetros
              de búsqueda se guardarán en la URL para facilitar el compartir y reutilizar búsquedas.
            </Typography>
          </Box>
        </Grid>
        
        {/* Botón de envío */}
        <Grid item xs={12}>
          <Box sx={{ display: "flex", justifyContent: "flex-end" }}>
            <Tooltip title="Realizar búsqueda avanzada con los criterios especificados">
              <span>
                <Button
                  type="submit"
                  variant="contained"
                  color="primary"
                  startIcon={<Search />}
                  size="large"
                  disabled={state.isSubmitting}
                >
                  {state.isSubmitting ? "Buscando..." : "Buscar"}
                </Button>
              </span>
            </Tooltip>
          </Box>
        </Grid>
      </Grid>
      </form>
    </Box>
  );
}
