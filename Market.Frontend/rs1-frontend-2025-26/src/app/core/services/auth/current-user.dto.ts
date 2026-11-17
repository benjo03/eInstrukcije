export interface CurrentUserDto {
  userId: number;
  email: string;
  isAdmin: boolean;
  isTutor: boolean;
  isStudent: boolean;
  tokenVersion: number;
}
