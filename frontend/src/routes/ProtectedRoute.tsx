// Skyddar vyer: kräver inloggning och (valfritt) en av angivna roller.
// Dataåtkomsten styrs av API:t utifrån token – det här är bara UI-navigering.

import { Navigate } from 'react-router-dom';
import type { ReactNode } from 'react';
import { useAuth } from '../auth/useAuth';
import type { Roll } from '../api/types';
import { startvagForRoll } from './startvag';

interface ProtectedRouteProps {
  roller?: Roll[];
  children: ReactNode;
}

export function ProtectedRoute({ roller, children }: ProtectedRouteProps) {
  const { anvandare, inloggad, laddar } = useAuth();

  if (laddar) {
    return <p className="status">Laddar…</p>;
  }

  if (!inloggad || anvandare === null) {
    return <Navigate to="/login" replace />;
  }

  // Fel roll → skicka till den egna startvyn i stället för en vy man inte får se.
  if (roller && !roller.includes(anvandare.roll)) {
    return <Navigate to={startvagForRoll(anvandare.roll)} replace />;
  }

  return <>{children}</>;
}
