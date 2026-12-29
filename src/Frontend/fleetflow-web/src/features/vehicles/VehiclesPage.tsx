import { useState } from 'react';

import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  CircularProgress,
  LinearProgress,
  Stack,
  TablePagination,
  Typography,
} from '@mui/material';

import RefreshIcon from '@mui/icons-material/Refresh';

import { useDebounce } from '../../hooks/useDebounce';

import { useVehicles } from './hooks/useVehicles';

import VehicleFilters from './components/VehicleFilters';

import VehiclesTable from './components/VehiclesTable';

import type {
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


  // Debounced search
  const debouncedSearch = useDebounce(search, 400);


  // API query parameters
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


  function handleSearchChange(value: string) {
    setSearch(value);
    setPage(0);
  }


  function handleTypeChange(value: VehicleType | '') {
    setType(value);
    setPage(0);
  }


  function handleStatusChange(
    value: VehicleStatus | ''
  ) {
    setStatus(value);
    setPage(0);
  }


  function handleSortChange(field: VehicleSortField) {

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


  const result = vehiclesQuery.data;

  const searchIsPending = search !== debouncedSearch;

  const lastPage = result
    ? Math.max(0, result.totalPages - 1)
    : 0;

  const pageOutOfRange =
    result !== undefined && page > lastPage;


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

      </Box>


      <Card>
        <CardContent>

          {/* Filters */}

          <VehicleFilters
            search={search}
            type={type}
            status={status}
            onSearchChange={handleSearchChange}
            onTypeChange={handleTypeChange}
            onStatusChange={handleStatusChange}
            onReset={handleResetFilters}
          />


          {/* Background fetching indicator */}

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
                      setPageSize(Number(event.target.value));
                      setPage(0);
                    }}
                  />

                </>
              )}

            </>
          )}

        </CardContent>
      </Card>

    </Stack>
  );
}