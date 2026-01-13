using GymManagmentBLL.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentPL.Controllers
{
    public class MemberPlanController : Controller
    {
        private readonly IMemberShipService _memberShipService;
        private readonly IMemberService _memberService;
        private readonly IPlanServicecs _planService;

        public MemberPlanController(IMemberShipService memberShipService, IMemberService memberService, IPlanServicecs planService)
        {
            _memberShipService = memberShipService;
            _memberService = memberService;
            _planService = planService;
        }

        [HttpGet]
        public IActionResult Create()
        {
            var members = _memberService.GetAllMember();
            ViewBag.Members = new SelectList(members, "Id", "Name");

            var plans = _planService.GetAllPlane(); // ضفنا حرف الـ e هنا عشان يطابق الـ Interface
            ViewBag.Plans = new SelectList(plans, "Id", "Name");

            return View();
        }

        [HttpPost]
        public IActionResult Create(int memberId, int planId)
        {
            var result = _memberShipService.CreateMembership(memberId, planId);

            if (result)
            {
                TempData["Success"] = "Membership Assigned Successfully!";
                return RedirectToAction("Index", "Home");
            }

            // في حالة الفشل نجهز الداتا تاني بنفس المسميات الصح
            ViewBag.Members = new SelectList(_memberService.GetAllMember(), "Id", "Name");
            ViewBag.Plans = new SelectList(_planService.GetAllPlane(), "Id", "Name");

            ModelState.AddModelError("", "Unable to assign plan. Check if member has an active plan.");
            return View();
        }
    }
}