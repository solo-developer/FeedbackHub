export interface ChangePasswordDto {
  CurrentPassword: string;
  NewPassword: string;
  ConfirmPassword: string;
}

/** Chooses a new password with the link from a reset email. */
export interface CompletePasswordResetDto {
  Email: string;
  Token: string;
  NewPassword: string;
  ConfirmPassword: string;
}
