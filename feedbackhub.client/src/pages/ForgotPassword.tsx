import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import { AuthLayout } from '../components/Brand';
import { forgotPasswordAsync } from '../services/UserService';

const ForgotPasswordPage: React.FC = () => {
  const [email, setEmail] = useState('');
  const [error, setError] = useState('');
  const [isSending, setIsSending] = useState(false);
  const [isSent, setIsSent] = useState(false);

  const send = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSending(true);
    setError('');
    const response = await forgotPasswordAsync({ Email: email });
    setIsSending(false);
    if (response.Success) setIsSent(true);
    else setError(response.Message);
  };

  return (
    <AuthLayout>
      <h2>Forgot password</h2>
      {isSent ? (
        <div className="alert alert-success" role="status">
          If <strong>{email}</strong> belongs to an account, a link to choose a new password is on its way. It works for 1 hour. Check your spam folder if you don't see it.
        </div>
      ) : (
        <form onSubmit={send} className="d-grid gap-3">
          <p className="m-0 text-secondary">Enter your email and we'll send you a link to choose a new password.</p>
          {error && <div className="alert alert-danger m-0" role="alert">{error}</div>}
          <div>
            <label className="form-label" htmlFor="forgot-email">Email</label>
            <input id="forgot-email" type="email" autoComplete="username" required className="form-control form-control-lg" value={email} onChange={e => setEmail(e.target.value)} />
          </div>
          <button type="submit" className="btn btn-primary btn-lg" disabled={isSending}>{isSending ? 'Sending...' : 'Send link'}</button>
        </form>
      )}
      <p className="mt-4 mb-0"><Link to="/login">Back to login</Link></p>
    </AuthLayout>
  );
};

export default ForgotPasswordPage;
