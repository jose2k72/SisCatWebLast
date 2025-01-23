import Grid from '@mui/material/Grid';
import { StaticsTable, StaticsTableSkeleton } from './statics-table';
import { useStaticsPropertyQueries } from '@/lib/api/services/statics/queries';
import { PropertyStaticsSearchParams } from '@/lib/api/services/statics/statics-search-params';

interface PropertyStaticsTableProps {
  searchParams: PropertyStaticsSearchParams;
}

export function PropertyStaticsTable({ searchParams }: PropertyStaticsTableProps) {
  const queriesResults = useStaticsPropertyQueries(searchParams);

  const tables = [
    {
      name: "Evolución del I.B.I",
      columns: ['Año', 'IBI', 'IBI Potencial'],
    },
    {
      name: "Evolución de Valores Catastrales",
      columns: ['Año', 'Valor Catastral', 'Valor Terreno', 'Valor Mejoras', 'Valor Edificaciones', 'Valor Mejoras Edificaciones'],
    },
    {
      name: "Evolución de Deudas",
      columns: ['Año', 'Deuda', 'Multa'],
    },
    {
      name: "Evolución de C.B.U de Terreno y Edificación",
      columns: ['Año', 'CBU Terreno', 'CBU Edif'],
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