using AutoMapper;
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
        private readonly IMapper _mapper;

        public TrainerService(IUnitOfWork unitOfWork,IMapper mapper)
        {
            this._unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public bool CreateTrainer(CreateTrainerViewModel createdTrainer)
        {
            try
            {
                if (IsEmailExists(createdTrainer.Email) || IsPhoneExists(createdTrainer.Phone) )
                {
                    return false;
                }
                var trainer = _mapper.Map<Trainer>(createdTrainer);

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
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public TrainerViewModel? GetTrainerDetails(int TrainerId)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            if (trainer is null) return null;
            return _mapper.Map<TrainerViewModel>(trainer);
        }

        public TrainerToUpdateViewModel? GetTrainerToUpdate(int TrainerId)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            if (trainer is null) return null;
            return _mapper.Map<TrainerToUpdateViewModel>(trainer);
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
                _mapper.Map(UpdatedTrainer,trainer);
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
