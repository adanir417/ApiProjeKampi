using System.ComponentModel.DataAnnotations;

namespace ApiProjeKampi.WebApi.Dtos.ImagesApiDtos
{
    public class ImagesApiDto
    {      
        public IFormFile ImageFile { get; set; }
        public string ImageName { get; set; }
    }
}
