import React, { useState } from 'react';
import { Link, useNavigate, useSearchParams } from 'react-router-dom';
import { AuthLayout } from '../components/Brand';
import { useToast } from '../contexts/ToastContext';
import { completePasswordResetAsync } from '../services/UserService';

/** Opened from the link in a password reset email. */
const ResetPasswordPage: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const [params] = useSearchParams();
  const [password, setPassword] = useState('');
  const [confirmation, setConfirmation] = useState('');
  const [error, setError] = useState('');
  const [isSaving, setIsSaving] = useState(false);

  const save = async (e: React.FormEvent) => {
    e.preventDefault();
    if (password !== confirmation) return setError('The two passwords are not the same.');
    setIsSaving(true);
    setError('');
    const response = await completePasswordResetAsync({ Email: params.get('email') ?? '', Token: params.get('token') ?? '', NewPassword: password, ConfirmPassword: confirmation });
    setIsSaving(false);
    if (!response.Success) return setError(response.Message);
    // Someone may still be signed in here with the old password.
    localStorage.removeItem('access_token');
    localStorage.removeItem('refresh_token');
    showToast('Your password has been changed. You can log in now.', 'success');
    navigate('/login', { replace: true });
  };

  return (
    <AuthLayout>
      <h2>Choose a new password</h2>
      <form onSubmit={save} className="d-grid gap-3">
        {error && <div className="alert alert-danger m-0" role="alert">{error}</div>}
        <input type="email" autoComplete="username" value={params.get('email') ?? ''} readOnly hidden />
        <div>
          <label className="form-label" htmlFor="new-password">New password</label>
          <input id="new-password" type="password" autoComplete="new-password" required className="form-control form-control-lg" aria-describedby="password-rules" value={password} onChange={e => setPassword(e.target.value)} />
          <div className="form-text" id="password-rules">At least 6 characters, with an uppercase letter, a lowercase letter, a number and a symbol.</div>
        </div>
        <div>
          <label className="form-label" htmlFor="confirm-password">Confirm new password</label>
          <input id="confirm-password" type="password" autoComplete="new-password" required className="form-control form-control-lg" value={confirmation} onChange={e => setConfirmation(e.target.value)} />
        </div>
        <button type="submit" className="btn btn-primary btn-lg" disabled={isSaving}>{isSaving ? 'Saving...' : 'Change password'}</button>
      </form>
      <p className="mt-4 mb-0"><Link to="/forgot-password">Send a new link</Link></p>
    </AuthLayout>
  );
};

export default ResetPasswordPage;
