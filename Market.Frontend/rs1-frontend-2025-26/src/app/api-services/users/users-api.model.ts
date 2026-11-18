/**
 * Request for GET /Users/check-username
 * Corresponds to: CheckUsernameQuery.cs
 */
export interface CheckUsernameRequest {
  username: string;
}

/**
 * Response for POST /Users/me/profile-image
 * Corresponds to: UploadMyProfileImageCommandDto.cs
 * The url is relative (for example "/uploads/images/{guid}.png"); use the apiUrl pipe to display it.
 */
export interface UploadMyProfileImageCommandDto {
  profileImageUrl: string;
}

/**
 * Response for GET /Users/check-username
 * Corresponds to: CheckUsernameQueryDto.cs
 */
export interface CheckUsernameQueryDto {
  isAvailable: boolean;
}
