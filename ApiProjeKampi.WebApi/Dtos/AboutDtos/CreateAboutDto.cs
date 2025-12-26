namespace ApiProjeKampi.WebApi.Dtos.AboutDtos
{
    public class CreateAboutDto
    {   
        public string AboutTitle { get; set; }
        public string AboutImageUrl { get; set; }
        public string VideoCoverImageUrl { get; set; }
        public string VideoUrl { get; set; }
        public string Description { get; set; }
        public string ReservationNumber { get; set; }
    }
}
