using AutoMapper;
using GymManegementBLL.Services.Interfaces;
using GymManegementBLL.ViewModels.MemberViewModels;
using GymManegementDAL.Entities;
using GymManegementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManegementBLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MemberService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public bool CreateMember(CreateMemberViewModel createdmember)
        {
            try
            {
                //Check If Email Is Exists
                //Check If Phone Is Exists
                if (IsEmailExists(createdmember.Email) || IsPhoneExists(createdmember.Phone)) return false;

                //If Not Add Member And True If Added
                var member = _mapper.Map<Member>(createdmember);

                
                _unitOfWork.GetRepository<Member>().Add(member);
                return _unitOfWork.SaveChanges() > 0;

            }
            catch (Exception)
            {
                return false;
            }

        }

        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            var Members = _unitOfWork.GetRepository<Member>().GetAll() ?? [];
            var MemberViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(Members);
            return MemberViewModels;

        }

        public MemberViewModel? GetMemberDetails(int MemberId) 
        {
            var Member = _unitOfWork.GetRepository<Member>().GetById( MemberId );
            if ( Member is null )  return null; 
            var ViewModel = _mapper.Map<MemberViewModel>( Member );
            //Active Membership
            var ActiveMemberShip = _unitOfWork.GetRepository<Membership>().GetAll(X=> X.MemberId == MemberId && X.Status=="Active").FirstOrDefault();
            if ( ActiveMemberShip is not null)
            {
                ViewModel.MembershipStartDate = ActiveMemberShip.CreatedAt.ToShortDateString();
                ViewModel.MembershipEndDate = ActiveMemberShip.EndDate.ToShortDateString();
                var Plan = _unitOfWork.GetRepository<Plan>().GetById(ActiveMemberShip.PlanId);
                ViewModel.PlanName = Plan?.Name;
            }
            return ViewModel;
        }

        public HealthRecordViewModel? GetMemberHealthRecordDetails(int MemberId)
        {
            var MemberHealthRecord = _unitOfWork.GetRepository<HealthRecord>().GetById( MemberId );
            if ( MemberHealthRecord is null ) return null;

            return _mapper.Map<HealthRecordViewModel>( MemberHealthRecord );
            
        }

        public MemberToUpdateViewModel? GetMemberToUpdate(int MemberId)
        {
            var Member = _unitOfWork.GetRepository<Member>().GetById( MemberId );
            if ( Member is null ) return null;
            return _mapper.Map<MemberToUpdateViewModel>( Member );
            
        }

        public bool RemoveMember(int MemberId)
        {
            var MemberRepo = _unitOfWork.GetRepository<Member>();
            var MembershipRepo = _unitOfWork.GetRepository<Membership>();
            var Member = MemberRepo.GetById(MemberId);
            if ( Member is null ) return false;
            var SessionIds = _unitOfWork.GetRepository<MemberSession>().GetAll(X=>X.MemberId == MemberId)
                .Select(x=>x.SessionId);
            var HasFutureSessions = _unitOfWork.GetRepository<Session>().GetAll(
                X=> SessionIds.Contains(X.Id) && X.StartDate > DateTime.Now).Any();
            if (HasFutureSessions) return false;
            var MemberShips = MembershipRepo.GetAll(X => X.MemberId == MemberId);
            try
            {
                if (MemberShips.Any())
                {
                    foreach (var MemberShip in MemberShips) 
                    {
                        MembershipRepo.Delete(MemberShip);
                    }

                }
                 MemberRepo.Delete(Member);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch 
            {

                return false;
            }
        }

        public bool UpdateMemberDetails(int Id, MemberToUpdateViewModel UpdatedMember)
        {
            try
            {
                var EmailExists = _unitOfWork.GetRepository<Member>()
                    .GetAll(X => X.Email == UpdatedMember.Email && X.Id != Id);
                var PhoneExists = _unitOfWork.GetRepository<Member>()
                    .GetAll(X => X.Phone == UpdatedMember.Phone && X.Id != Id);
                if (EmailExists.Any() || PhoneExists.Any()) return false;
                var Repo = _unitOfWork.GetRepository<Member>();
                var Member = Repo.GetById(Id);
                if ( Member is null ) return false;
                _mapper.Map(UpdatedMember, Member);
                Repo.Update( Member ) ;
                return _unitOfWork.SaveChanges() > 0;



            }
            catch 
            {

                return false;
            }
        }

        #region Helper Methods
        private bool IsEmailExists(string email)
        {
            return _unitOfWork.GetRepository<Member>().GetAll(X=>X.Email == email).Any();
        }
        private bool IsPhoneExists(string phone)
        {
            return _unitOfWork.GetRepository<Member>().GetAll(X => X.Phone == phone).Any();
        }
        #endregion
    }
}
