import {
  Routes,
  Route,
  Navigate,
} from 'react-router';

import {
  Box,
  Typography,
  Alert,
} from '@mui/material';

import MainLayout from '../layouts/MainLayout';

import DashboardPage
  from '../features/dashboard/DashboardPage';

import VehiclesPage
  from '../features/vehicles/VehiclesPage';

function PlaceholderPage({ title }: { title: string }) {
  return (
    <Box>
      <Typography variant="h4" sx={{ mb: 3 }}>
        {title}
      </Typography>

      <Alert severity="info">
        This feature is coming soon.
      </Alert>
    </Box>
  );
}

export default function AppRoutes() {
  return (
    <Routes>
      <Route element={<MainLayout />}>
        <Route
          index
          element={<Navigate to="/dashboard" replace />}
        />

        <Route
          path="dashboard"
          element={<DashboardPage />}
        />

        <Route
          path="vehicles"
          element={<VehiclesPage />}
        />

        <Route
          path="drivers"
          element={<PlaceholderPage title="Drivers" />}
        />

        <Route
          path="transports"
          element={<PlaceholderPage title="Transports" />}
        />

        <Route
          path="documents"
          element={<PlaceholderPage title="Documents" />}
        />

        <Route
          path="settings"
          element={<PlaceholderPage title="Settings" />}
        />

        <Route
          path="*"
          element={<PlaceholderPage title="Page not found" />}
        />
      </Route>
    </Routes>
  );
}