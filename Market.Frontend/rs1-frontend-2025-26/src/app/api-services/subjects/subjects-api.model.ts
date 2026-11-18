import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Subjects
 * Corresponds to: ListSubjectsQuery.cs
 */
export class ListSubjectsRequest extends BasePagedQuery {
  name?: string | null;
  difficultyLevel?: string | null;
  categoryId?: number | null;
  hasDescription?: boolean | null;
  /** Only subjects taught by at least this many tutors. */
  minTutors?: number | null;
  /** 'Name', 'DifficultyLevel' or 'TutorCount' */
  sortBy: string = 'Name';
  /** 'asc' or 'desc' */
  sortDir: string = 'asc';
}

/**
 * Corresponds to: ListSubjectsCategoryDto (ListSubjectsQueryDto.cs)
 */
export interface ListSubjectsCategoryDto {
  id: number;
  name: string;
}

/**
 * Response item for GET /Subjects
 * Corresponds to: ListSubjectsQueryDto.cs
 */
export interface ListSubjectsQueryDto {
  id: number;
  name: string;
  description?: string | null;
  difficultyLevel: string;
  categories: ListSubjectsCategoryDto[];
  /** Number of distinct tutors who teach this subject. */
  tutorCount: number;
}

/**
 * Corresponds to: GetSubjectByIdCategoryDto (GetSubjectByIdQueryDto.cs)
 */
export interface GetSubjectByIdCategoryDto {
  id: number;
  name: string;
}

/**
 * Response for GET /Subjects/{id}
 * Corresponds to: GetSubjectByIdQueryDto.cs
 */
export interface GetSubjectByIdQueryDto {
  id: number;
  name: string;
  description?: string | null;
  difficultyLevel: string;
  categories: GetSubjectByIdCategoryDto[];
}

/**
 * Paged response for GET /Subjects
 */
export type ListSubjectsResponse = PageResult<ListSubjectsQueryDto>;

// === COMMANDS (WRITE) ===

/**
 * Command for POST /Subjects
 * Corresponds to: CreateSubjectCommand.cs
 */
export interface CreateSubjectCommand {
  name: string;
  description?: string | null;
  difficultyLevel: string;
  categoryIds: number[];
}

/**
 * Command for PUT /Subjects/{id}
 * Corresponds to: UpdateSubjectCommand.cs (Id comes from the route)
 */
export interface UpdateSubjectCommand {
  name: string;
  description?: string | null;
  difficultyLevel: string;
  categoryIds: number[];
}
