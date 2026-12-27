import React, { ReactNode } from 'react';

interface PanelProps {
  title: string;
  headerContent?: ReactNode; // Actions shown beside the title
  /** Shown between the title and the panel. */
  intro?: ReactNode;
  children: ReactNode;
}

const PagePanel: React.FC<PanelProps> = ({ title, headerContent, intro, children }) => (
  <>
    <div className="fh-page-head">
      <h1>{title}</h1>
      {headerContent && <div>{headerContent}</div>}
    </div>
    {intro}
    <div className="card"><div className="card-body">{children}</div></div>
  </>
);

export default PagePanel;
