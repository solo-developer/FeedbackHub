import React from 'react';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { IconDefinition } from '@fortawesome/free-solid-svg-icons';

/** Icon button for the action column of a table. */
const RowAction: React.FC<{ icon: IconDefinition; label: string; onClick: () => void; danger?: boolean }> = ({ icon, label, onClick, danger }) => (
  <button type="button" className={`fh-action ${danger ? 'danger' : ''}`} title={label} aria-label={label} onClick={onClick}>
    <FontAwesomeIcon icon={icon} />
  </button>
);

export default RowAction;
