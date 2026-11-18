import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// === ENUMS ===
// The API has no string enum converter: enums are numbers in the requests and in the responses.

/** Corresponds to: EducationLevel.cs */
export enum EducationLevel {
  ElementarySchool = 0,
  HighSchool = 1,
}

/** Corresponds to: PreferredLessonMode.cs */
export enum PreferredLessonMode {
  Online = 0,
  InPerson = 1,
}

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Students (admin).
 * Corresponds to: ListStudentsQuery.cs
 */
export class ListStudentsRequest extends BasePagedQuery {
  /** "Contains" on first name, last name, email or username. */
  search?: string | null;
  grade?: number | null;
  educationLevel?: EducationLevel | null;
  cityId?: number | null;
  preferredMode?: PreferredLessonMode | null;
  /** 'FirstName', 'LastName', 'Email', 'City', 'EducationLevel' or 'Grade' */
  sortBy: string = 'LastName';
  /** 'asc' or 'desc' */
  sortDir: string = 'asc';
}

/**
 * Response item for GET /Students (admin).
 * Corresponds to: ListStudentsQueryDto.cs
 */
export interface ListStudentsQueryDto {
  id: number;
  username: string;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber?: string | null;
  gender?: string | null;
  age?: number | null;
  cityId?: number | null;
  cityName?: string | null;
  grade: number;
  educationLevel: EducationLevel;
  preferredMode: PreferredLessonMode;
}

export type ListStudentsResponse = PageResult<ListStudentsQueryDto>;

/**
 * Response of GET /Students/{id} (admin).
 * Corresponds to: GetStudentByIdQueryDto.cs
 */
export interface GetStudentByIdQueryDto {
  id: number;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  gender?: string | null;
  age?: number | null;
  phoneNumber?: string | null;
  cityId?: number | null;
  cityName?: string | null;
  profileImageUrl?: string | null;
  grade: number;
  educationLevel: EducationLevel;
  preferredMode: PreferredLessonMode;
}

/**
 * Response of GET /Students/me.
 * Corresponds to: GetMyStudentProfileQueryDto.cs
 */
export interface GetMyStudentProfileQueryDto {
  id: number;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  gender?: string | null;
  age?: number | null;
  phoneNumber?: string | null;
  cityId?: number | null;
  cityName?: string | null;
  profileImageUrl?: string | null;
  grade: number;
  educationLevel: EducationLevel;
  preferredMode: PreferredLessonMode;
}

// === COMMANDS (WRITE) ===

/**
 * Body of POST /Students/register (anonymous). No role, no id, no photo.
 * Corresponds to: RegisterStudentCommand.cs
 */
export interface RegisterStudentCommand {
  firstName: string;
  lastName: string;
  username: string;
  email: string;
  password: string;
  gender: string;
  age: number;
  phoneNumber: string;
  cityId: number;
  grade: number;
  educationLevel: EducationLevel;
  preferredMode: PreferredLessonMode;
}

/**
 * Body of PUT /Students/me.
 * Corresponds to: UpdateMyStudentProfileCommand.cs
 */
export interface UpdateMyStudentProfileCommand {
  firstName: string;
  lastName: string;
  username: string;
  email: string;
  gender: string;
  age: number;
  phoneNumber: string;
  cityId: number;
  grade: number;
  educationLevel: EducationLevel;
  preferredMode: PreferredLessonMode;
}

/**
 * Body of PUT /Students/{id} (admin). The id is in the route; there is no username and no password.
 * Corresponds to: UpdateStudentCommand.cs
 */
export interface UpdateStudentCommand {
  firstName: string;
  lastName: string;
  email: string;
  gender: string;
  age: number;
  phoneNumber: string;
  cityId: number;
  grade: number;
  educationLevel: EducationLevel;
  preferredMode: PreferredLessonMode;
}
