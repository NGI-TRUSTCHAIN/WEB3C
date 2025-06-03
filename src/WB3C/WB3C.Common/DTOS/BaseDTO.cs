namespace WB3C.Common.DTOS
{
    public abstract class BaseDTO 
    {
        public Guid Id { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public string? User { get; set; }
    }
}
