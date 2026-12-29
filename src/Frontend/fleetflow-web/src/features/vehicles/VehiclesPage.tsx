import { useState } from 'react';

import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  CircularProgress,
  LinearProgress,
  Snackbar,
  Stack,
  TablePagination,
  Typography,
} from '@mui/material';

import RefreshIcon from '@mui/icons-material/Refresh';

import AddIcon from '@mui/icons-material/Add';

import { useDebounce } from '../../hooks/useDebounce';

import { useVehicles } from './hooks/useVehicles';

import VehicleFilters from './components/VehicleFilters';

import VehiclesTable from './components/VehiclesTable';

import VehicleFormDialog
  from './components/VehicleFormDialog';

import DeleteVehicleDialog
  from './components/DeleteVehicleDialog';

import type {
  Vehicle,
  VehicleType,
  VehicleStatus,
  VehicleSortField,
  VehicleQueryParameters,
} from './types/vehicle.types';


export default function VehiclesPage() {

  // Search and filters

  const [search, setSearch] = useState('');

  const [type, setType] =
    useState<VehicleType | ''>('');

  const [status, setStatus] =
    useState<VehicleStatus | ''>('');


  // Pagination

  const [page, setPage] = useState(0);

  const [pageSize, setPageSize] = useState(10);


  // Sorting

  const [sortBy, setSortBy] =
    useState<VehicleSortField>('registrationNumber');

  const [descending, setDescending] =
    useState(false);


  // Dialogs

  const [formOpen, setFormOpen] =
    useState(false);

  const [editingVehicle, setEditingVehicle] =
    useState<Vehicle | null>(null);

  const [deletingVehicle, setDeletingVehicle] =
    useState<Vehicle | null>(null);


  // Notifications

  const [successMessage, setSuccessMessage] =
    useState<string | null>(null);


  // Debounced search

  const debouncedSearch = useDebounce(search, 400);


  // Query parameters

  const parameters: VehicleQueryParameters = {

    search: debouncedSearch.trim() || undefined,

    type: type === '' ? undefined : type,

    status: status === '' ? undefined : status,

    page: page + 1,

    pageSize,

    sortBy,

    descending,
  };


  // Fetch vehicles

  const vehiclesQuery = useVehicles(parameters);

  const result = vehiclesQuery.data;


  // Pagination helpers

  const searchIsPending = search !== debouncedSearch;

  const lastPage = result
    ? Math.max(0, result.totalPages - 1)
    : 0;

  const pageOutOfRange =
    result !== undefined && page > lastPage;


  // Filter handlers

  function handleSearchChange(value: string) {

    setSearch(value);

    setPage(0);
  }


  function handleTypeChange(
    value: VehicleType | ''
  ) {

    setType(value);

    setPage(0);
  }


  function handleStatusChange(
    value: VehicleStatus | ''
  ) {

    setStatus(value);

    setPage(0);
  }


  function handleSortChange(
    field: VehicleSortField
  ) {

    if (sortBy === field) {

      setDescending(previous => !previous);

    } else {

      setSortBy(field);

      setDescending(false);
    }

    setPage(0);
  }


  function handleResetFilters() {

    setSearch('');

    setType('');

    setStatus('');

    setPage(0);

    setSortBy('registrationNumber');

    setDescending(false);
  }


  // Dialog handlers

  function handleAddVehicle() {

    setEditingVehicle(null);

    setFormOpen(true);
  }


  function handleEditVehicle(vehicle: Vehicle) {

    setEditingVehicle(vehicle);

    setFormOpen(true);
  }


  function handleDeleteVehicle(vehicle: Vehicle) {

    setDeletingVehicle(vehicle);
  }


  function handleCloseForm() {

    setFormOpen(false);

    setEditingVehicle(null);
  }


  function handleCloseDeleteDialog() {

    setDeletingVehicle(null);
  }


  function handleMutationSuccess(
    message: string
  ) {

    setSuccessMessage(message);
  }


  function handleDeleteSuccess(
    message: string
  ) {

    setSuccessMessage(message);

    setPage(0);
  }


  return (

    <Stack spacing={3}>

      {/* Page header */}

      <Box
        sx={{
          display: 'flex',
          justifyContent: 'space-between',
          alignItems: 'center',
          flexWrap: 'wrap',
          gap: 2,
        }}
      >

        <Box>

          <Typography variant="h4">
            Vehicles
          </Typography>

          <Typography
            color="text.secondary"
            sx={{ mt: 0.5 }}
          >
            Manage and monitor your fleet vehicles.
          </Typography>

        </Box>


        <Stack direction="row" spacing={2}>

          <Button
            variant="outlined"
            startIcon={<RefreshIcon />}
            onClick={() => {
              void vehiclesQuery.refetch();
            }}
            disabled={vehiclesQuery.isFetching}
          >
            Refresh
          </Button>


          <Button
            variant="contained"
            startIcon={<AddIcon />}
            onClick={handleAddVehicle}
          >
            Add vehicle
          </Button>

        </Stack>

      </Box>


      {/* Main vehicles card */}

      <Card>

        <CardContent>

          <VehicleFilters
            search={search}
            type={type}
            status={status}
            onSearchChange={handleSearchChange}
            onTypeChange={handleTypeChange}
            onStatusChange={handleStatusChange}
            onReset={handleResetFilters}
          />


          {/* Background fetching */}

          {vehiclesQuery.isFetching &&
            !vehiclesQuery.isPending && (

              <LinearProgress sx={{ mb: 2 }} />

            )}


          {/* Loading state */}

          {vehiclesQuery.isPending && (

            <Box
              sx={{
                display: 'flex',
                justifyContent: 'center',
                alignItems: 'center',
                minHeight: 240,
              }}
            >

              <CircularProgress />

            </Box>

          )}


          {/* Error state */}

          {vehiclesQuery.isError && (

            <Alert
              severity="error"
              action={
                <Button
                  color="inherit"
                  onClick={() => {
                    void vehiclesQuery.refetch();
                  }}
                >
                  Retry
                </Button>
              }
            >

              Unable to load vehicles.
              Please check if the Fleet API is running.

            </Alert>

          )}


          {/* Success state */}

          {!vehiclesQuery.isError && result && (

            <>

              <Typography
                variant="body2"
                color="text.secondary"
                sx={{ mb: 2 }}
              >

                {result.totalCount} vehicle(s) found

              </Typography>


              {pageOutOfRange ? (

                <Alert
                  severity="info"
                  action={
                    <Button
                      color="inherit"
                      onClick={() => setPage(0)}
                    >
                      First page
                    </Button>
                  }
                >

                  This page is no longer available.

                </Alert>

              ) : (

                <>

                  <VehiclesTable
                    vehicles={result.items}
                    sortBy={sortBy}
                    descending={descending}
                    onSortChange={handleSortChange}
                    onEdit={handleEditVehicle}
                    onDelete={handleDeleteVehicle}
                  />


                  <TablePagination
                    component="div"

                    count={result.totalCount}

                    page={page}

                    rowsPerPage={pageSize}

                    rowsPerPageOptions={[5, 10, 20, 50]}

                    disabled={
                      vehiclesQuery.isFetching ||
                      searchIsPending
                    }

                    onPageChange={(_, newPage) => {

                      setPage(newPage);
                    }}

                    onRowsPerPageChange={(event) => {

                      setPageSize(
                        Number(event.target.value)
                      );

                      setPage(0);
                    }}
                  />

                </>

              )}

            </>

          )}

        </CardContent>

      </Card>


      {/* Add / Edit dialog */}

      {formOpen && (

        <VehicleFormDialog
          key={editingVehicle?.id ?? 'new'}
          vehicle={editingVehicle}
          onClose={handleCloseForm}
          onSuccess={handleMutationSuccess}
        />

      )}


      {/* Delete dialog */}

      {deletingVehicle && (

        <DeleteVehicleDialog
          key={deletingVehicle.id}
          vehicle={deletingVehicle}
          onClose={handleCloseDeleteDialog}
          onSuccess={handleDeleteSuccess}
        />

      )}


      {/* Success notification */}

      <Snackbar
        open={successMessage !== null}
        autoHideDuration={4000}
        onClose={() => setSuccessMessage(null)}
        anchorOrigin={{
          vertical: 'bottom',
          horizontal: 'right',
        }}
      >

        <Alert
          severity="success"
          variant="filled"
          onClose={() => setSuccessMessage(null)}
        >

          {successMessage}

        </Alert>

      </Snackbar>

    </Stack>
  );
}