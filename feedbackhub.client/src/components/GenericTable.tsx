import React, {
  useEffect,
  useState,
  forwardRef,
  useImperativeHandle,
} from 'react';
import {
  useReactTable,
  ColumnDef,
  flexRender,
  getCoreRowModel,
  getSortedRowModel,
  getPaginationRowModel,
  getFilteredRowModel,
  SortingState,
} from '@tanstack/react-table';
import * as XLSX from 'xlsx';


interface ServerPaginationProps {
  totalCount: number;
  currentPage: number; // 1-based
  onPageChange: (page: number) => void;
  onPageSizeChange?: (size: number) => void;
}

interface ExportToExcelProps{
  fileName? : string;
  enableExporting :boolean;  
  getServerExportData? : () => void;
}

/** A column, and how it is exported to Excel. */
export type TableColumn<T> = ColumnDef<T, any> & {
  exportable?: boolean;
  exportOnly?: boolean;
  exportHeader?: string;
  exportValue?: (row: T) => unknown;
};

interface GenericTableProps<T> {
  columns: TableColumn<T>[];
  data: T[];
  isLoading?: boolean;

  enablePagination?: boolean;
  paginationType?: 'client' | 'server';
  pageSize?: number;
  serverPaginationProps?: ServerPaginationProps;
  exportProps? : ExportToExcelProps;
  enableExporting?: boolean,
  /** Shown in the row above the table, before the export button. */
  renderFilters?: () => React.ReactNode;
  onSortChange?: (sortedColumn: { id: string; desc: boolean }) => void;

  getRowId?: (row: T) => string | number;
  /** Adds a checkbox to each row; read the choice with getSelectedIds. */
  selectable?: boolean;
  /** Adds a checkbox to each row, and shows this above the table while any are chosen. Rows that are no longer listed are left out. */
  renderSelectionActions?: (ids: (string | number)[], clear: () => void) => React.ReactNode;
  onRowClick?: (row: T) => void;
}

export interface GenericTableHandle {
  getSelectedIds: () => (string | number)[];
}

