using GestionUtilisateurs.Services;

namespace GestionUtilisateurs.Controllers
{
    public class UserController(UserServiceImplement userServiceImplement)
    {
        private UserServiceImplement _userServiceImplement = userServiceImplement;
        private int _action;
        public int Action
        {
            get => _action;
            set => _action = value;
        }

        private bool running = false;
        public bool Running
        {
            get => running;
            set => running = value;
        }


    }
}
