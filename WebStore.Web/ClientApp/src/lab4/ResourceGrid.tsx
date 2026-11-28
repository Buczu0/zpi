import { DataGrid } from '@mui/x-data-grid'
import { plPL } from '@mui/x-data-grid/locales'
import type { GridColDef, GridRowsProp } from '@mui/x-data-grid'

const localeText = {
  ...plPL.components.MuiDataGrid.defaultProps.localeText,
  noRowsLabel: 'Brak rekordów',
  columnHeaderSortIconAriaLabel: (column: string, direction: 'asc' | 'desc' | null | undefined) => {
    if (direction === 'asc') return 'Sortuj rosnąco · ' + column
    if (direction === 'desc') return 'Sortuj malejąco · ' + column
    return 'Usuń sortowanie · ' + column
  },
}
const initialState = { pagination: { paginationModel: { pageSize: 5, page: 0 } } }

export default function ResourceGrid({ rows, columns, name }: { rows: GridRowsProp; columns: GridColDef[]; name: string }) {
  return <div className="l4-grid">
    <DataGrid rows={rows} columns={columns} aria-label={name}
      localeText={localeText} pageSizeOptions={[5]} initialState={initialState}
      disableRowSelectionOnClick density="standard" rowHeight={51} />
  </div>
}
