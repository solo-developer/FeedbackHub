import React, { ReactNode } from 'react';

interface PanelProps {
  title: string;
  headerContent?: ReactNode; // Actions shown beside the title
  children: ReactNode;
}

const PagePanel: React.FC<PanelProps> = ({ title, headerContent, children }) => (
  <>
    <div className="fh-page-head">
      <h1>{title}</h1>
      {headerContent && <div>{headerContent}</div>}
    </div>
    <div className="card"><div className="card-body">{children}</div></div>
  </>
);

export default PagePanel;
