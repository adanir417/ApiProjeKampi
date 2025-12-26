namespace ApiProjeKampi.WebApi.Dtos.YummyEventDtos
{
    public class UpdateYummyEventDto
    {
        public int YummyEventId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageURL { get; set; }
        public bool Status { get; set; }
        public decimal Price { get; set; }
    }
}
