import React, { useEffect, useState } from 'react';
import { extensionOf } from '../utils/attachmentRules';

/** An address for showing a file in the page, released when it is no longer needed. */
export const useFileAddress = (file?: Blob) => {
  const [address, setAddress] = useState<string>();
  useEffect(() => {
    if (!file) return;
    const created = URL.createObjectURL(file);
    setAddress(created);
    return () => {
      setAddress(undefined);
      URL.revokeObjectURL(created);
    };
  }, [file]);
  return address;
};

/** Small picture of an image, or the extension of any other file. */
const FileThumbnail: React.FC<{ name: string; image?: Blob }> = ({ name, image }) => {
  const address = useFileAddress(image);
  return <span className="fh-thumb">{address ? <img src={address} alt="" /> : extensionOf(name)}</span>;
};

export default FileThumbnail;
