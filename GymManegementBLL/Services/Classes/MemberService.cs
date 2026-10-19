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
        private readonly IUnitOfWork _unitOfWork;

        public MemberService(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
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
            var Member = _unitOfWork.GetRepository<Member>().GetById( MemberId );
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
            var Member = _unitOfWork.GetRepository<Member>().GetById( MemberId );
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
            var MemberRepo = _unitOfWork.GetRepository<Member>();
            var MembershipRepo = _unitOfWork.GetRepository<Membership>();
            var Member = MemberRepo.GetById(MemberId);
            if ( Member is null ) return false;
            var HasActiveMemberSessions = _unitOfWork.GetRepository<MemberSession>().GetAll(X=>X.MemberId == MemberId&& X.Session.StartDate>DateTime.Now).Any();
            if ( HasActiveMemberSessions ) return false;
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
                if (IsEmailExists(UpdatedMember.Email) || IsPhoneExists(UpdatedMember.Phone)) return false;
                var Repo = _unitOfWork.GetRepository<Member>();
                var Member = Repo.GetById(Id);
                if ( Member is null ) return false;
                Member.Email = UpdatedMember.Email;
                Member.Phone = UpdatedMember.Phone;
                Member.Address.BuildingNumber = UpdatedMember.BuildingNumber;
                Member.Address.Street=UpdatedMember.Street;
                Member.Address.City=UpdatedMember.City;
                Member.UpdatedAt= DateTime.Now;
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
