using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;

namespace TestAppDiplom.Services
{
    public class UserSessionService : IUserSessionService
    {
        public int CurrentUserId { get; set; } = 1;
        public User? CurrentUser { get; set; }
        public bool IsAuthenticated => CurrentUser != null;

        public void SignIn(User user)
        {
            CurrentUser = user;
            CurrentUserId = user.Id;
        }

        public void SignOut()
        {
            CurrentUser = null;
            CurrentUserId = 1;
        }
    }
}
