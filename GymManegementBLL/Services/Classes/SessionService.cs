using GymManegementBLL.Services.Interfaces;
using GymManegementBLL.ViewModels.SessionViewModels;
using GymManegementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManegementBLL.Services.Classes
{
    internal class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SessionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var sessions = _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategory();
            if (!sessions.Any()) return [];
            return sessions.Select(S => new SessionViewModel()
            {
                Id = S.Id,
                Discribtion = S.Discribtion,
                StartDate = S.StartDate,
                EndDate = S.EndDate,    
                Capacity = S.Capacity,
                TrainerName = S.SessionTrainer.Name,
                CategoryName = S.SessionCategory.CategoryName,
                AvailableSlots = S.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(S.Id)
            });

        }
    }
}
