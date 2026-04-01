namespace api.data.Entities
{
    public class Company : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Logo { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Website { get; set; }

        public bool IsActive { get; set; } = false;
        public ICollection<AppUser> Users { get; set; } = new List<AppUser>();
    }
}
