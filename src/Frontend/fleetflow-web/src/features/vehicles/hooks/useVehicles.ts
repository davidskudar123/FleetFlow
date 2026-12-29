import { useQuery } from '@tanstack/react-query';

import {
  getVehicles,
  getVehicleById,
} from '../api/vehiclesApi';

import type {
  VehicleQueryParameters,
} from '../types/vehicle.types';


export function useVehicles(
  parameters: VehicleQueryParameters
) {
  return useQuery({
    queryKey: ['vehicles', parameters],

    queryFn: ({ signal }) =>
      getVehicles(parameters, signal),
  });
}


export function useVehicleById(id: string) {
  return useQuery({
    queryKey: ['vehicles', 'detail', id],

    queryFn: ({ signal }) =>
      getVehicleById(id, signal),

    enabled: Boolean(id),
  });
}