using System.ComponentModel.DataAnnotations;

namespace CS392Midterm.Models
{
    public class Test_esl
    {
        public int Id { get; set; }   // Primary Key

        [Required]
        [Display(Name = "License Plate")]
        public string LicensePlate { get; set; } = string.Empty;   // Required field

        [Display(Name = "Owner Name")]
        public string OwnerName { get; set; } = string.Empty;   

        [Display(Name = "Vehicle Make")]
        public string VehicleMake { get; set; } = string.Empty;

        [Display(Name = "Permit Type")]
        public string PermitType { get; set; } = string.Empty;

        [Display(Name = "Zone Number")]
        public int ZoneNumber { get; set; }

        [Display(Name = "Days Valid")]
        [Range(1, 365)]
        public int DaysValid { get; set; }   // Validation attribute
    }
}