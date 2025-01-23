import Grid from '@mui/material/Grid';
import { StaticsTable, StaticsTableSkeleton } from './statics-table';
import { useStaticsGroupsQueries } from '@/lib/api/services/statics/queries';
import { useQueryStates } from 'nuqs';
import { staticsGroupSearchParams } from '@/lib/api/services/statics/statics-search-params';

/**
 * GroupStaticsTable component renders a set of tables displaying various statistics.
 * It uses query parameters to fetch data and displays loading skeletons while data is being fetched.
 * 
 * The component defines four tables with different sets of columns:
 * - "Evolución del I.B.I" with columns: 'Item', 'Año', 'Cantidad', 'Total', 'Min', 'Max', 'Promedio', 'DevEstandar', 'Varianza'
 * - "Evolución de Deudas" with columns: 'Item', 'Año', 'Cantidad', 'Total', 'Min', 'Max', 'Promedio', 'DevEstandar', 'Varianza'
 * - "Evolución del C.B.U de Terreno" with columns: 'Orden', 'Cantidad', 'CBU'
 * - "Evolución de Edificación" with columns: 'Orden', 'Cantidad', 'CBU'
 * 
 * Each table is rendered inside a Grid item. If the data for a table is still loading, a skeleton component is shown.
 * 
 * @returns {JSX.Element} The rendered GroupStaticsTable component.
 */
export function GroupStaticsTable() {
  const [searchParams] = useQueryStates(staticsGroupSearchParams);
  const queriesResults = useStaticsGroupsQueries(searchParams);

  const tables = [
    {
      name: "Evolución del I.B.I",
      columns: ['Item', 'Año', 'Cantidad', 'Total', 'Min', 'Max', 'Promedio', 'DevEstandar', 'Varianza'],
    },
    {
      name: "Evolución de Deudas",
      columns: ['Item', 'Año', 'Cantidad', 'Total', 'Min', 'Max', 'Promedio', 'DevEstandar', 'Varianza'],
    },
    {
      name: "Evolución del C.B.U de Terreno",
      columns: ['Orden', 'Cantidad', 'CBU'],
    },
    {
      name: "Evolución de Edificación",
      columns: ['Orden', 'Cantidad', 'CBU'],
    },
  ];

  return (
    <Grid container spacing={3}>
      {queriesResults.map((queryResult, index) => (
        <Grid item xs={12} md={index > 1 ? 6 : 12} key={tables[index].name}>
          {queryResult.isLoading ? (
            <StaticsTableSkeleton columns={tables[index].columns} />
          ) : (
            <StaticsTable
              name={tables[index].name}
              columns={tables[index].columns}
              data={queryResult.data || []}
              onOpenChart={() => false}
            />
          )}
        </Grid>
      ))}
    </Grid>
  );
}