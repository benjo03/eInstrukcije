import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Tutors (admin).
 * Corresponds to: ListTutorsQuery.cs
 */
export class ListTutorsRequest extends BasePagedQuery {
  firstName?: string | null;
  lastName?: string | null;
  email?: string | null;
  cityId?: number | null;
  minHourlyRate?: number | null;
  maxHourlyRate?: number | null;
  isLiveAvailable?: boolean | null;
  /** 'FirstName', 'LastName', 'City', 'HourlyRate', 'YearsOfExperience' or 'Rating' */
  sortBy: string = 'LastName';
  /** 'asc' or 'desc' */
  sortDir: string = 'asc';
}

/**
 * Response item for GET /Tutors (admin).
 * Corresponds to: ListTutorsQueryDto.cs
 */
export interface ListTutorsQueryDto {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber?: string | null;
  gender?: string | null;
  age?: number | null;
  cityId?: number | null;
  cityName?: string | null;
  qualifications: string;
  yearsOfExperience: number;
  availability: string;
  policy: string;
  hourlyRate: number;
  isLiveAvailable: boolean;
  rating: number;
  subjectCount: number;
}

export type ListTutorsResponse = PageResult<ListTutorsQueryDto>;

/**
 * Query parameters for GET /Tutors/search (anonymous).
 * Corresponds to: SearchTutorsQuery.cs
 */
export class SearchTutorsRequest extends BasePagedQuery {
  search?: string | null;
  subjectId?: number | null;
  categoryId?: number | null;
  minPrice?: number | null;
  maxPrice?: number | null;
  cityId?: number | null;
  inPersonAvailable?: boolean | null;
  /** 'Rating', 'HourlyRate', 'YearsOfExperience' or 'Name' */
  sortBy: string = 'Rating';
  /** 'asc' or 'desc' */
  sortDir: string = 'desc';
}

/** Corresponds to: SearchTutorsSubjectDto (SearchTutorsQueryDto.cs) */
export interface SearchTutorsSubjectDto {
  id: number;
  name: string;
  difficultyLevel: string;
}

/** Corresponds to: SearchTutorsQueryDto.cs */
export interface SearchTutorsQueryDto {
  id: number;
  firstName: string;
  lastName: string;
  cityName?: string | null;
  /** Relative URL, shown with the apiUrl pipe. */
  profileImageUrl?: string | null;
  qualifications: string;
  yearsOfExperience: number;
  hourlyRate: number;
  isLiveAvailable: boolean;
  rating: number;
  subjects: SearchTutorsSubjectDto[];
}

export type SearchTutorsResponse = PageResult<SearchTutorsQueryDto>;

/** Corresponds to: GetTutorPublicProfileSubjectDto (GetTutorPublicProfileQueryDto.cs) */
export interface GetTutorPublicProfileSubjectDto {
  subjectId: number;
  subjectName: string;
  difficultyLevel: string;
  categoryId?: number | null;
  categoryName?: string | null;
}

/** Corresponds to: GetTutorPublicProfileQueryDto.cs (no email, phone, username or age) */
export interface GetTutorPublicProfileQueryDto {
  id: number;
  firstName: string;
  lastName: string;
  profileImageUrl?: string | null;
  cityName?: string | null;
  qualifications: string;
  yearsOfExperience: number;
  availability: string;
  policy: string;
  hourlyRate: number;
  isLiveAvailable: boolean;
  rating: number;
  subjects: GetTutorPublicProfileSubjectDto[];
}

/** Corresponds to: GetMyTutorProfileQueryDto.cs */
export interface GetMyTutorProfileQueryDto {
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
  /** Relative URL, shown with the apiUrl pipe. */
  profileImageUrl?: string | null;
  qualifications: string;
  yearsOfExperience: number;
  availability: string;
  policy: string;
  hourlyRate: number;
  isLiveAvailable: boolean;
  rating: number;
}

// === COMMANDS (WRITE) ===

/**
 * Command for POST /Tutors/register (anonymous).
 * Corresponds to: RegisterTutorCommand.cs (no role, no photo)
 */
export interface RegisterTutorCommand {
  firstName: string;
  lastName: string;
  username: string;
  email: string;
  password: string;
  gender: string;
  age: number;
  phoneNumber: string;
  cityId: number;
  qualifications: string;
  yearsOfExperience: number;
  availability: string;
  policy: string;
  hourlyRate: number;
  isLiveAvailable: boolean;
}

/**
 * Command for PUT /Tutors/me.
 * Corresponds to: UpdateMyTutorProfileCommand.cs
 */
export interface UpdateMyTutorProfileCommand {
  firstName: string;
  lastName: string;
  username: string;
  email: string;
  gender: string;
  age: number;
  phoneNumber: string;
  cityId: number;
  qualifications: string;
  yearsOfExperience: number;
  availability: string;
  policy: string;
  hourlyRate: number;
  isLiveAvailable: boolean;
}

/**
 * Command for PUT /Tutors/{id} (admin). Id comes from the route.
 * Corresponds to: UpdateTutorCommand.cs (no username, password or photo)
 */
export interface UpdateTutorCommand {
  firstName: string;
  lastName: string;
  email: string;
  gender: string;
  age: number;
  phoneNumber: string;
  cityId: number;
  qualifications: string;
  yearsOfExperience: number;
  availability: string;
  policy: string;
  hourlyRate: number;
  isLiveAvailable: boolean;
}
