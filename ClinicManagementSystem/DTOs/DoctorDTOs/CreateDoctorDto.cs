using ClinicManagementSystem.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ClinicManagementSystem.DTOs.DoctorDTOs
{
    public class CreateDoctorDto
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = default!;

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = default!;

        [Required, Phone, MaxLength(20)]
        public string Phone { get; set; } = default!;

        [EnumDataType(typeof(DoctorTitle))]
        [JsonConverter(typeof(JsonStringEnumConverter<DoctorTitle>))]
        public DoctorTitle Title { get; set; }

        [Range(0, int.MaxValue)]
        public int YearsOfExperience { get; set; }

        [Range(1, int.MaxValue)]
        public int ClinicId { get; set; }
    }
}
