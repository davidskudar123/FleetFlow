import axiosClient from '../../../api/axiosClient';

import type {
  FleetDashboard,
  ExpiringDocument,
} from '../types/dashboard.types';

export async function getFleetDashboard(
  signal?: AbortSignal
): Promise<FleetDashboard> {
  const response = await axiosClient.get<FleetDashboard>(
    '/fleet/dashboard',
    { signal }
  );

  return response.data;
}

export async function getExpiringDocuments(
  days: number = 30,
  includeExpired: boolean = true,
  signal?: AbortSignal
): Promise<ExpiringDocument[]> {
  const response = await axiosClient.get<ExpiringDocument[]>(
    '/vehicle-documents/expiring',
    {
      params: {
        days,
        includeExpired,
      },
      signal,
    }
  );

  return response.data;
}