using GymManagmentBLL.Service.Interfaces;
using GymManagmentDAL.Entities;
using GymManagmentDAL.REpostitory.Interfaces; // تأكدي إن السبيلنج REpostitory صح عندك
using System;
using System.Linq;

namespace GymManagmentBLL.Service.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MemberShipService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public bool CreateMembership(int memberId, int planId)
        {
            // 1. استخدام GetRepository بدلاً من Repository
            var member = _unitOfWork.GetRepository<Member>().GetById(memberId);
            var plan = _unitOfWork.GetRepository<Plane>().GetById(planId);

            if (member == null || plan == null || !plan.IsActive)
            {
                return false;
            }

            // 2. التحقق من وجود اشتراك نشط
            var hasActive = _unitOfWork.GetRepository<MemberShip>()
                .GetAll()
                .Any(ms => ms.MemberID == memberId && ms.EndDate > DateTime.Now);

            if (hasActive) return false;

            // 3. حساب التاريخ تلقائياً بناءً على أيام الخطة
            DateTime startDate = DateTime.Now;
            DateTime calculatedEndDate = startDate.AddDays(plan.DurationDays);

            var newMembership = new MemberShip
            {
                MemberID = memberId,
                PlaneId = planId,
                CreatedAt = startDate,
                EndDate = calculatedEndDate,
                UpdatedAt = startDate
            };

            // 4. إضافة الاشتراك الجديد
            _unitOfWork.GetRepository<MemberShip>().Add(newMembership);

            // 5. استخدام SaveChange بدلاً من Complete
            return _unitOfWork.SaveChange() > 0;
        }
    }
}