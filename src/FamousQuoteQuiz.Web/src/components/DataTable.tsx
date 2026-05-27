import { useState, ReactNode } from 'react';
import { Box, Select, MenuItem, FormControl, InputLabel, Button } from '@mui/material';
import {
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TableSortLabel,
  Paper,
  Typography,
} from '@mui/material';
import { tableContainerSx, tableHeadCellSx, tableCellSx, emptyRowSx } from './DataTable.styles';

export interface Column<T> {
  key: string;
  label: string;
  render?: (item: T) => ReactNode;
  sortable?: boolean;
}

interface DataTableProps<T> {
  columns: Column<T>[];
  data: T[];
  keyField: string;
}

// eslint-disable-next-line @typescript-eslint/no-explicit-any
export default function DataTable<T extends Record<string, any>>({
  columns,
  data,
  keyField,
}: DataTableProps<T>) {
  const pageSizeOptions = [5, 10, 20];
  const [pageSize, setPageSize] = useState<number>(10);
  const [page, setPage] = useState<number>(0);
  const [sortKey, setSortKey] = useState<string | null>(null);
  const [sortDir, setSortDir] = useState<'asc' | 'desc'>('asc');

  const handleSort = (key: string) => {
    if (sortKey === key) {
      setSortDir(sortDir === 'asc' ? 'desc' : 'asc');
    } else {
      setSortKey(key);
      setSortDir('asc');
    }
  };


  const sortedData = [...data].sort((a, b) => {
    if (!sortKey) return 0;
    const aVal = String(a[sortKey] ?? '');
    const bVal = String(b[sortKey] ?? '');
    const cmp = aVal.localeCompare(bVal);
    return sortDir === 'asc' ? cmp : -cmp;
  });

  // Pagination
  const pagedData = sortedData.slice(page * pageSize, page * pageSize + pageSize);
  const pageCount = Math.ceil(sortedData.length / pageSize);

  return (
    <Box>
      <TableContainer component={Paper} sx={tableContainerSx}>
        <Table>
          <TableHead>
            <TableRow>
              {columns.map((col) => (
                <TableCell key={col.key} sx={tableHeadCellSx}>
                  {col.sortable !== false ? (
                    <TableSortLabel
                      active={sortKey === col.key}
                      direction={sortKey === col.key ? sortDir : 'asc'}
                      onClick={() => handleSort(col.key)}
                    >
                      {col.label}
                    </TableSortLabel>
                  ) : (
                    col.label
                  )}
                </TableCell>
              ))}
            </TableRow>
          </TableHead>
          <TableBody>
            {pagedData.length === 0 ? (
              <TableRow>
                <TableCell colSpan={columns.length} sx={emptyRowSx}>
                  <Typography color="textSecondary">No data found</Typography>
                </TableCell>
              </TableRow>
            ) : (
              pagedData.map((item) => (
                <TableRow key={String(item[keyField])} hover>
                  {columns.map((col) => (
                    <TableCell key={col.key} sx={tableCellSx}>
                      {col.render ? col.render(item) : String(item[col.key] ?? '')}
                    </TableCell>
                  ))}
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>
      </TableContainer>
      <Box sx={{ display: 'flex', justifyContent: 'flex-end', alignItems: 'center', mt: 1 }}>
        <FormControl size="small" sx={{ minWidth: 120 }}>
          <InputLabel id="page-size-label">Rows per page</InputLabel>
          <Select
            labelId="page-size-label"
            value={pageSize}
            label="Rows per page"
            onChange={(e) => {
              setPageSize(Number(e.target.value));
              setPage(0);
            }}
          >
            {pageSizeOptions.map((size) => (
              <MenuItem key={size} value={size}>{size}</MenuItem>
            ))}
          </Select>
        </FormControl>
        <Box sx={{ ml: 2, fontSize: 14 }}>
          Page {page + 1} of {pageCount}
          {page > 0 && (
            <Button size="small" sx={{ ml: 1 }} onClick={() => setPage(page - 1)}>&lt;</Button>
          )}
          {page < pageCount - 1 && (
            <Button size="small" sx={{ ml: 1 }} onClick={() => setPage(page + 1)}>&gt;</Button>
          )}
        </Box>
      </Box>
    </Box>
  );
}
