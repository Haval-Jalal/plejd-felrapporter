import { useContext } from 'react';
import { AuthContext } from './AuthContext';
import type { AuthContextValue } from './AuthContext';

/** Åtkomst till inloggningstillståndet. Måste användas inom <AuthProvider>. */
export function useAuth(): AuthContextValue {
  const ctx = useContext(AuthContext);
  if (ctx === undefined) {
    throw new Error('useAuth måste användas inom en AuthProvider.');
  }
  return ctx;
}
