import { useState } from 'react';

import {
  Alert,
  Box,
  Button,
  CircularProgress,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
} from '@mui/material';

import { useForm } from 'react-hook-form';

import { zodResolver } from '@hookform/resolvers/zod';

import VehicleForm from './VehicleForm';

import { vehicleSchema } from '../schemas/vehicle.schema';

import type {
  VehicleFormValues,
} from '../schemas/vehicle.schema';

import {
  VehicleStatus,
  VehicleType,
} from '../types/vehicle.types';

import type {
  Vehicle,
  CreateVehicleDto,
  UpdateVehicleDto,
} from '../types/vehicle.types';

import {
  useCreateVehicle,
  useUpdateVehicle,
} from '../hooks/useVehicleMutations';

import {
  getApiErrorMessage,
} from '../../../api/apiErrors';


interface VehicleFormDialogProps {
  vehicle: Vehicle | null;
  onClose: () => void;
  onSuccess: (message: string) => void;
}


function getDefaultValues(
  vehicle: Vehicle | null
): VehicleFormValues {

  if (vehicle) {
    return {
      registrationNumber: vehicle.registrationNumber,
      vin: vehicle.vin,
      brand: vehicle.brand,
      model: vehicle.model,
      productionYear: vehicle.productionYear,
      mileage: vehicle.mileage,
      type: vehicle.type,
      status: vehicle.status,
      notes: vehicle.notes ?? '',
    };
  }

  return {
    registrationNumber: '',
    vin: '',
    brand: '',
    model: '',
    productionYear: new Date().getFullYear(),
    mileage: null,
    type: VehicleType.Truck,
    status: VehicleStatus.Available,
    notes: '',
  };
}


export default function VehicleFormDialog({
  vehicle,
  onClose,
  onSuccess,
}: VehicleFormDialogProps) {

  const isEdit = vehicle !== null;

  const [apiError, setApiError] =
    useState<string | null>(null);


  const createMutation = useCreateVehicle();

  const updateMutation = useUpdateVehicle();


  const {
    control,
    handleSubmit,
    formState: {
      isSubmitting,
    },
  } = useForm<VehicleFormValues>({

    resolver: zodResolver(vehicleSchema),

    defaultValues: getDefaultValues(vehicle),

    mode: 'onSubmit',
  });


  const isBusy =
    isSubmitting ||
    createMutation.isPending ||
    updateMutation.isPending;


  async function handleSave(
    values: VehicleFormValues
  ) {

    setApiError(null);

    const data: CreateVehicleDto = {

      registrationNumber:
        values.registrationNumber.trim().toUpperCase(),

      vin: values.vin.trim().toUpperCase(),

      brand: values.brand.trim(),

      model: values.model.trim(),

      productionYear: values.productionYear,

      mileage: values.mileage,

      type: values.type,

      notes: values.notes.trim() || null,
    };


    try {

      if (vehicle) {

        const updateData: UpdateVehicleDto = {
          ...data,
          status: values.status,
        };

        await updateMutation.mutateAsync({
          id: vehicle.id,
          data: updateData,
        });

        onSuccess('Vehicle updated successfully.');

      } else {

        await createMutation.mutateAsync(data);

        onSuccess('Vehicle created successfully.');
      }

      onClose();

    } catch (error) {

      setApiError(getApiErrorMessage(error));
    }
  }


  function handleClose() {

    if (!isBusy) {
      onClose();
    }
  }


  return (

   <Dialog
  open
  onClose={handleClose}
  fullWidth
  maxWidth="md"
  aria-labelledby="vehicle-form-title"
>

      <DialogTitle id="vehicle-form-title">
        {isEdit ? 'Edit vehicle' : 'Add vehicle'}
      </DialogTitle>


      <Box
        component="form"
        noValidate
        onSubmit={handleSubmit(handleSave)}
      >

        <DialogContent dividers>

          {apiError && (
            <Alert severity="error" sx={{ mb: 2 }}>
              {apiError}
            </Alert>
          )}

          <VehicleForm
            control={control}
            isEdit={isEdit}
            disabled={isBusy}
          />

        </DialogContent>


        <DialogActions sx={{ px: 3, py: 2 }}>

          <Button
            onClick={handleClose}
            disabled={isBusy}
          >
            Cancel
          </Button>


          <Button
            type="submit"
            variant="contained"
            disabled={isBusy}
            startIcon={
              isBusy
                ? <CircularProgress size={18} color="inherit" />
                : undefined
            }
          >
            {isBusy ? 'Saving...' : 'Save vehicle'}
          </Button>

        </DialogActions>

      </Box>

    </Dialog>
  );
}