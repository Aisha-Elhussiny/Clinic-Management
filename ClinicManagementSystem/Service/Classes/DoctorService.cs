using AutoMapper;
using ClinicManagementSystem.DTOs.DoctorDTOs;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Contract;
using ClinicManagementSystem.Services.Contract;

namespace ClinicManagementSystem.Services.Implementation
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository doctorRepository,
            IGenericRepository<Clinic> clinicRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllWithClinicAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetDoctorByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdWithClinicAsync(id, ct);
            return doctor is null ? null : _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            await ValidateAsync(dto.ClinicId, dto.Email, dto.Phone, 0, ct);
            var doctor = _mapper.Map<Doctor>(dto);
            if (await _doctorRepository.AddAsync(doctor, ct) == 0)
                throw new InvalidOperationException("Could not save doctor.");

            return await GetDoctorByIdAsync(doctor.Id, ct)
                ?? throw new InvalidOperationException("Could not reload doctor.");
        }

        public async Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            await ValidateAsync(dto.ClinicId, dto.Email, dto.Phone, id, ct);
            _mapper.Map(dto, doctor);
            doctor.UpdatedAt = DateTime.Now;
            if (await _doctorRepository.UpdateAsync(ct) == 0)
                throw new InvalidOperationException("Could not update doctor.");
            return true;
        }

        public async Task<bool> DeleteDoctorAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;
            if (await _doctorRepository.DeleteAsync(doctor, ct) == 0)
                throw new InvalidOperationException("Could not delete doctor.");
            return true;
        }

        private async Task ValidateAsync(int clinicId, string email, string phone, int id, CancellationToken ct)
        {
            if (!await _clinicRepository.AnyAsync(c => c.Id == clinicId, ct))
                throw new ArgumentException("Clinic does not exist.", "ClinicId");

            if (await _doctorRepository.AnyAsync(d => d.Id != id && d.Email == email, ct))
                throw new ArgumentException("Email is already used.", "Email");

            if (await _doctorRepository.AnyAsync(d => d.Id != id && d.Phone == phone, ct))
                throw new ArgumentException("Phone is already used.", "Phone");
        }
    }
}
