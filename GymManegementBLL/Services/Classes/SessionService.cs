using AutoMapper;
using GymManagementSystemBLL.ViewModels.SessionViewModels;
using GymManegementBLL.Services.Interfaces;
using GymManegementBLL.ViewModels.SessionViewModels;
using GymManegementDAL.Entities;
using GymManegementDAL.Repositories.Classes;
using GymManegementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManegementBLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

  

        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var sessions = _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategory();
            if (!sessions.Any()) return [];
            //return sessions.Select(S => new SessionViewModel()
            //{
            //    Id = S.Id,
            //    Discribtion = S.Discribtion,
            //    StartDate = S.StartDate,
            //    EndDate = S.EndDate,    
            //    Capacity = S.Capacity,
            //    TrainerName = S.SessionTrainer.Name,
            //    CategoryName = S.SessionCategory.CategoryName,
            //    AvailableSlots = S.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(S.Id)
            //});

            var MappedSessions = _mapper.Map<IEnumerable<Session> , IEnumerable<SessionViewModel>>(sessions);
            foreach(var session in MappedSessions)
            {
                session.AvailableSlots = session.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id);
            }
            return MappedSessions;

        }

        public SessionViewModel? GetSessionById(int sessionId)
        {
            var session = _unitOfWork.SessionRepository.GetSessionWithTrainerAndCategory(sessionId);
            if (session == null) return null;
            //return new SessionViewModel()
            //{
               
            //    Discribtion = session.Discribtion,
            //    StartDate = session.StartDate,
            //    EndDate = session.EndDate,
            //    Capacity = session.Capacity,
            //    TrainerName = session.SessionTrainer.Name,
            //    CategoryName = session.SessionCategory.CategoryName,
            //    AvailableSlots = session.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id)
            //};

            var MappedSession = _mapper.Map<Session, SessionViewModel>(session);
            MappedSession.AvailableSlots = MappedSession.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(MappedSession.Id);
            return MappedSession;
        }

        public bool CreateSession(CreateSessionViewModel CreateSession)
        {
            try
            {
                if (!IsTrainerExists(CreateSession.TrainerId)) return false;
                if (!IsCategoryExists(CreateSession.CategoryId)) return false;
                if (!IsDateTimeValid(CreateSession.StartDate, CreateSession.EndDate)) return false;
                if (CreateSession.Capacity > 25 || CreateSession.Capacity < 0) return false;
                var SessionEntity = _mapper.Map<Session>(CreateSession);
                _unitOfWork.GetRepository<Session>().Add(SessionEntity);
                return _unitOfWork.SaveChanges() > 0;

            }
            catch (Exception ex)
            {

                Console.WriteLine($"Create Session Failed : {ex}");
                return false;
            }


        }

        public UpdateSessionViewModel? GetSessionToUpdate(int sessionId)
        {
            var  Session = _unitOfWork.SessionRepository.GetById(sessionId);
            if(!IsSessionAvailableForUpdating(Session!)) return null;
            return _mapper.Map<UpdateSessionViewModel>(Session);

        }

        public bool UpdateSession(UpdateSessionViewModel UpdatedSession, int sessionId)
        {
            try
            {
                var Session = _unitOfWork.SessionRepository.GetById(sessionId);
                if(!IsSessionAvailableForUpdating(Session!))  return false; 
                if (!IsTrainerExists(sessionId)) return false;
                if (!IsDateTimeValid(UpdatedSession.StartDate,UpdatedSession.EndDate)) return false ;
                _mapper.Map(UpdatedSession,Session);
                Session.UpdatedAt = DateTime.Now;
                return _unitOfWork.SaveChanges()>0;

            }
            catch (Exception ex)
            {

                Console.WriteLine($"Update Session Failed : {ex}");
                return false ;
            }
        }

        public bool RemoveSession(int sessionId)
        {
            try
            {
                var Session = _unitOfWork.SessionRepository.GetById(sessionId);
                if(!IsSessionAvailableForRemoving(Session!)) return false;
                _unitOfWork.SessionRepository.Delete(Session!);
                return _unitOfWork.SaveChanges()>0;


            }
            catch (Exception ex)
            {

                Console.WriteLine($"Update Session Failed : {ex}");
                return false;
            }
        }

        IEnumerable<TrainerSelectViewModel> ISessionService.GetTrainersForDropDown()
        {
            var trainers = _unitOfWork.GetRepository<Trainer>().GetAll();
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }

        IEnumerable<CategorySelectViewModel> ISessionService.GetCategoriesForDropDown()
        {
            var categories = _unitOfWork.GetRepository<Category>().GetAll();
            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(categories);
        }


        #region Helper Method

        private bool IsSessionAvailableForUpdating (Session session)
        {
            if (session is null ) return false;
            if(session.EndDate <  DateTime.Now) return false;
            if (session.StartDate <= DateTime.Now) return false; 
            var HasAvtiveBooking = _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id) >0;
            if (HasAvtiveBooking) return false;
            return true;

        }

        private bool IsSessionAvailableForRemoving(Session session)
        {
            if (session is null) return false;
            if (session.StartDate <= DateTime.Now && session.EndDate > DateTime.Now) return false;
            if (session.StartDate > DateTime.Now) return false;
            var HasAvtiveBooking = _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id) > 0;
            if (HasAvtiveBooking) return false;
            return true;

        }
        private bool IsTrainerExists(int TrainerId)
        {
            return _unitOfWork.GetRepository<Trainer>().GetById(TrainerId) is not null;
        }

        private bool IsCategoryExists(int CategoryId)
        {
            return _unitOfWork.GetRepository<Category>().GetById(CategoryId) is not null;
        }

        private bool IsDateTimeValid(DateTime StartDate, DateTime EndDate)
        {
            return StartDate < EndDate;
        }

        




        #endregion
    }
}
