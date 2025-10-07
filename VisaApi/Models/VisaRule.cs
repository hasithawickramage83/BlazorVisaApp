using System.ComponentModel.DataAnnotations;

namespace VisaApi.Models
{
    public class VisaRule
    {
        [Key]
        public int Id { get; set; }
        public string Country { get; set; } = string.Empty;
        public string PageUrl { get; set; } = string.Empty;
        public string VisaType { get; set; } = string.Empty;
    }
}
