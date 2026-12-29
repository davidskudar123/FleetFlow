import { useState } from 'react';

import {
  Alert,
  Button,
  CircularProgress,
  Dialog,
  DialogActions,
  DialogContent,
  DialogContentText,
  DialogTitle,
} from '@mui/material';

import type {
  Vehicle,
} from '../types/vehicle.types';

import {
  useDeleteVehicle,
} from '../hooks/useVehicleMutations';

import {
  getApiErrorMessage,
} from '../../../api/apiErrors';


interface DeleteVehicleDialogProps {

  vehicle: Vehicle;

  onClose: () => void;

  onSuccess: (message: string) => void;
}


export default function DeleteVehicleDialog({
  vehicle,
  onClose,
  onSuccess,
}: DeleteVehicleDialogProps) {

  const deleteMutation = useDeleteVehicle();

  const [apiError, setApiError] =
    useState<string | null>(null);


  async function handleDelete() {

    setApiError(null);

    try {

      await deleteMutation.mutateAsync(vehicle.id);

      onSuccess('Vehicle deleted successfully.');

      onClose();

    } catch (error) {

      setApiError(getApiErrorMessage(error));
    }
  }


  function handleClose() {

    if (!deleteMutation.isPending) {
      onClose();
    }
  }


  return (

    <Dialog
  open
  onClose={handleClose}
  fullWidth
  maxWidth="xs"
  aria-labelledby="delete-vehicle-title"
>

      <DialogTitle id="delete-vehicle-title">
        Delete vehicle?
      </DialogTitle>


      <DialogContent>

        {apiError && (
          <Alert severity="error" sx={{ mb: 2 }}>
            {apiError}
          </Alert>
        )}

        <DialogContentText>

          Are you sure you want to delete{' '}

          <strong>
            {vehicle.registrationNumber}
          </strong>

          {' '}({vehicle.brand} {vehicle.model})?

        </DialogContentText>


        <Alert severity="warning" sx={{ mt: 2 }}>
          Associated vehicle documents will also be
          deleted. This action cannot be undone.
        </Alert>

      </DialogContent>


      <DialogActions>

        <Button
          onClick={handleClose}
          disabled={deleteMutation.isPending}
        >
          Cancel
        </Button>


        <Button
          color="error"
          variant="contained"
          onClick={handleDelete}
          disabled={deleteMutation.isPending}
          startIcon={
            deleteMutation.isPending
              ? <CircularProgress size={18} color="inherit" />
              : undefined
          }
        >
          {deleteMutation.isPending
            ? 'Deleting...'
            : 'Delete vehicle'}
        </Button>

      </DialogActions>

    </Dialog>
  );
}