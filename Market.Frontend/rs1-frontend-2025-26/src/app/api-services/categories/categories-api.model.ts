import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

/**
 * Query parameters for GET /Categories
 * Corresponds to: ListCategoriesQuery.cs
 */
export class ListCategoriesRequest extends BasePagedQuery {
  search?: string | null;
  subjectId?: number | null;
}

/**
 * Response item for GET /Categories
 * Corresponds to: ListCategoriesQueryDto.cs
 */
export interface ListCategoriesQueryDto {
  id: number;
  name: string;
}

export type ListCategoriesResponse = PageResult<ListCategoriesQueryDto>;
