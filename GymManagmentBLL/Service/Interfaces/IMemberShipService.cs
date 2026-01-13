using System;

namespace GymManagmentBLL.Service.Interfaces
{
    public interface IMemberShipService
    {
        // الميثود المسؤولة عن إنشاء الاشتراك وتطبيق قواعد التاسك
        bool CreateMembership(int memberId, int planId);
    }
}