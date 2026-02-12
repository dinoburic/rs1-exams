import { PageResult } from '../../core/models/paging/page-result';

// === ENUMS ===

/**
 * Tip fakture enum
 * Corresponds to: FakturaTip.cs
 */
export enum FakturaTip {
  /** Ulazna faktura - unos robe / povećanje zaliha */
  Ulazna = 1,
  /** Izlazna faktura - iznos robe / smanjenje zaliha */
  Izlazna = 2
}

// === QUERIES (READ) ===

/**
 * Response item for GET /Fakture
 * Corresponds to: ListFaktureQueryDto.cs
 */
export interface ListFaktureQueryDto {
  id: number;
  brojRacuna: string;
  tip: FakturaTip;
  datumKreiranja: string; // ISO date string
  brojStavki: number;
}

export interface CreateFakturaCommand {
  brojRacuna: string;
  tip: FakturaTip;
  note?: string|null;
  items: CreateFakturaCommandItem[];
}

export interface CreateFakturaCommandItem {
  productName: string;
  productCategoryId: number;
  quantity: number;
}
export interface GetFakturaByIdQueryDto {
  brojRacuna: string;
  tip: FakturaTip;
  note?: string|null;
  items: GetFakturaByIdQueryDtoItem[];
}

export interface GetFakturaByIdQueryDtoItem {
  productName: string;
  productId: number;
  productCategoryId: number;
  quantity: number;
}

export interface UpdateFakturaCommandItem {
  id?: number; // Optional - if present, updates existing item
  productName: string;
  productCategoryId: number;
  quantity: number;
}

/**
 * Command for PUT /Orders/{id}
 * Corresponds to: UpdateOrderCommand.cs
 */
export interface UpdateFakturaCommand {
  note?: string | null;
  brojRacuna: string;
  tip: FakturaTip;
  items?: UpdateFakturaCommandItem[];
}

/**
 * Paged response for GET /Fakture
 */
export type ListFaktureResponse = PageResult<ListFaktureQueryDto>;
