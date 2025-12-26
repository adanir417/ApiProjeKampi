using System.ComponentModel.DataAnnotations.Schema;

namespace ApiProjeKampi.WebApi.Dtos.YummyEventDtos
{
    public class GetByIDYummyEventDto
    {
        public int YummyEventId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageURL { get; set; }
        public bool Status { get; set; }      
        public decimal Price { get; set; }
    }
}
