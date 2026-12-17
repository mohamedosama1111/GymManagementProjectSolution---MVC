using GymManagementProject___MVC.Entities;
using GymManagementProject___MVC.Repositories.Interfaces;
using GymManagementProject___MVC.Services.Interfaces;
using GymManagementProject___MVC.ViewModels.Trainers;

namespace GymManagementProject___MVC.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;

        public TrainerService(ITrainerRepository trainerRepository)
        {
            _trainerRepository = trainerRepository;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);

            return trainers.Select(t => new TrainerViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Gender = t.Gender.ToString(),
                DateOfBirth = t.DateOfBirth.ToString("dd MMM yyyy"),
                Address = $"{t.Address.BuldingNumber} {t.Address.Street}, {t.Address.City}",
                Specialties = t.Specialty.ToString(),
                HireDate = t.HirDatre
            });
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);
            if (trainer is null)
                return null;

            return new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Gender = trainer.Gender.ToString(),
                DateOfBirth = trainer.DateOfBirth.ToString("dd MMM yyyy"),
                Address = $"{trainer.Address.BuldingNumber} {trainer.Address.Street}, {trainer.Address.City}",
                Specialties = trainer.Specialty.ToString(),
                HireDate = trainer.HirDatre
            };
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var emailExists = await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct);
            if (emailExists)
                return false;

            var phoneExists = await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct);
            if (phoneExists)
                return false;

            var trainer = new Trainer
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Specialty = model.Specialties,
                HirDatre = DateTime.Now,
                Address = new Address
                {
                    BuldingNumber = model.BuildingNumber,
                    Street = model.Street,
                    City = model.City
                }
            };

            await _trainerRepository.AddAsync(trainer, ct);
            return await _trainerRepository.SaveChangesAsync(ct) > 0;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);
            if (trainer is null)
                return null;

            return new TrainerToUpdateViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialties = trainer.Specialty,
                BuildingNumber = trainer.Address.BuldingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City
            };
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);
            if (trainer is null)
                return false;

            var emailExists = await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != id, ct);
            if (emailExists)
                return false;

            var phoneExists = await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != id, ct);
            if (phoneExists)
                return false;

            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Specialty = model.Specialties;
            trainer.Address.BuldingNumber = model.BuildingNumber;
            trainer.Address.Street = model.Street;
            trainer.Address.City = model.City;
            trainer.UpdatedAt = DateTime.Now;

            return await _trainerRepository.SaveChangesAsync(ct) > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);
            if (trainer is null)
                return false;

            if (trainer.Sessions is not null && trainer.Sessions.Any())
                return false;

            _trainerRepository.Delete(trainer);
            return await _trainerRepository.SaveChangesAsync(ct) > 0;
        }
    }
}