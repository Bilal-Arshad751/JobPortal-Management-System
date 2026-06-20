namespace JobPortal.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Icon { get; set; }

        // Navigation property
        public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
    }
}