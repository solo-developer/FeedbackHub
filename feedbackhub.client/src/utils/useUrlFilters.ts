import { useSearchParams } from 'react-router-dom';

/** Keeps list filters in the page address, so they survive going back and can be linked to. */
export const useUrlFilters = () => {
  const [params, setParams] = useSearchParams();

  const text = (key: string) => params.get(key) ?? '';
  const number = (key: string) => Number(params.get(key)) || undefined;

  const update = (changes: Record<string, string | number | undefined>) =>
    setParams(current => {
      const next = new URLSearchParams(current);
      // Any change of filter starts again from the first page.
      next.delete('page');
      Object.entries(changes).forEach(([key, value]) => (value ? next.set(key, String(value)) : next.delete(key)));
      return next;
    }, { replace: true });

  const clear = () => setParams({}, { replace: true });

  const page = number('page') ?? 1;
  const pageSize = number('size') ?? 10;

  /** Goes to the last page that has rows, for when the rows of the current one no longer match. */
  const leaveEmptyPage = ({ Data, TotalCount }: { Data: unknown[]; TotalCount: number }) => {
    if (Data.length === 0 && TotalCount > 0) update({ page: Math.ceil(TotalCount / pageSize) });
  };

  return { text, number, update, clear, leaveEmptyPage, page, pageSize, key: params.toString() };
};

export type UrlFilters = ReturnType<typeof useUrlFilters>;
