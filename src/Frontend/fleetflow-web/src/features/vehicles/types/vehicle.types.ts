export const VehicleType = {
  Truck: 1,
  Trailer: 2,
  SemiTrailer: 3,
  Van: 4,
  PassengerCar: 5,
} as const;

export type VehicleType =
  (typeof VehicleType)[keyof typeof VehicleType];


export const VehicleStatus = {
  Available: 1,
  InTransport: 2,
  InService: 3,
  Inactive: 4,
} as const;

export type VehicleStatus =
  (typeof VehicleStatus)[keyof typeof VehicleStatus];


export interface Vehicle {
  id: string;

  registrationNumber: string;

  vin: string;

  brand: string;

  model: string;

  productionYear: number;

  mileage: number | null;

  type: VehicleType;

  status: VehicleStatus;

  notes: string | null;

  createdAt: string;

  updatedAt: string | null;
}


export type VehicleSortField =
  | 'registrationNumber'
  | 'brand'
  | 'model'
  | 'productionYear'
  | 'mileage'
  | 'status'
  | 'createdAt';


export interface VehicleQueryParameters {
  search?: string;

  type?: VehicleType;

  status?: VehicleStatus;

  brand?: string;

  productionYear?: number;

  sortBy: VehicleSortField;

  descending: boolean;

  page: number;

  pageSize: number;
}


export const vehicleTypeLabels: Record<
  VehicleType,
  string
> = {
  [VehicleType.Truck]: 'Truck',
  [VehicleType.Trailer]: 'Trailer',
  [VehicleType.SemiTrailer]: 'Semi-trailer',
  [VehicleType.Van]: 'Van',
  [VehicleType.PassengerCar]: 'Passenger car',
};


export const vehicleStatusLabels: Record<
  VehicleStatus,
  string
> = {
  [VehicleStatus.Available]: 'Available',
  [VehicleStatus.InTransport]: 'In transport',
  [VehicleStatus.InService]: 'In service',
  [VehicleStatus.Inactive]: 'Inactive',
};

export interface CreateVehicleDto {
  registrationNumber: string;
  vin: string;
  brand: string;
  model: string;
  productionYear: number;
  mileage: number | null;
  type: VehicleType;
  notes: string | null;
}

export interface UpdateVehicleDto extends CreateVehicleDto {
  status: VehicleStatus;
}