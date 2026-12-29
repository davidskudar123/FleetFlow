import { Chip } from '@mui/material';

import {
  VehicleStatus,
  vehicleStatusLabels,
} from '../types/vehicle.types';


interface VehicleStatusChipProps {
  status: VehicleStatus;
}


function getStatusColor(
  status: VehicleStatus
): 'success' | 'primary' | 'warning' | 'default' {

  switch (status) {

    case VehicleStatus.Available:
      return 'success';

    case VehicleStatus.InTransport:
      return 'primary';

    case VehicleStatus.InService:
      return 'warning';

    default:
      return 'default';
  }
}


export default function VehicleStatusChip({
  status,
}: VehicleStatusChipProps) {

  return (
    <Chip
      size="small"
      color={getStatusColor(status)}
      label={vehicleStatusLabels[status] ?? 'Unknown'}
    />
  );
}