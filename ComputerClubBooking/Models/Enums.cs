namespace ComputerClubBooking.Models;

public enum ComputerType
{
    Standard = 0,
    Gaming = 1,
    Vip = 2
}

public enum BookingStatus
{
    Pending = 0,
    Active = 1,
    Completed = 2,
    Cancelled = 3
}

public enum TariffType
{
    Day = 0,
    Night = 1,
    Weekend = 2
}
