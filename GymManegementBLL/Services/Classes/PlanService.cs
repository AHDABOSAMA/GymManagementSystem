using AutoMapper;
using GymManegementBLL.Services.Interfaces;
using GymManegementBLL.ViewModels.PlanViewModels;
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
    internal class PlanService : IPlanService
    {
        

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PlanService(IUnitOfWork UnitOfWork , IMapper mapper)
        {
            _unitOfWork = UnitOfWork;
            _mapper = mapper;
        }

        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var plans = _unitOfWork.GetRepository<Plan>().GetAll();
            if (plans is null || !plans.Any()) return [];
            var PlanViewModels = _mapper.Map<IEnumerable <PlanViewModel>>(plans);
            return PlanViewModels;
        }

        public PlanViewModel? GetPlanById(int PlanId)
        {
            var Plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
            return _mapper.Map<PlanViewModel>(Plan);
        }

        public UpdatePlanViewModel? GetPlanToUpdate(int PlanId)
        {
            var Plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (Plan is null || Plan.IsActive == false || HasActiveMemberships(PlanId)) return null;
            return _mapper.Map<UpdatePlanViewModel>(Plan);

        }

        public bool ToggleStatus(int PlanId)
        {
            var Repo = _unitOfWork.GetRepository<Plan>();
            var Plan = Repo.GetById(PlanId);
            if (Plan is null || HasActiveMemberships(PlanId)) return false;
            Plan.IsActive = Plan.IsActive == true ? false : true;
            Plan.UpdatedAt = DateTime.Now;
            try
            {
                Repo.Update(Plan);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }

        }

        public bool UpdatePlan(int PlanId, UpdatePlanViewModel UpdatedPlan)
        {
            try
            {
                var Plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
                if (Plan is null || HasActiveMemberships(PlanId)) return false;
                Plan = _mapper.Map(UpdatedPlan, Plan);
                _unitOfWork.GetRepository<Plan>().Update(Plan);
                return _unitOfWork.SaveChanges() > 0;

            }
            catch 
            {

                return false;
            }
        }
        #region Helper Methods
        private bool HasActiveMemberships(int PlanId)
        {
            var Activememberships = _unitOfWork.GetRepository<Membership>()
                .GetAll(X => X.PlanId == PlanId && X.Status == "Active");
            return Activememberships.Any();
        }
        #endregion
    }
}
