using GymManagmentBLL.Service.Interfaces;
using GymManagmentDAL.Entities;
using GymManagmentDAL.REpostitory.Interfaces; // التأكد من دقة هذا المسار في مشروعك
using System;
using System.Linq;

namespace GymManagmentBLL.Service.Classes
{
    public class MemberSessionService : IMemberSessionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MemberSessionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public string BookSession(int memberId, int sessionId)
        {
            // 1. Validate Session existence and date (Rule: Booking for future sessions only)
            var session = _unitOfWork.GetRepository<Session>().GetById(sessionId);

            if (session == null)
                return "Session not found.";

            if (session.StartDate <= DateTime.Now)
                return "Cannot book a session that has already started or finished.";

            // 2. Validate active membership (Rule: Member must have an Active membership)
            var hasActiveMembership = _unitOfWork.GetRepository<MemberShip>()
                .GetAll()
                .Any(ms => ms.MemberID == memberId && ms.EndDate > DateTime.Now);

            if (!hasActiveMembership)
                return "Booking rejected. You must have an active membership to book a session.";

            // 3. Check Session Capacity (Rule: Session must have available capacity)
            var currentBookingsCount = _unitOfWork.GetRepository<MemberSession>()
                .GetAll()
                .Count(ms => ms.SessionId == sessionId);

            if (currentBookingsCount >= session.Capacty)
                return "Booking rejected. This session is full.";

            // 4. Prevent duplicate booking (Rule: Member cannot book the same session twice)
            var isAlreadyBooked = _unitOfWork.GetRepository<MemberSession>()
                .GetAll()
                .Any(ms => ms.MemberId == memberId && ms.SessionId == sessionId);

            if (isAlreadyBooked)
                return "You have already booked this session.";

            // 5. Process the booking
            var booking = new MemberSession
            {
                MemberId = memberId,
                SessionId = sessionId,
                CreatedAt = DateTime.Now,
                ISAttended = false // Set to false by default as per task requirements
            };

            _unitOfWork.GetRepository<MemberSession>().Add(booking);

            // 6. Save changes using your specific SaveChange() method
            if (_unitOfWork.SaveChange() > 0)
            {
                return "Booking created successfully.";
            }

            return "An error occurred while processing your booking.";
        }
    }
}