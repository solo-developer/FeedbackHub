import React, { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import api from '../utils/HttpMiddleware';
import { describeSignInError } from '../utils/describeSignInError';
import { isSuccess, parseMessage, parseData } from '../utils/HttpResponseParser';
import { LoginResponseDto } from '../types/account/LoginResponseDto';
import { useAuth } from "../contexts/AuthContext";
import { jwtDecode } from 'jwt-decode';
import { AuthLayout } from '../components/Brand';

const HomeScreenPage: React.FC = () => {
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [isLoading, setIsLoading] = useState(false);

  const navigate = useNavigate();
  const { setAuthState } = useAuth();

  const handleLogin = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsLoading(true);
    setError('');

    try {
      const response = await api.post('/account/login', {
        username,
        password,
      });


      if (isSuccess(response)) {
        let obj = parseData<LoginResponseDto>(response);

        localStorage.setItem('access_token', obj.Token);
        localStorage.setItem('refresh_token', obj.RefreshToken);
        try {
          const decodedToken: any = jwtDecode(obj.Token);
          setAuthState(true, decodedToken.role);
        } catch (error) {
          console.error("Error decoding token:", error);
          setAuthState(false, null); // Handle error if decoding fails
        }
        navigate('/');
      }
      else {
        setError(parseMessage(response));
      }

    } catch (err) {
      // Handle error response
      setError(describeSignInError(err, 'Logging in failed. Please try again.'));
      console.error('Login error:', err);
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <AuthLayout>
      <h2>Log in</h2>
      {error && <div className="alert alert-danger" role="alert">{error}</div>}
      <form id="login-form" onSubmit={handleLogin} className="d-grid gap-3">
        <div>
          <label className="form-label" htmlFor="login-email">Email</label>
          <input id="login-email" type="email" autoComplete="username" required className="form-control form-control-lg" value={username} onChange={(e) => setUsername(e.target.value)} />
        </div>
        <div>
          <div className="d-flex justify-content-between">
            <label className="form-label" htmlFor="login-password">Password</label>
            <Link className="fh-forgot" to="/forgot-password">Forgot password?</Link>
          </div>
          <input id="login-password" type="password" autoComplete="current-password" required className="form-control form-control-lg" value={password} onChange={(e) => setPassword(e.target.value)} />
        </div>
        <button type="submit" className="btn btn-primary btn-lg" disabled={isLoading}>{isLoading ? 'Logging in...' : 'Log in'}</button>
      </form>
      <p className="mt-4 mb-0 text-secondary">New here? <Link to="/register">Request registration</Link></p>
    </AuthLayout>
  );
};

export default HomeScreenPage;
