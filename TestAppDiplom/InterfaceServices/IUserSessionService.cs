using TestAppDiplom.Classes;

namespace TestAppDiplom.InterfaceServices
{
    public interface IUserSessionService
    {
        int CurrentUserId { get; set; }
        User? CurrentUser { get; set; }
        bool IsAuthenticated { get; }
        void SignIn(User user);
        void SignOut();
    }
}
