import {
  Box,
  Typography,
  Alert,
} from '@mui/material';

export default function DashboardPage() {
  return (
    <Box>
      <Typography variant="h4">
        Dashboard
      </Typography>

      <Typography
        color="text.secondary"
        sx={{ mt: 1, mb: 3 }}
      >
        Overview of your fleet and document expirations.
      </Typography>

      <Alert severity="info">
        Welcome to FleetFlow.
        Dashboard data will be connected to the Fleet API.
      </Alert>
    </Box>
  );
}