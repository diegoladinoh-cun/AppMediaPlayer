using System.ComponentModel.DataAnnotations;

namespace Services.DTOs
{
    public class UpdateContentDto
    {
        [Required]
        public string CtoTitulo { get; set; } = null!;

        [MaxLength(255)]
        public string? CtoTextoBanner { get; set; }

        public int? CtoDurationBanner { get; set; }
    }
}
