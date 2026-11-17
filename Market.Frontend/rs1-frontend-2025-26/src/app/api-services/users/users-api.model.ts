/**
 * Request for GET /Users/check-username
 * Corresponds to: CheckUsernameQuery.cs
 */
export interface CheckUsernameRequest {
  username: string;
}

/**
 * Response for GET /Users/check-username
 * Corresponds to: CheckUsernameQueryDto.cs
 */
export interface CheckUsernameQueryDto {
  isAvailable: boolean;
}
