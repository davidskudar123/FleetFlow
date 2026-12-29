import {
  IconButton,
  Stack,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TableSortLabel,
  Tooltip,
  Typography,
} from '@mui/material';

import EditIcon from '@mui/icons-material/Edit';

import DeleteIcon from '@mui/icons-material/Delete';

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

  onEdit: (vehicle: Vehicle) => void;

  onDelete: (vehicle: Vehicle) => void;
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
  onEdit,
  onDelete,
}: VehiclesTableProps) {

  return (

    <TableContainer>

      <Table sx={{ minWidth: 950 }}>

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


            <TableCell align="right">
              Actions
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


              <TableCell align="right">

                <Stack
                  direction="row"
                  spacing={1}
                  sx={{ justifyContent: 'flex-end' }}
                >

                  <Tooltip title="Edit vehicle">

                    <IconButton
                      color="primary"
                      size="small"
                      aria-label={`Edit ${vehicle.registrationNumber}`}
                      onClick={() => onEdit(vehicle)}
                    >

                      <EditIcon fontSize="small" />

                    </IconButton>

                  </Tooltip>


                  <Tooltip title="Delete vehicle">

                    <IconButton
                      color="error"
                      size="small"
                      aria-label={`Delete ${vehicle.registrationNumber}`}
                      onClick={() => onDelete(vehicle)}
                    >

                    <DeleteIcon fontSize="small" />
                    </IconButton>

                  </Tooltip>

                </Stack>

              </TableCell>

            </TableRow>

          ))}


          {vehicles.length === 0 && (

            <TableRow>

              <TableCell
                colSpan={8}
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