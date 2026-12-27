/** Limits shown before uploading. The server decides, in AttachmentRules.cs; keep the two the same. */
const IMAGES = ['png', 'jpg', 'jpeg', 'jfif', 'gif', 'webp', 'bmp'];
const OTHERS = ['pdf', 'doc', 'docx', 'xls', 'xlsx', 'ppt', 'pptx', 'odt', 'ods', 'rtf', 'txt', 'log', 'csv', 'json', 'xml', 'msg', 'eml', 'mp4', 'mov', 'webm', 'zip'];
const MEGABYTE = 1024 * 1024;
const MAX_FILE = 10;
const MAX_TOTAL = 25;

export const ACCEPTED_FILES = [...IMAGES, ...OTHERS].map(extension => `.${extension}`).join(',');
export const FILE_LIMITS = `Images, documents, videos or zip files, up to ${MAX_FILE} MB each.`;

export const extensionOf = (name: string) => (name.includes('.') ? name.split('.').pop()!.toLowerCase() : '');
export const isImage = (name: string) => IMAGES.includes(extensionOf(name));

export const formatSize = (bytes: number) => bytes >= MEGABYTE ? `${(bytes / MEGABYTE).toFixed(1)} MB` : `${Math.max(1, Math.round(bytes / 1024))} KB`;

/** Adds the files that are allowed, and explains why others are not. */
export const addAllowedFiles = (current: File[], added: File[]) => {
  const files = [...current];
  const problems: string[] = [];
  added.forEach(file => {
    const total = files.reduce((sum, other) => sum + other.size, file.size);
    if (![...IMAGES, ...OTHERS].includes(extensionOf(file.name))) problems.push(`"${file.name}" is not a type of file that can be attached.`);
    else if (file.size === 0) problems.push(`"${file.name}" is empty.`);
    else if (file.size > MAX_FILE * MEGABYTE) problems.push(`"${file.name}" is larger than ${MAX_FILE} MB.`);
    else if (total > MAX_TOTAL * MEGABYTE) problems.push(`"${file.name}" was left out, because one upload can be at most ${MAX_TOTAL} MB.`);
    else files.push(file);
  });
  return { files, problems };
};

/** Files in a paste, such as a screenshot. Empty when text was copied, as from Word, which adds a picture of it. */
export const pastedFiles = (data: DataTransfer | null): File[] => {
  if (!data || data.types.includes('text/plain')) return [];
  // Every pasted screenshot is called image.png, so name it after the time instead.
  const now = new Date();
  const time = [now.getHours(), now.getMinutes(), now.getSeconds()].map(part => String(part).padStart(2, '0')).join('.');
  return Array.from(data.files).map((file, index) => file.name === 'image.png'
    ? new File([file], `Screenshot ${time}${index ? ` (${index + 1})` : ''}.png`, { type: file.type })
    : file);
};
