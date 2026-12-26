import {
  Box,
  Card,
  CardContent,
  LinearProgress,
  Stack,
  Typography,
} from '@mui/material';

import type {
  FleetDashboard,
} from '../types/dashboard.types';

interface FleetStatusCardProps {
  statistics: FleetDashboard;
}

export default function FleetStatusCard({
  statistics,
}: FleetStatusCardProps) {
  const statuses = [
    {
      label: 'Available',
      count: statistics.availableVehicles,
      color: '#16835D',
    },
    {
      label: 'In transport',
      count: statistics.vehiclesInTransport,
      color: '#2563EB',
    },
    {
      label: 'In maintenance',
      count: statistics.vehiclesInMaintenance,
      color: '#D97706',
    },
    {
      label: 'Inactive',
      count: statistics.inactiveVehicles,
      color: '#64748B',
    },
  ];

  return (
    <Card sx={{ height: '100%' }}>
      <CardContent>
        <Typography variant="h6" sx={{ mb: 3 }}>
          Fleet status
        </Typography>

        <Stack spacing={2.5}>
          {statuses.map((status) => {
            const percentage =
              statistics.totalVehicles > 0
                ? (status.count /
                    statistics.totalVehicles) * 100
                : 0;

            return (
              <Box key={status.label}>
                <Box
                  sx={{
                    display: 'flex',
                    justifyContent: 'space-between',
                    mb: 1,
                  }}
                >
                  <Typography variant="body2">
                    {status.label}
                  </Typography>

                  <Typography
                    variant="body2"
                    sx={{ fontWeight: 600 }}
                  >
                    {status.count}
                  </Typography>
                </Box>

                <LinearProgress
                  variant="determinate"
                  value={percentage}
                  sx={{
                    height: 8,
                    borderRadius: 5,
                    backgroundColor: '#E2E8F0',

                    '& .MuiLinearProgress-bar': {
                      backgroundColor: status.color,
                      borderRadius: 5,
                    },
                  }}
                />
              </Box>
            );
          })}
        </Stack>
      </CardContent>
    </Card>
  );
}