using System.ComponentModel.DataAnnotations;

namespace ZoomDanismanlik.Entities
{
    public class Service
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Lütfen başlık giriniz.")]
        [Display(Name = "Başlık")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Lütfen açıklama giriniz.")]
        [Display(Name = "Açıklama")]
        public string Description { get; set; }
        [Display(Name = "Resim")]
        public string? Image { get; set; }
        [Display(Name = "Ana Hizmet Alanı")]
        public int ParentId { get; set; }
        [Display(Name = "Slug")]
        [Required(ErrorMessage = "Lütfen slug giriniz.")]
        public string Slug { get; set; }
        [Display(Name = "Meta-Keywords")]
        public string? Keywords { get; set; }
        [Display(Name = "Meta-Description")]
        public string? MetaDescription { get; set; }
        [Display(Name = "Meta-Title")]
        public string? MetaTitle { get; set; }
        [Display(Name = "Dil")]
        [Required(ErrorMessage = "Lütfen bir dil seçiniz.")]
        public Language Language { get; set; }
    }
}
