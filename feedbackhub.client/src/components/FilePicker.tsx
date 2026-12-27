import React, { useEffect, useId, useRef, useState } from 'react';
import FileThumbnail from './FileThumbnail';
import { ACCEPTED_FILES, addAllowedFiles, FILE_LIMITS, formatSize, isImage, pastedFiles } from '../utils/attachmentRules';

interface FilePickerProps {
  files: File[];
  onChange: (files: File[]) => void;
  disabled?: boolean;
}

/** Collects files to upload: chosen, dropped, or pasted anywhere on the page. */
const FilePicker: React.FC<FilePickerProps> = ({ files, onChange, disabled = false }) => {
  const id = useId();
  const [isOver, setIsOver] = useState(false);
  const [problems, setProblems] = useState<string[]>([]);

  const add = (added: File[]) => {
    if (disabled || added.length === 0) return;
    const result = addAllowedFiles(files, added);
    setProblems(result.problems);
    onChange(result.files);
  };
  const latestAdd = useRef(add);
  latestAdd.current = add;

  useEffect(() => {
    const onPaste = (e: ClipboardEvent) => {
      const pasted = pastedFiles(e.clipboardData);
      if (pasted.length === 0) return;
      e.preventDefault();
      latestAdd.current(pasted);
    };
    // Without this, a file dropped just beside the box replaces the page.
    const keepPage = (e: DragEvent) => { if (e.dataTransfer?.types.includes('Files')) e.preventDefault(); };
    document.addEventListener('paste', onPaste);
    document.addEventListener('dragover', keepPage);
    document.addEventListener('drop', keepPage);
    return () => {
      document.removeEventListener('paste', onPaste);
      document.removeEventListener('dragover', keepPage);
      document.removeEventListener('drop', keepPage);
    };
  }, []);

  return (
    <div>
      <div
        className={`fh-drop ${isOver ? 'over' : ''}`}
        onDragOver={e => { e.preventDefault(); setIsOver(true); }}
        onDragLeave={() => setIsOver(false)}
        onDrop={e => { e.preventDefault(); setIsOver(false); add(Array.from(e.dataTransfer.files)); }}
      >
        <input
          type="file"
          id={id}
          className="visually-hidden"
          multiple
          accept={ACCEPTED_FILES}
          disabled={disabled}
          onChange={e => {
            add(Array.from(e.target.files ?? []));
            e.target.value = ''; // Lets the same file be chosen again after removing it.
          }}
        />
        <span><label htmlFor={id}>Choose files</label>, drop them here, or paste a screenshot</span>
        <span className="fh-sub">{FILE_LIMITS}</span>
      </div>
      {problems.length > 0 && <div className="fh-file-problems" role="alert">{problems.map(problem => <div key={problem}>{problem}</div>)}</div>}
      {files.length > 0 && (
        <ul className="fh-files">
          {files.map((file, index) => (
            <li key={`${file.name}-${file.lastModified}-${index}`}>
              <FileThumbnail name={file.name} image={isImage(file.name) ? file : undefined} />
              <span className="name">{file.name}<span className="fh-sub">{formatSize(file.size)}</span></span>
              <button type="button" className="btn btn-sm btn-outline-secondary" aria-label={`Remove ${file.name}`} disabled={disabled} onClick={() => onChange(files.filter(other => other !== file))}>Remove</button>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
};

export default FilePicker;
