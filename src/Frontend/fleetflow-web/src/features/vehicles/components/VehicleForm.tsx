import {
  Box,
  TextField,
  MenuItem,
} from '@mui/material';

import { Controller } from 'react-hook-form';

import type {
  Control,
} from 'react-hook-form';

import {
  VehicleType,
  VehicleStatus,
  vehicleTypeLabels,
  vehicleStatusLabels,
} from '../types/vehicle.types';

import type {
  VehicleFormValues,
} from '../schemas/vehicle.schema';


interface VehicleFormProps {
  control: Control<VehicleFormValues>;

  isEdit: boolean;

  disabled: boolean;
}


export default function VehicleForm({
  control,
  isEdit,
  disabled,
}: VehicleFormProps) {

  return (

    <Box
      sx={{
        display: 'grid',

        gridTemplateColumns: {
          xs: '1fr',
          sm: 'repeat(2, 1fr)',
        },

        gap: 2,
        pt: 1,
      }}
    >

      {/* Registration number */}

      <Controller
        name="registrationNumber"
        control={control}
        render={({ field, fieldState }) => (
          <TextField
            {...field}
            inputRef={field.ref}
            label="Registration number"
            required
            fullWidth
            disabled={disabled}
            error={Boolean(fieldState.error)}
            helperText={fieldState.error?.message}
          />
        )}
      />


      {/* VIN */}

      <Controller
        name="vin"
        control={control}
        render={({ field, fieldState }) => (
          <TextField
            {...field}
            inputRef={field.ref}
            label="VIN"
            required
            fullWidth
            disabled={disabled}
            onChange={(event) =>
              field.onChange(
                event.target.value.toUpperCase()
              )
            }
            error={Boolean(fieldState.error)}
            helperText={fieldState.error?.message}
          />
        )}
      />


      {/* Brand */}

      <Controller
        name="brand"
        control={control}
        render={({ field, fieldState }) => (
          <TextField
            {...field}
            inputRef={field.ref}
            label="Brand"
            required
            fullWidth
            disabled={disabled}
            error={Boolean(fieldState.error)}
            helperText={fieldState.error?.message}
          />
        )}
      />


      {/* Model */}

      <Controller
        name="model"
        control={control}
        render={({ field, fieldState }) => (
          <TextField
            {...field}
            inputRef={field.ref}
            label="Model"
            required
            fullWidth
            disabled={disabled}
            error={Boolean(fieldState.error)}
            helperText={fieldState.error?.message}
          />
        )}
      />


      {/* Production year */}

      <Controller
        name="productionYear"
        control={control}
        render={({ field, fieldState }) => (
          <TextField
            {...field}
            inputRef={field.ref}
            label="Production year"
            type="number"
            required
            fullWidth
            disabled={disabled}
            value={Number.isNaN(field.value) ? '' : field.value}
            onChange={(event) =>
              field.onChange(
                event.target.value === ''
                  ? NaN
                  : Number(event.target.value)
              )
            }
            error={Boolean(fieldState.error)}
            helperText={fieldState.error?.message}
          />
        )}
      />


      {/* Mileage */}

      <Controller
        name="mileage"
        control={control}
        render={({ field, fieldState }) => (
          <TextField
            {...field}
            inputRef={field.ref}
            label="Mileage (km)"
            type="number"
            fullWidth
            disabled={disabled}
            value={field.value ?? ''}
            onChange={(event) =>
              field.onChange(
                event.target.value === ''
                  ? null
                  : Number(event.target.value)
              )
            }
            error={Boolean(fieldState.error)}
            helperText={fieldState.error?.message}
          />
        )}
      />


      {/* Vehicle type */}

      <Controller
        name="type"
        control={control}
        render={({ field, fieldState }) => (
          <TextField
            {...field}
            inputRef={field.ref}
            select
            label="Vehicle type"
            required
            fullWidth
            disabled={disabled}
            onChange={(event) =>
              field.onChange(
                Number(event.target.value)
              )
            }
            error={Boolean(fieldState.error)}
            helperText={fieldState.error?.message}
          >

            {Object.values(VehicleType).map((value) => (
              <MenuItem key={value} value={value}>
                {vehicleTypeLabels[value]}
              </MenuItem>
            ))}

          </TextField>
        )}
      />


      {/* Status – edit mode only */}

      {isEdit && (

        <Controller
          name="status"
          control={control}
          render={({ field, fieldState }) => (
            <TextField
              {...field}
              inputRef={field.ref}
              select
              label="Status"
              required
              fullWidth
              disabled={disabled}
              onChange={(event) =>
                field.onChange(
                  Number(event.target.value)
                )
              }
              error={Boolean(fieldState.error)}
              helperText={fieldState.error?.message}
            >

              {Object.values(VehicleStatus).map((value) => (
                <MenuItem key={value} value={value}>
                  {vehicleStatusLabels[value]}
                </MenuItem>
              ))}

            </TextField>
          )}
        />

      )}


      {/* Notes */}

      <Box sx={{ gridColumn: '1 / -1' }}>

        <Controller
          name="notes"
          control={control}
          render={({ field, fieldState }) => (
            <TextField
              {...field}
              inputRef={field.ref}
              label="Notes"
              multiline
              rows={4}
              fullWidth
              disabled={disabled}
              error={Boolean(fieldState.error)}
              helperText={fieldState.error?.message}
            />
          )}
        />

      </Box>

    </Box>
  );
}