namespace GymManagmentBLL.Service.Interfaces
{
    public interface IMemberSessionService
    {
        // ميثود الحجز اللي هترجع رسالة بنتيجة العملية (نجاح أو سبب الرفض)
        string BookSession(int memberId, int sessionId);
    }
}