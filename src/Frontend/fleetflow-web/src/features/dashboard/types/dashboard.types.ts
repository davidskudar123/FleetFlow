export interface FleetDashboard {
  totalVehicles: number;

  availableVehicles: number;

  vehiclesInTransport: number;

  vehiclesInMaintenance: number;

  inactiveVehicles: number;

  totalTrucks: number;

  totalTrailers: number;

  totalDocuments: number;

  expiredDocuments: number;

  expiringWithin7Days: number;

  expiringWithin15Days: number;

  expiringWithin30Days: number;
}

export const VehicleDocumentType = {
  Registration: 1,
  Insurance: 2,
  TechnicalInspection: 3,
  TachographCalibration: 4,
  AdrCertificate: 5,
  Other: 6,
} as const;

export type VehicleDocumentType =
  (typeof VehicleDocumentType)[keyof typeof VehicleDocumentType];

export const DocumentExpiryStatus = {
  Valid: 1,
  ExpiringSoon: 2,
  Warning: 3,
  Critical: 4,
  Expired: 5,
} as const;

export type DocumentExpiryStatus =
  (typeof DocumentExpiryStatus)[keyof typeof DocumentExpiryStatus];

export interface ExpiringDocument {
  documentId: string;

  vehicleId: string;

  registrationNumber: string;

  brand: string;

  model: string;

  documentType: VehicleDocumentType;

  documentNumber: string | null;

  expiryDate: string;

  daysRemaining: number;

  status: DocumentExpiryStatus;
}