using Microsoft.AspNetCore.Mvc;
using GymManegementBLL.Services.Interfaces;

namespace GymManagementPL.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;


        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        #region Get All Members
        public ActionResult Index()
        {
            var members = _memberService.GetAllMembers();
            return View(members);
        }
        #endregion

        #region Get Member Data
        public ActionResult MemberDetails(int id)
        {
            if(id <= 0)
                return RedirectToAction(nameof(Index));
            var Member = _memberService.GetMemberDetails(id);
            if(Member is null)
                return RedirectToAction(nameof(Index));
            return View(Member);
        }

        public ActionResult HealthRecordDetails(int id)
        {
            if(id <= 0)
                return RedirectToAction(nameof(Index));
            var HealthRecord = _memberService.GetMemberHealthRecordDetails(id);
            if (HealthRecord is null)
                return RedirectToAction(nameof(Index));
            return View(HealthRecord);
        }
        #endregion
    }
}
