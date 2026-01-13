using GymManagmentBLL.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentPL.Controllers
{
    public class MemberSessionController : Controller
    {
        private readonly IMemberSessionService _memberSessionService;
        private readonly IMemberService _memberService;
        private readonly ISessionService _sessionService; // تم تعديل الاسم ليتطابق مع الـ Interface الجديد

        public MemberSessionController(IMemberSessionService memberSessionService,
                                       IMemberService memberService,
                                       ISessionService sessionService)
        {
            _memberSessionService = memberSessionService;
            _memberService = memberService;
            _sessionService = sessionService;
        }

        [HttpGet]
        public IActionResult Book()
        {
            ViewBag.Members = new SelectList(_memberService.GetAllMember(), "Id", "Name");

            // تم التعديل لـ GetAllSessions() بناءً على ملف الـ Interface اللي بعتيه
            var sessions = _sessionService.GetAllSessions();
            ViewBag.Sessions = new SelectList(sessions, "Id", "Description");

            return View();
        }

        [HttpPost]
        public IActionResult Book(int memberId, int sessionId)
        {
            var resultMessage = _memberSessionService.BookSession(memberId, sessionId);

            if (resultMessage == "Booking created successfully.")
            {
                TempData["Success"] = resultMessage;
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", resultMessage);

            ViewBag.Members = new SelectList(_memberService.GetAllMember(), "Id", "Name");
            // تم التعديل هنا أيضاً لـ GetAllSessions()
            ViewBag.Sessions = new SelectList(_sessionService.GetAllSessions(), "Id", "Description");

            return View();
        }
    }
}