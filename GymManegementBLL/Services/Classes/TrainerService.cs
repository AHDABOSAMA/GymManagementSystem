using GymManegementBLL.Services.Interfaces;
using GymManegementBLL.ViewModels.TrainerViewModels;
using GymManegementDAL.Entities;
using GymManegementDAL.Entities.Enums;
using GymManegementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManegementBLL.Services.Classes
{
    internal class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrainerService(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }
        public bool CreateTrainer(CreateTrainerViewModel createdTrainer)
        {
            try
            {
                if (IsEmailExists(createdTrainer.Email) || IsPhoneExists(createdTrainer.Phone) )
                {
                    return false;
                }
                var trainer = new Trainer()
                {
                    Name = createdTrainer.Name,
                    Email = createdTrainer.Email,
                    Phone = createdTrainer.Phone,
                    DateOfBirth = createdTrainer.DateOfBirth,
                    Address = new Address()
                    {
                        BuildingNumber = createdTrainer.BuildingNumber,
                        Street = createdTrainer.Street,
                        City = createdTrainer.City
                    },
                    Specialties = createdTrainer.Specialties
                };

                _unitOfWork.GetRepository<Trainer>().Add(trainer);
                return _unitOfWork.SaveChanges() > 0;

            }
            catch 
            {

                return false;
            }
        }

        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
            var trainers = _unitOfWork.GetRepository<Trainer>().GetAll();
            if (trainers is null || !trainers.Any()) return [];
            return trainers.Select(T => new TrainerViewModel()
            {
                Id = T.Id,
                Name = T.Name,
                Email = T.Email,
                Phone = T.Phone,
                Specialties = T.Specialties.ToString(),
                

            });
        }

        public TrainerViewModel? GetTrainerDetails(int TrainerId)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            if (trainer is null) return null;
            return new TrainerViewModel()
            {
                
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialties = trainer.Specialties.ToString(),
                DateOfBirth = trainer.DateOfBirth.ToShortDateString(),
                Address = $"{trainer.Address.BuildingNumber}, {trainer.Address.Street}, {trainer.Address.City}",
   
            };
        }

        public TrainerToUpdateViewModel? GetTrainerToUpdate(int TrainerId)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            if (trainer is null) return null;
            return new TrainerToUpdateViewModel()
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialties = trainer.Specialties,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City
            };
        }

        public bool RemoveTrainer(int TrainerId)
        {
            var Repo = _unitOfWork.GetRepository<Trainer>();
            var Trainer = Repo.GetById(TrainerId);
            if (Trainer is null || HasActiveSession(TrainerId)) return false;
            Repo.Delete(Trainer);
            return _unitOfWork.SaveChanges() > 0;

        }

        public bool UpdateTrainerDetails(int Id, TrainerToUpdateViewModel UpdatedTrainer)
        {
            try
            {
                if (IsEmailExists(UpdatedTrainer.Email) || IsPhoneExists(UpdatedTrainer.Phone)) return false;
                var repo = _unitOfWork.GetRepository<Trainer>();
                var trainer = repo.GetById(Id);
                if (trainer is null) return false;
                trainer.Name = UpdatedTrainer.Name;
                trainer.Email = UpdatedTrainer.Email;
                trainer.Phone = UpdatedTrainer.Phone;
                trainer.Specialties = UpdatedTrainer.Specialties;
                trainer.Address.BuildingNumber = UpdatedTrainer.BuildingNumber;
                trainer.Address.Street = UpdatedTrainer.Street;
                trainer.Address.City = UpdatedTrainer.City;
                trainer.UpdatedAt = DateTime.Now;
                repo.Update(trainer);
                return _unitOfWork.SaveChanges() > 0;

            }
            catch 
            {
                return false;
            }
        }

        #region Helper Method
        private bool IsEmailExists(string email)
        {
            return _unitOfWork.GetRepository<Trainer>().GetAll(X => X.Email == email).Any();
        }
        private bool IsPhoneExists(string phone)
        {
            return _unitOfWork.GetRepository<Trainer>().GetAll(X => X.Phone == phone).Any();
        }

        private bool HasActiveSession(int Id)
        {
            var ActiveSessions = _unitOfWork.GetRepository<Session>().GetAll(S=> S.TrainerId == Id && S.StartDate > DateTime.Now).Any();
            return ActiveSessions;
        }
        #endregion
    }
}
