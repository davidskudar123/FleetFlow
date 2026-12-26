import {
  Box,
  Card,
  CardContent,
  Stack,
  Typography,
} from '@mui/material';

import type {
  FleetDashboard,
} from '../types/dashboard.types';

interface DocumentOverviewCardProps {
  statistics: FleetDashboard;
}

export default function DocumentOverviewCard({
  statistics,
}: DocumentOverviewCardProps) {
  const items = [
    {
      label: 'Total documents',
      value: statistics.totalDocuments,
      color: '#172B4D',
    },
    {
      label: 'Expired documents',
      value: statistics.expiredDocuments,
      color: '#DC2626',
    },
    {
      label: 'Expiring within 7 days',
      value: statistics.expiringWithin7Days,
      color: '#DC2626',
    },
    {
      label: 'Expiring within 15 days',
      value: statistics.expiringWithin15Days,
      color: '#EA580C',
    },
    {
      label: 'Expiring within 30 days',
      value: statistics.expiringWithin30Days,
      color: '#D97706',
    },
  ];

  return (
    <Card sx={{ height: '100%' }}>
      <CardContent>
        <Typography variant="h6" sx={{ mb: 3 }}>
          Document overview
        </Typography>

        <Stack spacing={2.5}>
          {items.map((item) => (
            <Box
              key={item.label}
              sx={{
                display: 'flex',
                justifyContent: 'space-between',
                alignItems: 'center',
              }}
            >
              <Typography
                variant="body2"
                color="text.secondary"
              >
                {item.label}
              </Typography>

              <Typography
                sx={{
                  fontWeight: 700,
                  color: item.color,
                }}
              >
                {item.value}
              </Typography>
            </Box>
          ))}
        </Stack>
      </CardContent>
    </Card>
  );
}