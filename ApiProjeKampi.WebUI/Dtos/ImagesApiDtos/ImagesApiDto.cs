using System.ComponentModel.DataAnnotations;

namespace ApiProjeKampi.WebUI.Dtos.ImagesApiDtos
{
    public class ImagesApiDto
    {
        [Required(ErrorMessage = "Lütfen bir resim seçiniz.")]
        [Display(Name = "Görsel Dosyası")]
        public IFormFile ImageFile { get; set; }

        [Required(ErrorMessage ="Lütfen resim adını giriniz!")]
        public string ImageName { get; set; }
    }
}
