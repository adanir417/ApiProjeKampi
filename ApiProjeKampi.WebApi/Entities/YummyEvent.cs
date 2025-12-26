using System.ComponentModel.DataAnnotations.Schema;

namespace ApiProjeKampi.WebApi.Entities
{
    public class YummyEvent
    {
        public int YummyEventId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageURL { get; set; }
        public bool Status { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
    }
}
