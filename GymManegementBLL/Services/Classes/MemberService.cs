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
    internal class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IGenericRepository<Membership> _membershipRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IGenericRepository<HealthRecord> _healthRecordRepository;
        private readonly IGenericRepository<MemberSession> _memberSessionRepository;

        public MemberService(IGenericRepository<Member> memberRepository,
            IGenericRepository<Membership> membershipRepository,
            IPlanRepository planRepository,
            IGenericRepository<HealthRecord> healthRecordRepository,
            IGenericRepository<MemberSession> memberSessionRepository
            )
        {
            _memberRepository = memberRepository;
            this._membershipRepository = membershipRepository;
            this._planRepository = planRepository;
            this._healthRecordRepository = healthRecordRepository;
            this._memberSessionRepository = memberSessionRepository;
        }

        public bool CreateMember(CreateMemberViewModel createdmember)
        {
            try
            {
                //Check If Email Is Exists
                //Check If Phone Is Exists
                if (IsEmailExists(createdmember.Email) || IsPhoneExists(createdmember.Phone)) return false;

                //If Not Add Member And True If Added
                var member = new Member()
                {
                    Name = createdmember.Name,
                    Email = createdmember.Email,
                    Phone = createdmember.Phone,
                    Gender = createdmember.Gender,
                    DateOfBirth = createdmember.DateOfBirth,
                    Address = new Address()
                    {
                        BuildingNumber = createdmember.BuildingNumber,
                        City = createdmember.City,
                        Street = createdmember.Street

                    },
                    HealthRecord = new HealthRecord()
                    {
                        Height = createdmember.HealthRecordViewModel.Hight,
                        Weight = createdmember.HealthRecordViewModel.Weight,
                        BloodType = createdmember.HealthRecordViewModel.BloodType,
                        Note = createdmember.HealthRecordViewModel.Note

                    }

                };
            return _memberRepository.Add(member) > 0;

            }
            catch (Exception)
            {
                return false;
            }

        }

        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            var Members = _memberRepository.GetAll() ?? [];
            var MemberViewModels = Members.Select(X => new MemberViewModel
            {
                Id = X.Id,
                Name = X.Name,
                Email = X.Email,
                Phone = X.Phone,
                Photo = X.Photo,
                Gender = X.Gender.ToString()
            }
            );
            return MemberViewModels;

        }

        public MemberViewModel? GetMemberDetails(int MemberId)
        {
            var Member = _memberRepository.GetById( MemberId );
            if ( Member is null )  return null; 
            var ViewModel = new MemberViewModel()
            {
               Name = Member.Name,
               Email = Member.Email,
               Phone = Member.Phone,
               Photo = Member.Photo,
               Gender= Member.Gender.ToString(),
               DateOfBirth = Member.DateOfBirth.ToShortDateString(),
               Address = $"{Member.Address.BuildingNumber}-{Member.Address.Street}-{Member.Address.City}",

            };
            //Active Membership
            var ActiveMemberShip = _membershipRepository.GetAll(X=> X.MemberId == MemberId && X.Status=="Active").FirstOrDefault();
            if ( ActiveMemberShip is not null)
            {
                ViewModel.MembershipStartDate = ActiveMemberShip.CreatedAt.ToShortDateString();
                ViewModel.MembershipEndDate = ActiveMemberShip.EndDate.ToShortDateString();
                var Plan = _planRepository.GetById(ActiveMemberShip.PlanId);
                ViewModel.PlanName = Plan?.Name;
            }
            return ViewModel;
        }

        public HealthRecordViewModel? GetMemberHealthRecordDetails(int MemberId)
        {
            var MemberHealthRecord = _healthRecordRepository.GetById( MemberId );
            if ( MemberHealthRecord is null ) return null;
            return new HealthRecordViewModel()
            {
                BloodType = MemberHealthRecord.BloodType,
                Hight = MemberHealthRecord.Height,
                Weight = MemberHealthRecord.Weight,
                Note = MemberHealthRecord.Note
            };
        }

        public MemberToUpdateViewModel? GetMemberToUpdate(int MemberId)
        {
            var Member = _memberRepository.GetById( MemberId );
            if ( Member is null ) return null;
            return new MemberToUpdateViewModel()
            {
                Name = Member.Name,
                Photo = Member.Photo,
                Email = Member.Email,
                Phone = Member.Phone,
                BuildingNumber = Member.Address.BuildingNumber,
                Street = Member.Address.Street,
                City = Member.Address.City
            };
        }

        public bool RemoveMember(int MemberId)
        {
            var Member = _memberRepository.GetById(MemberId);
            if ( Member is null ) return false;
            var HasActiveMemberSessions = _memberSessionRepository.GetAll(X=>X.MemberId == MemberId&& X.Session.StartDate>DateTime.Now).Any();
            if ( HasActiveMemberSessions ) return false;
            var MemberShips = _membershipRepository.GetAll(X => X.MemberId == MemberId);
            try
            {
                if (MemberShips.Any())
                {
                    foreach (var MemberShip in MemberShips) 
                    { 
                        _membershipRepository.Delete(MemberShip);
                    }

                }
                return _memberRepository.Delete(Member)>0;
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
                if (IsEmailExists(UpdatedMember.Email) || IsPhoneExists(UpdatedMember.Phone)) return false;

                var Member = _memberRepository.GetById(Id);
                if ( Member is null ) return false;
                Member.Email = UpdatedMember.Email;
                Member.Phone = UpdatedMember.Phone;
                Member.Address.BuildingNumber = UpdatedMember.BuildingNumber;
                Member.Address.Street=UpdatedMember.Street;
                Member.Address.City=UpdatedMember.City;
                Member.UpdatedAt= DateTime.Now;
                return _memberRepository.Update( Member ) > 0;



            }
            catch 
            {

                return false;
            }
        }

        #region Helper Methods
        private bool IsEmailExists(string email)
        {
            return _memberRepository.GetAll(X=>X.Email == email).Any();
        }
        private bool IsPhoneExists(string phone)
        {
            return _memberRepository.GetAll(X => X.Phone == phone).Any();
        }
        #endregion
    }
}
