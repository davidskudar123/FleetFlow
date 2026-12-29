import axiosClient from '../../../api/axiosClient';

import type {
  PagedResult,
} from '../../../types/pagination.types';

import type {
  Vehicle,
  VehicleQueryParameters,
} from '../types/vehicle.types';

import type {
  CreateVehicleDto,
  UpdateVehicleDto,
} from '../types/vehicle.types';

export async function getVehicles(
  parameters: VehicleQueryParameters,
  signal?: AbortSignal
): Promise<PagedResult<Vehicle>> {

  const response = await axiosClient
    .get<PagedResult<Vehicle>>(
      '/vehicles',
      {
        params: parameters,
        signal,
      }
    );

  return response.data;
}


export async function getVehicleById(
  id: string,
  signal?: AbortSignal
): Promise<Vehicle> {

  const response = await axiosClient.get<Vehicle>(
    `/vehicles/${id}`,
    { signal }
  );

  return response.data;
}
export async function createVehicle(
  vehicle: CreateVehicleDto
): Promise<Vehicle> {

  const response = await axiosClient.post<Vehicle>(
    '/vehicles',
    vehicle
  );

  return response.data;
}

export async function updateVehicle(
  id: string,
  vehicle: UpdateVehicleDto
): Promise<Vehicle> {

  const response = await axiosClient.put<Vehicle>(
    `/vehicles/${id}`,
    vehicle
  );

  return response.data;
}


export async function deleteVehicle(
  id: string
): Promise<void> {

  await axiosClient.delete(`/vehicles/${id}`);
}