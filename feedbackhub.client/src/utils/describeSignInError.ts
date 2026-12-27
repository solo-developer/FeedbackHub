import { isAxiosError } from 'axios';

/** The server limits how often someone may try to sign in or reset a password. */
export const describeSignInError = (error: unknown, otherwise: string) =>
  isAxiosError(error) && error.response?.status === 429 ? 'Too many attempts. Please wait a minute and try again.' : otherwise;
