namespace EventPulse.Domain.Enums;

public enum UserRole
{
    Admin = 0,
    Organizer = 1,
    Attendee = 2
}

public enum EventStatus
{
    Draft = 0,
    Published = 1,
    Cancelled = 2
}

public enum RegistrationStatus
{
    Confirmed = 0,
    Cancelled = 1,
    CheckedIn = 2
}
