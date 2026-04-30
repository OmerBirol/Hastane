import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider } from './context/AuthContext';
import Layout from './components/Layout';
import ProtectedRoute from './components/ProtectedRoute';
import Login from './pages/Login';
import Dashboard from './pages/Dashboard';
import Patients from './pages/Patients';
import Appointments from './pages/Appointments';
import Doctors from './pages/Doctors';
import Users from './pages/Users';
import AuditLogs from './pages/AuditLogs';
import Lab from './pages/Lab';
import Prescriptions from './pages/Prescriptions';
import Placeholder from './pages/Placeholder';

function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <Routes>
          <Route path="/login" element={<Login />} />
          <Route
            path="/"
            element={
              <ProtectedRoute>
                <Layout />
              </ProtectedRoute>
            }
          >
            <Route index element={<Dashboard />} />
            <Route path="patients" element={<ProtectedRoute roles={['Admin', 'Doctor', 'Secretary', 'Veznedar']}><Patients /></ProtectedRoute>} />
            <Route path="appointments" element={<ProtectedRoute roles={['Admin', 'Doctor', 'Secretary', 'Veznedar']}><Appointments /></ProtectedRoute>} />
            <Route path="examination" element={<ProtectedRoute roles={['Doctor']}><Placeholder title="Muayene Notu" /></ProtectedRoute>} />
            <Route path="prescriptions" element={<ProtectedRoute roles={['Doctor']}><Prescriptions /></ProtectedRoute>} />
            <Route path="lab" element={<ProtectedRoute roles={['Admin', 'Doctor', 'Secretary', 'LabPersonnel']}><Lab /></ProtectedRoute>} />
            <Route path="doctors" element={<ProtectedRoute roles={['Admin']}><Doctors /></ProtectedRoute>} />
            <Route path="users" element={<ProtectedRoute roles={['Admin']}><Users /></ProtectedRoute>} />
            <Route path="audit" element={<ProtectedRoute roles={['Admin']}><AuditLogs /></ProtectedRoute>} />
            <Route path="statistics" element={<ProtectedRoute roles={['Admin']}><Placeholder title="İstatistikler" /></ProtectedRoute>} />
          </Route>
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </AuthProvider>
    </BrowserRouter>
  );
}

export default App;
