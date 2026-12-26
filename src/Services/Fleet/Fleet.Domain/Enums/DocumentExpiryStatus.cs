namespace Fleet.Domain.Enums;

public enum DocumentExpiryStatus
{
    Valid = 1,
    ExpiringSoon = 2,
    Warning = 3,
    Critical = 4,
    Expired = 5
}