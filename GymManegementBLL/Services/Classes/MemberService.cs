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

        public MemberService(IGenericRepository<Member> memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public bool CreateMember(CreateMemberViewModel createdmember)
        {
            try
            {
                //Check If Email Is Exists
                var emailExists = _memberRepository.GetAll(X => X.Email == createdmember.Email).Any();
                //Check If Phone Is Exists
                var phoneExists = _memberRepository.GetAll(X => X.Phone == createdmember.Phone).Any();
                if (emailExists || phoneExists) return false;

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
    }
}
