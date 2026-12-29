import {
  Box,
  Button,
  MenuItem,
  TextField,
} from '@mui/material';

import {
  VehicleStatus,
  VehicleType,
  vehicleStatusLabels,
  vehicleTypeLabels,
} from '../types/vehicle.types';


interface VehicleFiltersProps {
  search: string;

  type: VehicleType | '';

  status: VehicleStatus | '';

  onSearchChange: (value: string) => void;

  onTypeChange: (value: VehicleType | '') => void;

  onStatusChange: (value: VehicleStatus | '') => void;

  onReset: () => void;
}


export default function VehicleFilters({
  search,
  type,
  status,
  onSearchChange,
  onTypeChange,
  onStatusChange,
  onReset,
}: VehicleFiltersProps) {

  return (
    <Box
      sx={{
        display: 'flex',
        flexWrap: 'wrap',
        alignItems: 'center',
        gap: 2,
        mb: 3,
      }}
    >

      <TextField
        label="Search vehicles"
        placeholder="Registration, brand, model..."
        value={search}
        size="small"
        onChange={(event) =>
          onSearchChange(event.target.value)
        }
        sx={{
          flexGrow: 1,
          minWidth: 220,
        }}
      />


      <TextField
        select
        label="Vehicle type"
        value={type}
        size="small"
        onChange={(event) => {
          const value = event.target.value;

          onTypeChange(
            value === ''
              ? ''
              : Number(value) as VehicleType
          );
        }}
        sx={{ minWidth: 170 }}
      >

        <MenuItem value="">
          All types
        </MenuItem>

        {Object.values(VehicleType).map((value) => (
          <MenuItem key={value} value={value}>
            {vehicleTypeLabels[value]}
          </MenuItem>
        ))}

      </TextField>


      <TextField
        select
        label="Status"
        value={status}
        size="small"
        onChange={(event) => {
          const value = event.target.value;

          onStatusChange(
            value === ''
              ? ''
              : Number(value) as VehicleStatus
          );
        }}
        sx={{ minWidth: 170 }}
      >

        <MenuItem value="">
          All statuses
        </MenuItem>

        {Object.values(VehicleStatus).map((value) => (
          <MenuItem key={value} value={value}>
            {vehicleStatusLabels[value]}
          </MenuItem>
        ))}

      </TextField>


      <Button
        variant="outlined"
        color="secondary"
        onClick={onReset}
        disabled={
          search === '' &&
          type === '' &&
          status === ''
        }
      >
        Reset filters
      </Button>

    </Box>
  );
}