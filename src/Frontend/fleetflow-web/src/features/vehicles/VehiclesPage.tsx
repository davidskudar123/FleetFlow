import {
  Box,
  Typography,
  Alert,
} from '@mui/material';

export default function VehiclesPage() {
  return (
    <Box>
      <Typography variant="h4">
        Vehicles
      </Typography>

      <Typography
        color="text.secondary"
        sx={{ mt: 1, mb: 3 }}
      >
        Manage your fleet vehicles.
      </Typography>

      <Alert severity="info">
        Vehicle management is coming soon.
      </Alert>
    </Box>
  );
}