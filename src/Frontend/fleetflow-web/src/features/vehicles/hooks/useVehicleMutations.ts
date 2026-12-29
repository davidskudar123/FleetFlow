import {
  useMutation,
  useQueryClient,
} from '@tanstack/react-query';

import {
  createVehicle,
  updateVehicle,
  deleteVehicle,
} from '../api/vehiclesApi';

import type {
  UpdateVehicleDto,
} from '../types/vehicle.types';


export function useCreateVehicle() {

  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: createVehicle,

    onSuccess: async () => {

      await Promise.all([
        queryClient.invalidateQueries({
          queryKey: ['vehicles'],
        }),

        queryClient.invalidateQueries({
          queryKey: ['fleet-dashboard'],
        }),
      ]);

    },
  });
}


export function useUpdateVehicle() {

  const queryClient = useQueryClient();

  return useMutation({

    mutationFn: ({
      id,
      data,
    }: {
      id: string;
      data: UpdateVehicleDto;
    }) => updateVehicle(id, data),

    onSuccess: async () => {

      await Promise.all([
        queryClient.invalidateQueries({
          queryKey: ['vehicles'],
        }),

        queryClient.invalidateQueries({
          queryKey: ['fleet-dashboard'],
        }),

        queryClient.invalidateQueries({
          queryKey: ['expiring-documents'],
        }),
      ]);

    },
  });
}


export function useDeleteVehicle() {

  const queryClient = useQueryClient();

  return useMutation({

    mutationFn: deleteVehicle,

    onSuccess: async () => {

      await Promise.all([
        queryClient.invalidateQueries({
          queryKey: ['vehicles'],
        }),

        queryClient.invalidateQueries({
          queryKey: ['fleet-dashboard'],
        }),

        queryClient.invalidateQueries({
          queryKey: ['expiring-documents'],
        }),
      ]);

    },
  });
}