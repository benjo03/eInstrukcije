import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// === QUERIES (READ) ===

/**
 * Query parameters for GET /TutorSubjects/me
 * Corresponds to: ListMyTutorSubjectsQuery.cs (no tutorId: the tutor comes from the token)
 */
export class ListMyTutorSubjectsRequest extends BasePagedQuery {
  search?: string | null;
  subjectId?: number | null;
  categoryId?: number | null;
  /** 'SubjectName', 'DifficultyLevel' or 'CategoryName' */
  sortBy: string = 'SubjectName';
  /** 'asc' or 'desc' */
  sortDir: string = 'asc';
}

/**
 * Response item for GET /TutorSubjects/me
 * Corresponds to: ListMyTutorSubjectsQueryDto.cs
 */
export interface ListMyTutorSubjectsQueryDto {
  id: number;
  subjectId: number;
  subjectName: string;
  difficultyLevel: string;
  categoryId?: number | null;
  categoryName?: string | null;
}

export type ListMyTutorSubjectsResponse = PageResult<ListMyTutorSubjectsQueryDto>;

// === COMMANDS (WRITE) ===

/**
 * Command for POST /TutorSubjects/me
 * Corresponds to: AddMyTutorSubjectCommand.cs (empty categoryIds = the whole subject)
 */
export interface AddMyTutorSubjectCommand {
  subjectId: number;
  categoryIds: number[];
}
