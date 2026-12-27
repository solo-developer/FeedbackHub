import { useEffect } from 'react';

/** Asks before leaving the page by closing it or following a link while there are unsaved changes. */
export const useUnsavedWarning = (hasChanges: boolean) => {
  useEffect(() => {
    if (!hasChanges) return;

    const beforeUnload = (e: BeforeUnloadEvent) => e.preventDefault();
    const beforeLink = (e: MouseEvent) => {
      const link = (e.target as Element).closest?.('a[href]') as HTMLAnchorElement | null;
      if (!link || link.target === '_blank' || link.getAttribute('href')?.startsWith('#')) return;
      if (!window.confirm('You have unsaved changes. Leave without saving?')) {
        e.preventDefault();
        e.stopPropagation();
      }
    };

    window.addEventListener('beforeunload', beforeUnload);
    document.addEventListener('click', beforeLink, true);
    return () => {
      window.removeEventListener('beforeunload', beforeUnload);
      document.removeEventListener('click', beforeLink, true);
    };
  }, [hasChanges]);
};
