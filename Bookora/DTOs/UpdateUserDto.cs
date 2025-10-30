namespace Bookora.DTOs
{
    public class UpdateUserDto
    {
        public string? FullName { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public bool? Gender { get; set; }
    }
}