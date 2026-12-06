namespace CourseRegistration.Entities
{
    public record UserWithPassword : User
    {
        public string Password { get; set; } = string.Empty;
    }
}