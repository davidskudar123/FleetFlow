import { z } from 'zod';

import {
  VehicleType,
  VehicleStatus,
} from '../types/vehicle.types';

export const vehicleSchema = z.object({

  registrationNumber: z
    .string()
    .trim()
    .min(1, 'Registration number is required.')
    .max(20, 'Maximum 20 characters.'),

  vin: z
    .string()
    .trim()
    .toUpperCase()
    .regex(
      /^[A-HJ-NPR-Z0-9]{17}$/,
      'VIN must contain exactly 17 valid characters.'
    ),

  brand: z
    .string()
    .trim()
    .min(1, 'Brand is required.')
    .max(100, 'Maximum 100 characters.'),

  model: z
    .string()
    .trim()
    .min(1, 'Model is required.')
    .max(100, 'Maximum 100 characters.'),

  productionYear: z
    .number()
    .int()
    .min(1900, 'Invalid production year.')
    .max(
      new Date().getFullYear() + 1,
      'Production year cannot be in the distant future.'
    ),

  mileage: z
    .number()
    .int('Mileage must be a whole number.')
    .min(0, 'Mileage cannot be negative.')
    .max(2147483647, 'Mileage is too large.')
    .nullable(),

  type: z.enum(
    VehicleType,
    { error: 'Select a valid vehicle type.' }
  ),

  status: z.enum(
    VehicleStatus,
    { error: 'Select a valid vehicle status.' }
  ),

  notes: z
    .string()
    .max(1000, 'Maximum 1000 characters.'),

});

export type VehicleFormValues =
  z.infer<typeof vehicleSchema>;