namespace Web.Promentum.HttpAggregator.Models
{
    public record IndustryData
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public ICollection<ServiceDto>? Services { get; set; }
    }

    public record ServiceDto
    {
        public Guid Id { get; set; }
        public Guid IndustryId { get; set; }
        public string Title { get; set; }
    }
}
