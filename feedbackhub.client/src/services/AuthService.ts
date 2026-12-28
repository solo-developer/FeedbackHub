import api from '../utils/HttpMiddleware';

export const handleLogout = (navigate: (path: string) => void) => {
  const RefreshToken = localStorage.getItem('refresh_token');
  // Ends the session on the server too. Not waited for: this browser forgets it either way.
  if (RefreshToken) api.post('/account/logout', { RefreshToken }).catch(() => undefined);
  localStorage.clear();
  navigate('/login');
};
