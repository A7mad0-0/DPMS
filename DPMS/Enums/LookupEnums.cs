namespace DPMS.Enums
{
    public enum LookupMajorCodes
    {
        PatientGender = 0,
        AppointmentStatus = 1,
        PaymentMethod = 2
    }

    public enum AppointmentStatusMinorCodes
    {
        Scheduled = 1,
        Confirmed = 2,
        Completed = 3,
        Cancelled = 4,
        NoShow = 5
    }
}
