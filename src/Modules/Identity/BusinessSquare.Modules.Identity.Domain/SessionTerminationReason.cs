namespace BusinessSquare.Modules.Identity.Domain;

public enum SessionTerminationReason { UserLogout, SecurityRevocation, AdminTermination, RefreshTokenReuse, PasswordChanged }
