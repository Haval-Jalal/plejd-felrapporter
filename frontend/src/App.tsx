// Ruttning. Inloggade vyer ligger bakom ProtectedRoute med rätt roll och delar Layout.

import { Navigate, Route, Routes } from 'react-router-dom';
import { useAuth } from './auth/useAuth';
import { startvagForRoll } from './routes/startvag';
import { ProtectedRoute } from './routes/ProtectedRoute';
import { Layout } from './components/Layout';
import { LoginPage } from './pages/LoginPage';
import { RapportListaPage } from './pages/elektriker/RapportListaPage';
import { RegistreraInstallationPage } from './pages/elektriker/RegistreraInstallationPage';
import { RapporteraFelPage } from './pages/elektriker/RapporteraFelPage';
import { RapportDetaljPage } from './pages/elektriker/RapportDetaljPage';
import { SupportKoPage } from './pages/support/SupportKoPage';
import { SupportArendePage } from './pages/support/SupportArendePage';
import { KvalitetStatistikPage } from './pages/kvalitet/KvalitetStatistikPage';

export function App() {
  const { anvandare, laddar } = useAuth();

  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />

      <Route
        path="/elektriker"
        element={
          <ProtectedRoute roller={['Elektriker']}>
            <Layout>
              <RapportListaPage />
            </Layout>
          </ProtectedRoute>
        }
      />

      <Route
        path="/elektriker/installationer/ny"
        element={
          <ProtectedRoute roller={['Elektriker']}>
            <Layout>
              <RegistreraInstallationPage />
            </Layout>
          </ProtectedRoute>
        }
      />

      <Route
        path="/elektriker/rapporter/ny"
        element={
          <ProtectedRoute roller={['Elektriker']}>
            <Layout>
              <RapporteraFelPage />
            </Layout>
          </ProtectedRoute>
        }
      />

      <Route
        path="/elektriker/rapporter/:id"
        element={
          <ProtectedRoute roller={['Elektriker']}>
            <Layout>
              <RapportDetaljPage />
            </Layout>
          </ProtectedRoute>
        }
      />

      <Route
        path="/support"
        element={
          <ProtectedRoute roller={['Support']}>
            <Layout>
              <SupportKoPage />
            </Layout>
          </ProtectedRoute>
        }
      />

      <Route
        path="/support/arenden/:id"
        element={
          <ProtectedRoute roller={['Support']}>
            <Layout>
              <SupportArendePage />
            </Layout>
          </ProtectedRoute>
        }
      />

      <Route
        path="/kvalitet"
        element={
          <ProtectedRoute roller={['Kvalitet']}>
            <Layout>
              <KvalitetStatistikPage />
            </Layout>
          </ProtectedRoute>
        }
      />

      {/* "/" → rätt startvy för inloggad roll, annars login. */}
      <Route
        path="*"
        element={
          laddar ? (
            <p className="status">Laddar…</p>
          ) : anvandare ? (
            <Navigate to={startvagForRoll(anvandare.roll)} replace />
          ) : (
            <Navigate to="/login" replace />
          )
        }
      />
    </Routes>
  );
}
