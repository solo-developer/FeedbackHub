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

interface GenericTableProps<T> {
  columns: ColumnDef<T, any>[];
  data: T[];
  isLoading?: boolean;

  enablePagination?: boolean;
  paginationType?: 'client' | 'server';
  pageSize?: number;
  serverPaginationProps?: ServerPaginationProps;
  exportProps? : ExportToExcelProps;
  enableExporting?: boolean,
  renderFilters?: () => React.ReactNode;
  onSortChange?: (sortedColumn: { id: string; desc: boolean }) => void;

  getRowId?: (row: T) => string | number;
  /** Adds a checkbox to each row; read the choice with getSelectedIds. */
  selectable?: boolean;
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
    selectable = false,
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
        const allSelected = table.getRowModel().rows.every(row =>
          selectedIds.has(getRowId(row.original))
        );
        const isIndeterminate =
          !allSelected && table.getRowModel().rows.some(row =>
            selectedIds.has(getRowId(row.original))
          );

        return (
          <input
            type="checkbox"
            checked={allSelected}
            ref={el => {
              if (el) el.indeterminate = isIndeterminate;
            }}
            onChange={e => {
              const checked = e.target.checked;
              const newSelectedIds = new Set(selectedIds);
              table.getRowModel().rows.forEach(row => {
                const id = getRowId(row.original);
                if (checked) {
                  newSelectedIds.add(id);
                } else {
                  newSelectedIds.delete(id);
                }
              });
              setSelectedIds(newSelectedIds);
            }}
          />
        );
      },
      cell: ({ row }) => {
        const id = getRowId(row.original);
        return (
          <input
            type="checkbox"
            checked={selectedIds.has(id)}
            onChange={e => {
              const newSelectedIds = new Set(selectedIds);
              if (e.target.checked) {
                newSelectedIds.add(id);
              } else {
                newSelectedIds.delete(id);
              }
              setSelectedIds(newSelectedIds);
            }}
          />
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
    getSelectedIds: () => Array.from(selectedIds),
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
        exportRow[col.header ?? col.id] = value;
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
    if (!(e.target as Element).closest('a, button, input, [role=button]')) onRowClick?.(row);
  };

  return (
    <div>
      {renderFilters && <div className="mb-3">{renderFilters()}</div>}
      {(canExport || canSearch) && (
        <div className="mb-2 d-flex justify-content-end gap-2">
          {canSearch && (
            <input
              type="search"
              className="form-control form-control-sm me-auto"
              style={{ maxWidth: '18rem' }}
              aria-label="Search"
              placeholder="Search..."
              value={globalFilter ?? ''}
              onChange={e => setGlobalFilter(e.target.value)}
            />
          )}
          {canExport && (
            <button type="button" className="btn btn-outline-secondary btn-sm" onClick={handleExport}>Export to Excel</button>
          )}
        </div>
      )}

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
});

export default GenericTable;
