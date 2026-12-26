import {
  Alert,
  Box,
  Button,
  CircularProgress,
  Stack,
  Typography,
} from '@mui/material';

import LocalShippingIcon
  from '@mui/icons-material/LocalShipping';

import CheckCircleIcon
  from '@mui/icons-material/CheckCircle';

import RouteIcon
  from '@mui/icons-material/Route';

import BuildIcon
  from '@mui/icons-material/Build';

import WarningIcon
  from '@mui/icons-material/Warning';

import EventBusyIcon
  from '@mui/icons-material/EventBusy';

import RefreshIcon
  from '@mui/icons-material/Refresh';

import StatCard
  from '../../components/common/StatCard';

import ExpiringDocumentsTable
  from './components/ExpiringDocumentsTable';

import FleetStatusCard
  from './components/FleetStatusCard';

import DocumentOverviewCard
  from './components/DocumentOverviewCard';

import {
  useFleetDashboard,
  useExpiringDocuments,
} from './hooks/useDashboard';

export default function DashboardPage() {
  const dashboardQuery = useFleetDashboard();

  const documentsQuery = useExpiringDocuments(
    30,
    true
  );

  const refreshDashboard = () => {
    void dashboardQuery.refetch();
    void documentsQuery.refetch();
  };

  if (
    dashboardQuery.isPending ||
    documentsQuery.isPending
  ) {
    return (
      <Box
        sx={{
          minHeight: '50vh',
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'center',
        }}
      >
        <CircularProgress />
      </Box>
    );
  }

  if (
    dashboardQuery.isError ||
    documentsQuery.isError
  ) {
    return (
      <Alert
        severity="error"
        action={
          <Button
            color="inherit"
            onClick={refreshDashboard}
          >
            Retry
          </Button>
        }
      >
        Unable to load dashboard data.
        Please check if the Fleet API is running.
      </Alert>
    );
  }

  const statistics = dashboardQuery.data;

  const documents = documentsQuery.data;

  return (
    <Stack spacing={3}>
      <Box
        sx={{
          display: 'flex',
          justifyContent: 'space-between',
          alignItems: 'center',
          flexWrap: 'wrap',
          gap: 2,
        }}
      >
        <Box>
          <Typography variant="h4">
            Dashboard
          </Typography>

          <Typography
            color="text.secondary"
            sx={{ mt: 0.5 }}
          >
            Overview of your fleet and document expirations.
          </Typography>
        </Box>

        <Button
          variant="outlined"
          startIcon={<RefreshIcon />}
          onClick={refreshDashboard}
          disabled={
            dashboardQuery.isFetching ||
            documentsQuery.isFetching
          }
        >
          Refresh
        </Button>
      </Box>

      <Box
        sx={{
          display: 'grid',

          gridTemplateColumns: {
            xs: '1fr',
            sm: 'repeat(2, 1fr)',
            lg: 'repeat(3, 1fr)',
          },

          gap: 2,
        }}
      >
        <StatCard
          title="Total vehicles"
          value={statistics.totalVehicles}
          icon={<LocalShippingIcon />}
        />

        <StatCard
          title="Available vehicles"
          value={statistics.availableVehicles}
          icon={<CheckCircleIcon />}
          color="#16835D"
        />

        <StatCard
          title="Vehicles in transport"
          value={statistics.vehiclesInTransport}
          icon={<RouteIcon />}
        />

        <StatCard
          title="Vehicles in maintenance"
          value={statistics.vehiclesInMaintenance}
          icon={<BuildIcon />}
          color="#D97706"
        />

        <StatCard
          title="Expired documents"
          value={statistics.expiredDocuments}
          icon={<EventBusyIcon />}
          color="#DC2626"
        />

        <StatCard
          title="Expiring within 30 days"
          value={statistics.expiringWithin30Days}
          icon={<WarningIcon />}
          color="#D97706"
        />
      </Box>

      <Box
        sx={{
          display: 'grid',

          gridTemplateColumns: {
            xs: '1fr',
            lg: '1fr 1fr',
          },

          gap: 2,
        }}
      >
        <FleetStatusCard
          statistics={statistics}
        />

        <DocumentOverviewCard
          statistics={statistics}
        />
      </Box>

      <ExpiringDocumentsTable
        documents={documents}
      />
    </Stack>
  );
}