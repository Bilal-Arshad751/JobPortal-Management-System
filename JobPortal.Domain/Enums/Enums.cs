namespace JobPortal.Domain.Enums
{
    public enum JobType
    {
        FullTime = 1,
        PartTime = 2,
        Remote = 3,
        Contract = 4,
        Internship = 5
    }

    public enum ExperienceLevel
    {
        Entry = 1,
        Intermediate = 2,
        Senior = 3,
        Lead = 4,
        Manager = 5
    }

    public enum ApplicationStatus
    {
        Pending = 1,
        Reviewed = 2,
        Shortlisted = 3,
        Rejected = 4,
        Hired = 5
    }

    public enum UserType
    {
        Admin = 1,
        Employer = 2,
        Candidate = 3
    }
}