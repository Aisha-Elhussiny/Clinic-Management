using ClinicManagementSystem.DTOs.DoctorDTOs;
using AutoMapper;
using ClinicManagementSystem.DTOs.ClinicDTOs;
using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Profiles
{
    public class MappingProfile:Profile
    {

        public MappingProfile()
        {
            MapClinic();
            MapDoctor();
        }


        private void MapClinic()
        {
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();

            CreateMap<Clinic, ClinicDto>();
        }

        private void MapDoctor()
        {
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
            CreateMap<Doctor, DoctorDto>()
                .ForMember(d => d.ClinicName, o => o.MapFrom(s => s.Clinic.Name))
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Title.ToString()));
        }
    }
}
