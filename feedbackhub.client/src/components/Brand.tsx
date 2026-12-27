import React from 'react';

/** The speech bubble and tick from the logo. */
export const BrandMark: React.FC<{ size?: number; bubble?: string }> = ({ size = 30, bubble = '#fff' }) => (
  <svg width={size} height={size} viewBox="0 0 48 48" aria-hidden="true">
    <path d="M9 5h30a6 6 0 0 1 6 6v22a6 6 0 0 1-6 6H21l-9.2 6.6A1.8 1.8 0 0 1 9 44.100V39a6 6 0 0 1-6-6V11a6 6 0 0 1 6-6z" fill={bubble} />
    <path d="M14 23l7.500 7.500L35 16" fill="none" stroke="#f7941e" strokeWidth="6" strokeLinecap="round" strokeLinejoin="round" />
  </svg>
);

/** Two-column frame for the signed-out pages. */
export const AuthLayout: React.FC<{ children: React.ReactNode }> = ({ children }) => (
  <div className="fh-auth">
    <div className="fh-auth-brand">
      <svg viewBox="0 0 400 400" aria-hidden="true">
        <path d="M150 20h200a36 36 0 0 1 36 36v130a36 36 0 0 1-36 36h-20v40a8 8 0 0 1-13 6l-56-46H150a36 36 0 0 1-36-36V56a36 36 0 0 1 36-36z" fill="#fff" opacity=".07" />
        <path d="M70 110h210a38 38 0 0 1 38 38v140a38 38 0 0 1-38 38H150l-58 48a9 9 0 0 1-15-7v-41h-7a38 38 0 0 1-38-38V148a38 38 0 0 1 38-38z" fill="#fff" opacity=".12" />
        <path d="M110 220l44 44 88-92" fill="none" stroke="#f7941e" strokeWidth="34" strokeLinecap="round" strokeLinejoin="round" />
      </svg>
      <div className="fh-brand"><BrandMark size={34} /> FeedbackHub</div>
      <div>
        <h1>Client Feedback Portal</h1>
        <p>Track your feedback, stay updated on changes, and communicate directly with the development team.</p>
      </div>
    </div>
    <main className="fh-auth-form"><div>{children}</div></main>
  </div>
);
