import { Link } from 'react-router-dom';

const AccessDenied = () => (
  <main className="fh-empty mt-5">
    <h1 className="h3 text-body">You don't have access to this page</h1>
    <p>Ask an administrator if you think you should.</p>
    <Link to="/" className="btn btn-primary">Go to dashboard</Link>
  </main>
);

export default AccessDenied;