const GenericTable = forwardRef(<T extends object>(
  {
    columns,
    data,
    isLoading = false,
    enablePagination = false,
    paginationType = 'client',
    pageSize = 10,
    serverPaginationProps,
    renderFilters,
    exportProps,
    onSortChange,
    renderSelectionActions,
    selectable = !!renderSelectionActions,
    onRowClick,
    getRowId = (row: T) => {
      if (!(row as any)._internalId) {
        (row as any)._internalId = crypto.randomUUID();
      }
      return (row as any)._internalId;
    },
  }: GenericTableProps<T>,
  ref: React.Ref<GenericTableHandle>
) => {
  const [sorting, setSorting] = useState<SortingState>([]);
  const [selectedIds, setSelectedIds] = useState<Set<string | number>>(new Set());
  const listedSelectedIds = selectable ? data.map(getRowId).filter(id => selectedIds.has(id)) : [];
  const select = (ids: (string | number)[], isSelected: boolean) => {
    const next = new Set(listedSelectedIds);
    ids.forEach(id => { if (isSelected) next.add(id); else next.delete(id); });
    setSelectedIds(next);
  };
  const [globalFilter, setGlobalFilter] = useState('');
  // With server paging the page owns the position, so the table always shows what was fetched.
  const currentPageSize = pageSize;
  const currentPageIndex = (serverPaginationProps?.currentPage ?? 1) - 1;

  const totalCount =
    paginationType === 'server'
      ? serverPaginationProps?.totalCount ?? 0
      : data.length;

  const totalPages =
    paginationType === 'server'
      ? Math.ceil(totalCount / currentPageSize)
      : undefined;

  const updatedColumns: ColumnDef<T, any>[] = [
    ...(selectable ? [{
      id: '_select',
      header: ({ table }) => {
        const ids = table.getRowModel().rows.map(row => getRowId(row.original));
        const allSelected = ids.length > 0 && ids.every(id => selectedIds.has(id));
        const someSelected = ids.some(id => selectedIds.has(id));
        return (
          <label className="fh-select">
            <input
              type="checkbox"
              className="form-check-input"
              aria-label="Select all on this page"
              checked={allSelected}
              disabled={ids.length === 0}
              ref={el => { if (el) el.indeterminate = someSelected && !allSelected; }}
              onChange={e => select(ids, e.target.checked)}
            />
          </label>
        );
      },
      cell: ({ row }) => {
        const id = getRowId(row.original);
        return (
          <label className="fh-select">
            <input type="checkbox" className="form-check-input" aria-label="Select this row" checked={selectedIds.has(id)} onChange={e => select([id], e.target.checked)} />
          </label>
        );
      },
    } as ColumnDef<T, any>] : []),
    ...columns.filter((column: any) => !column.exportOnly).map(column => ({
      ...column,
      enableSorting: column.enableSorting ?? false,
    })),
  ];

  const table = useReactTable({
    data,
    columns: updatedColumns,
    getCoreRowModel: getCoreRowModel(),
    getSortedRowModel: getSortedRowModel(),
    getFilteredRowModel: getFilteredRowModel(),
    getPaginationRowModel: getPaginationRowModel(),
    manualPagination: paginationType === 'server',
    pageCount: totalPages,
    state: {
      sorting,
      globalFilter,
      ...(paginationType === 'server' && {
        pagination: {
          pageIndex: currentPageIndex,
          pageSize: currentPageSize,
        },
      }),
    },
    onSortingChange: updater => {
      const updated = typeof updater === 'function' ? updater(sorting) : updater;
      setSorting(updated.length > 0 ? [updated[0]] : []);
    },
    onGlobalFilterChange: setGlobalFilter,
  });

  useEffect(() => {
    if (onSortChange && sorting.length > 0) {
      onSortChange(sorting[0]);
    }
  }, [sorting, onSortChange]);

  useImperativeHandle(ref, () => ({
    getSelectedIds: () => listedSelectedIds,
  }));

  const pagination = table.getState().pagination;
  const filteredTotal =
    paginationType === 'server'
      ? totalCount
      : table.getFilteredRowModel().rows.length;

  const pageStart =
    filteredTotal === 0 ? 0 : pagination.pageIndex * pagination.pageSize + 1;
  const pageEnd = Math.min(
    (pagination.pageIndex + 1) * pagination.pageSize,
    filteredTotal
  );
  const handleExport = async () => {
    const exportableColumns = columns.filter((col: any) => col.exportable !== false);
    const exportRows: any[] = [];

    const sourceData = paginationType == 'server'
      ? await (exportProps?.getServerExportData?.() ?? Promise.resolve([]))
      : table.getFilteredRowModel().rows.map((r) => r.original);

    sourceData.forEach((row: any) => {
      const exportRow: any = {};
      exportableColumns.forEach((col: any) => {
        const key = col.accessorKey || col.id;
        const value =
          typeof col.exportValue === 'function'
            ? col.exportValue(row)
            : row[key];
        exportRow[col.exportHeader ?? col.header ?? col.id] = value;
      });
      exportRows.push(exportRow);
    });

    const worksheet = XLSX.utils.json_to_sheet(exportRows);
    const workbook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(workbook, worksheet, 'Export');
    XLSX.writeFile(workbook,exportProps?.fileName ?? 'ExportedData.xlsx');
  };

  const handlePageSizeChange = (size: number) => {
    if (paginationType === 'server' && serverPaginationProps) {
      serverPaginationProps.onPageSizeChange?.(size);
    } else {
      table.setPageSize(size);
    }
  };

  const handlePreviousPage = () => {
    if (paginationType === 'server' && serverPaginationProps) {
      if (currentPageIndex > 0) {
        const newPage = currentPageIndex; // 0-based to 1-based
        serverPaginationProps.onPageChange(newPage);
      }
    } else {
      table.previousPage();
    }
  };

  const handleNextPage = () => {
    if (paginationType === 'server' && serverPaginationProps) {
      const newPage = currentPageIndex + 2;
      if (newPage <= (totalPages ?? 1)) {
        serverPaginationProps.onPageChange(newPage);
      }
    } else {
      table.nextPage();
    }
  };

  const rows = table.getRowModel().rows;
  const canExport = exportProps?.enableExporting == true || paginationType == 'client';
  const canSearch = paginationType === 'client' && enablePagination;
  const pageCount = (paginationType === 'server' ? totalPages : table.getPageCount()) || 1;

  const handleRowClick = (e: React.MouseEvent, row: T) => {
    // Buttons and links inside the row keep their own action.
    if (!(e.target as Element).closest('a, button, input, label, [role=button]')) onRowClick?.(row);
  };

  return (
    <div>
      {(renderFilters || canExport || canSearch) && (
        <div className="fh-table-tools">
          {renderFilters?.()}
          {canSearch && (
            <input
              type="search"
              className="form-control"
              aria-label="Search"
              placeholder="Search..."
              value={globalFilter ?? ''}
              onChange={e => setGlobalFilter(e.target.value)}
            />
          )}
          {canExport && (
            <button type="button" className="btn btn-outline-secondary fh-export" onClick={handleExport}>Export to Excel</button>
          )}
        </div>
      )}

      {listedSelectedIds.length > 0 && renderSelectionActions?.(listedSelectedIds, () => setSelectedIds(new Set()))}

      <div className={`table-responsive ${isLoading ? 'fh-loading' : ''}`} aria-busy={isLoading}>
        <table className={`table ${onRowClick ? 'table-hover' : ''}`}>
          <thead>
            {table.getHeaderGroups().map(headerGroup => (
              <tr key={headerGroup.id}>
                {headerGroup.headers.map(header => (
                  <th key={header.id} role={header.column.getCanSort() ? 'button' : undefined} onClick={header.column.getToggleSortingHandler()}>
                    {flexRender(header.column.columnDef.header, header.getContext())}
                    {header.column.getIsSorted() && (header.column.getIsSorted() === 'desc' ? ' ↓' : ' ↑')}
                  </th>
                ))}
              </tr>
            ))}
          </thead>
          <tbody>
            {rows.length === 0 ? (
              <tr><td colSpan={updatedColumns.length} className="fh-empty">{isLoading ? 'Loading...' : 'Nothing to show here.'}</td></tr>
            ) : (
              rows.map(row => (
                <tr key={row.id} className={onRowClick ? 'fh-row-link' : ''} onClick={e => handleRowClick(e, row.original)}>
                  {row.getVisibleCells().map(cell => <td key={cell.id}>{flexRender(cell.column.columnDef.cell, cell.getContext())}</td>)}
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>

      {enablePagination && (
        <div className="fh-table-foot">
          <label className="d-flex align-items-center gap-2 fh-sub">
            Rows per page
            <select className="form-select form-select-sm w-auto" value={pagination.pageSize} onChange={e => handlePageSizeChange(Number(e.target.value))}>
              {[5, 10, 20, 50].map(size => <option key={size} value={size}>{size}</option>)}
            </select>
          </label>
          <span className="fh-sub">Showing {pageStart}–{pageEnd} of {filteredTotal}</span>
          <div className="d-flex align-items-center gap-2">
            <button type="button" className="btn btn-sm btn-outline-secondary" onClick={handlePreviousPage} disabled={pagination.pageIndex === 0}>Previous</button>
            <span className="fh-sub">Page {pagination.pageIndex + 1} of {pageCount}</span>
            <button type="button" className="btn btn-sm btn-outline-secondary" onClick={handleNextPage} disabled={pagination.pageIndex + 1 >= pageCount}>Next</button>
          </div>
        </div>
      )}
    </div>
  );
}) as <T extends object>(props: GenericTableProps<T> & React.RefAttributes<GenericTableHandle>) => React.ReactElement; // forwardRef forgets the type of the rows.

export default GenericTable;
