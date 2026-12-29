import {
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TableSortLabel,
  Typography,
} from '@mui/material';

import VehicleStatusChip from './VehicleStatusChip';

import {
  vehicleTypeLabels,
} from '../types/vehicle.types';

import type {
  Vehicle,
  VehicleSortField,
} from '../types/vehicle.types';


interface VehiclesTableProps {
  vehicles: Vehicle[];

  sortBy: VehicleSortField;

  descending: boolean;

  onSortChange: (field: VehicleSortField) => void;
}


const sortableColumns: {
  label: string;
  field: VehicleSortField;
}[] = [
  {
    label: 'Registration',
    field: 'registrationNumber',
  },
  {
    label: 'Brand',
    field: 'brand',
  },
  {
    label: 'Model',
    field: 'model',
  },
  {
    label: 'Year',
    field: 'productionYear',
  },
  {
    label: 'Mileage',
    field: 'mileage',
  },
];


export default function VehiclesTable({
  vehicles,
  sortBy,
  descending,
  onSortChange,
}: VehiclesTableProps) {

  return (
    <TableContainer>

      <Table sx={{ minWidth: 850 }}>

        <TableHead>
          <TableRow>

            {sortableColumns.map((column) => (
              <TableCell
                key={column.field}
                sortDirection={
                  sortBy === column.field
                    ? descending ? 'desc' : 'asc'
                    : false
                }
              >

                <TableSortLabel
                  active={sortBy === column.field}
                  direction={
                    sortBy === column.field && descending
                      ? 'desc'
                      : 'asc'
                  }
                  onClick={() =>
                    onSortChange(column.field)
                  }
                >
                  {column.label}
                </TableSortLabel>

              </TableCell>
            ))}

            <TableCell>Type</TableCell>

            <TableCell
              sortDirection={
                sortBy === 'status'
                  ? descending ? 'desc' : 'asc'
                  : false
              }
            >
              <TableSortLabel
                active={sortBy === 'status'}
                direction={
                  sortBy === 'status' && descending
                    ? 'desc'
                    : 'asc'
                }
                onClick={() => onSortChange('status')}
              >
                Status
              </TableSortLabel>
            </TableCell>

          </TableRow>
        </TableHead>


        <TableBody>

          {vehicles.map((vehicle) => (
            <TableRow key={vehicle.id} hover>

              <TableCell>
                <Typography
                  variant="body2"
                  sx={{ fontWeight: 600 }}
                >
                  {vehicle.registrationNumber}
                </Typography>
              </TableCell>

              <TableCell>
                {vehicle.brand}
              </TableCell>

              <TableCell>
                {vehicle.model}
              </TableCell>

              <TableCell>
                {vehicle.productionYear}
              </TableCell>

              <TableCell>
                {vehicle.mileage !== null
                  ? `${vehicle.mileage.toLocaleString('hr-HR')} km`
                  : '—'}
              </TableCell>

              <TableCell>
                {vehicleTypeLabels[vehicle.type] ?? 'Unknown'}
              </TableCell>

              <TableCell>
                <VehicleStatusChip
                  status={vehicle.status}
                />
              </TableCell>

            </TableRow>
          ))}


          {vehicles.length === 0 && (
            <TableRow>
              <TableCell
                colSpan={7}
                align="center"
                sx={{ py: 6 }}
              >
                <Typography color="text.secondary">
                  No vehicles found.
                </Typography>
              </TableCell>
            </TableRow>
          )}

        </TableBody>

      </Table>

    </TableContainer>
  );
}