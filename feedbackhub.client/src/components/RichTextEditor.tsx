import { useRef } from 'react';
import { Editor } from '@tinymce/tinymce-react';
import { pastedFiles } from '../utils/attachmentRules';

interface RichTextEditorProps {
  value: string;
  /** isUserEdit is false when the editor only tidied the HTML it was given. */
  onChange: (content: string, isUserEdit: boolean) => void;
  height?: number;
  disabled?: boolean;
  /** Receives files that are pasted or dropped into the editor. Without it, pictures become part of the text. */
  onFiles?: (files: File[]) => void;
}

const RichTextEditor = ({ value, onChange, height = 300, disabled = false, onFiles }: RichTextEditorProps) => {
  const latestOnFiles = useRef(onFiles);
  latestOnFiles.current = onFiles;

  const handleFiles = (e: Event, files: File[]) => {
    if (!latestOnFiles.current || files.length === 0) return;
    e.preventDefault();
    latestOnFiles.current(files);
  };

  return (
    <Editor
      apiKey="" // Leave it empty for self-hosted
      value={value}
      disabled={disabled}
      init={{
        height: height,
        menubar: false,
        statusbar: !disabled,
        plugins: ['link', 'lists', 'code', 'table'],
        toolbar: disabled ? false :
          'undo redo | formatselect | bold italic underline | alignleft aligncenter alignright | bullist numlist | code',
        skin: 'oxide',
        content_css: 'default',
        content_style: "body { font-family: system-ui, 'Segoe UI', sans-serif; font-size: 15px; line-height: 1.55; color: #16273a; }",
        language: 'en',
        setup: (editor: any) => {
          editor.on('paste', (e: ClipboardEvent) => handleFiles(e, pastedFiles(e.clipboardData)));
          editor.on('drop', (e: DragEvent) => handleFiles(e, Array.from(e.dataTransfer?.files ?? [])));
        },
      }}
      // The editor marks itself dirty only after reporting the first typed character, so focus counts too.
      onEditorChange={(content, editor) => onChange(content, editor.isDirty() || editor.hasFocus())}
    />
  );
};

export default RichTextEditor;
