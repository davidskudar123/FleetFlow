import {
  Alert,
  Card,
  CardContent,
  Chip,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Typography,
} from '@mui/material';

import {
  DocumentExpiryStatus,
  VehicleDocumentType,
} from '../types/dashboard.types';

import type {
  ExpiringDocument,
} from '../types/dashboard.types';

interface ExpiringDocumentsTableProps {
  documents: ExpiringDocument[];
}

const documentTypeLabels: Record<
  VehicleDocumentType,
  string
> = {
  [VehicleDocumentType.Registration]:
    'Registration',

  [VehicleDocumentType.Insurance]:
    'Insurance',

  [VehicleDocumentType.TechnicalInspection]:
    'Technical inspection',

  [VehicleDocumentType.TachographCalibration]:
    'Tachograph calibration',

  [VehicleDocumentType.AdrCertificate]:
    'ADR certificate',

  [VehicleDocumentType.Other]:
    'Other',
};

function getStatusColor(
  status: DocumentExpiryStatus
): 'success' | 'warning' | 'error' {
  switch (status) {
    case DocumentExpiryStatus.Expired:
    case DocumentExpiryStatus.Critical:
      return 'error';

    case DocumentExpiryStatus.Warning:
    case DocumentExpiryStatus.ExpiringSoon:
      return 'warning';

    default:
      return 'success';
  }
}

function getExpiryLabel(daysRemaining: number): string {
  if (daysRemaining < 0) {
    const days = Math.abs(daysRemaining);

    return `Expired ${days} ${days === 1 ? 'day' : 'days'} ago`;
  }

  if (daysRemaining === 0) {
    return 'Expires today';
  }

  return `${daysRemaining} ${daysRemaining === 1 ? 'day' : 'days'} left`;
}

function formatDate(value: string): string {
  return new Date(`${value}T00:00:00`)
    .toLocaleDateString('en-GB');
}

export default function ExpiringDocumentsTable({
  documents,
}: ExpiringDocumentsTableProps) {
  return (
    <Card>
      <CardContent>
        <Typography variant="h6">
          Document expiration alerts
        </Typography>

        <Typography
          variant="body2"
          color="text.secondary"
          sx={{ mt: 0.5, mb: 3 }}
        >
          Expired documents and documents expiring
          within the next 30 days.
        </Typography>

        {documents.length === 0 ? (
          <Alert severity="success">
            No documents require your attention.
          </Alert>
        ) : (
          <TableContainer>
            <Table sx={{ minWidth: 700 }}>
              <TableHead>
                <TableRow>
                  <TableCell>Vehicle</TableCell>
                  <TableCell>Registration</TableCell>
                  <TableCell>Document</TableCell>
                  <TableCell>Expiry date</TableCell>
                  <TableCell>Status</TableCell>
                </TableRow>
              </TableHead>

              <TableBody>
                {documents.map((document) => (
                  <TableRow
                    key={document.documentId}
                    hover
                  >
                    <TableCell>
                      <Typography
                        variant="body2"
                        sx={{ fontWeight: 600 }}
                      >
                        {document.brand} {document.model}
                      </Typography>
                    </TableCell>

                    <TableCell>
                      {document.registrationNumber}
                    </TableCell>

                    <TableCell>
                      {documentTypeLabels[
                        document.documentType
                      ] ?? 'Unknown'}
                    </TableCell>

                    <TableCell>
                      {formatDate(document.expiryDate)}
                    </TableCell>

                    <TableCell>
                      <Chip
                        size="small"
                        color={getStatusColor(document.status)}
                        label={getExpiryLabel(
                          document.daysRemaining
                        )}
                      />
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </TableContainer>
        )}
      </CardContent>
    </Card>
  );
}