import { useQuery } from '@tanstack/react-query';

import {
  getFleetDashboard,
  getExpiringDocuments,
} from '../api/dashboardApi';

export function useFleetDashboard() {
  return useQuery({
    queryKey: ['fleet-dashboard'],

    queryFn: ({ signal }) =>
      getFleetDashboard(signal),
  });
}

export function useExpiringDocuments(
  days: number = 30,
  includeExpired: boolean = true
) {
  return useQuery({
    queryKey: [
      'expiring-documents',
      days,
      includeExpired,
    ],

    queryFn: ({ signal }) =>
      getExpiringDocuments(
        days,
        includeExpired,
        signal
      ),
  });
}