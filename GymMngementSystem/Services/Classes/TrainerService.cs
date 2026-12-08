
using GymMangmentSystem.Entities;
using GymMangmentSystem.Entities.Enums;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Trainers;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;

        public TrainerService(ITrainerRepository trainerRepository)
        {
            _trainerRepository = trainerRepository;
        }

        // Create Trainer
        public async Task<bool> CreateTrainerAsync(
            CreateTrainerViewModel createTrainer,
            CancellationToken ct = default)
        {
            if (await _trainerRepository.AnyAsync(
                t => t.Email == createTrainer.Email, ct))
                return false;

            if (await _trainerRepository.AnyAsync(
                t => t.phone == createTrainer.Phone, ct))
                return false;

            var trainer = new Trainer
            {
                Name = createTrainer.Name,
                Email = createTrainer.Email,
                phone = createTrainer.Phone,
                DateOfBirth = createTrainer.DateOfBirth,
                Gender = createTrainer.Gender,
                speciality = createTrainer.speciality,
                CreatedAt = DateTime.Now,

                adress = new Adress
                {
                    BuildingNumber = createTrainer.BuildingNumber,
                    street = createTrainer.Street,
                    city = createTrainer.City
                }
            };

            var result = await _trainerRepository.AddAsync(trainer, ct);

            return result > 0;
        }

        // Get All Trainers
        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(
            CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);

            return trainers.Select(t => new TrainerViewModel
            {
                Id = t.ID,
                Name = t.Name,
                Email = t.Email,
                Phone = t.phone,
                Gender = t.Gender.ToString(),
                Specialties = t.speciality.ToString(),
                Address = $"{t.adress.BuildingNumber} - {t.adress.street} - {t.adress.city}",
                CreatedAt = t.CreatedAt
            }).ToList();
        }

        // Get Trainer Details
        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(
            int id,
            CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);

            if (trainer == null)
                return null;

            return new TrainerDetailsViewModel
            {
                Id = trainer.ID,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.phone,
                Gender = trainer.Gender.ToString(),
                Specialties = ((int)trainer.speciality).ToString(),
                Address = $"{trainer.adress.BuildingNumber} - {trainer.adress.street} - {trainer.adress.city}",
                CreatedAt = trainer.CreatedAt,
                DateOfBirth = trainer.DateOfBirth,
                BuildingNumber = trainer.adress.BuildingNumber,
                Street = trainer.adress.street,
                City = trainer.adress.city
            };
        }

        // Update Trainer
        public async Task<bool> UpdateTrainerAsync(
            TrainerDetailsViewModel model,
            CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(model.Id, ct);

            if (trainer == null)
                return false;

            if (await _trainerRepository.AnyAsync(
                t => t.Email == model.Email && t.ID != model.Id, ct))
                return false;

            if (await _trainerRepository.AnyAsync(
                t => t.phone == model.Phone && t.ID != model.Id, ct))
                return false;

            if (!Enum.TryParse<Speciality>(
                model.Specialties, out var speciality))
                return false;

            trainer.Email = model.Email;
            trainer.phone = model.Phone;
            trainer.speciality = speciality;

            trainer.adress.BuildingNumber = model.BuildingNumber;
            trainer.adress.street = model.Street;
            trainer.adress.city = model.City;

            trainer.UpdateAt = DateTime.Now;

            var result = await _trainerRepository.UpdateAsync(trainer, ct);

            return result > 0;
        }


        // Delete Trainer
        public async Task<bool> DeleteTrainerAsync(
            int id,
            CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);

            if (trainer is null)
                return false;

            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }
    }
}