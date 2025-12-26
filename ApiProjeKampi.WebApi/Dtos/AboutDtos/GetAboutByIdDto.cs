namespace ApiProjeKampi.WebApi.Dtos.AboutDtos
{
    public class GetAboutByIdDto
    {
        public int AboutID { get; set; }
        public string AboutTitle { get; set; }
        public string AboutImageUrl { get; set; }
        public string VideoCoverImageUrl { get; set; }
        public string VideoUrl { get; set; }
        public string Description { get; set; }
        public string ReservationNumber { get; set; }
    }
}
