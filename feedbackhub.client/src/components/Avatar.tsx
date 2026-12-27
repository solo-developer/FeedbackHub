import React from 'react';

const initials = (name: string) => name.trim().split(/\s+/).map(part => part[0]).filter(Boolean).slice(0, 2).join('').toUpperCase();

const Avatar: React.FC<{ name?: string; image?: string | null; small?: boolean }> = ({ name = '', image, small }) => {
  const className = `fh-avatar ${small ? 'sm' : ''}`;
  return image
    ? <img src={image} alt="" className={className} />
    : <span className={className} title={name} aria-hidden="true">{initials(name)}</span>;
};

export default Avatar;
