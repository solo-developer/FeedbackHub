import { Editor } from '@tinymce/tinymce-react';

interface RichTextEditorProps {
  value: string;
  /** isUserEdit is false when the editor only tidied the HTML it was given. */
  onChange: (content: string, isUserEdit: boolean) => void;
  height?: number;
  disabled?: boolean;
}

const RichTextEditor = ({ value, onChange, height = 300, disabled = false }: RichTextEditorProps) => {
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
      }}
      // The editor marks itself dirty only after reporting the first typed character, so focus counts too.
      onEditorChange={(content, editor) => onChange(content, editor.isDirty() || editor.hasFocus())}
    />
  );
};

export default RichTextEditor;
