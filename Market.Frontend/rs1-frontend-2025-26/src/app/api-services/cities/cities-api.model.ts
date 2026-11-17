import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Cities
 * Corresponds to: ListCitiesQuery.cs
 */
export class ListCitiesRequest extends BasePagedQuery {
  search?: string | null;
}

/**
 * Response item for GET /Cities
 * Corresponds to: ListCitiesQueryDto.cs
 */
export interface ListCitiesQueryDto {
  id: number;
  name: string;
  postalCode: string;
}

/**
 * Paged response for GET /Cities
 */
export type ListCitiesResponse = PageResult<ListCitiesQueryDto>;
