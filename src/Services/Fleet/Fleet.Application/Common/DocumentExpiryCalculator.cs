using Fleet.Domain.Enums;

namespace Fleet.Application.Common;

public static class DocumentExpiryCalculator
{
    public static int CalculateDaysRemaining(DateOnly expiryDate, DateOnly today)
    {
        return expiryDate.DayNumber - today.DayNumber;
    }

    public static DocumentExpiryStatus GetStatus(int daysRemaining)
    {
        return daysRemaining switch
        {
            < 0 => DocumentExpiryStatus.Expired,
            <= 7 => DocumentExpiryStatus.Critical,
            <= 15 => DocumentExpiryStatus.Warning,
            <= 30 => DocumentExpiryStatus.ExpiringSoon,
            _ => DocumentExpiryStatus.Valid
        };
    }
}