using App.Infrastructure.Service;

namespace App.UI.Factory
{
    public interface IUIFactory : IService
    {
        void CreateLobbyMainMenu();
        void CreateUIRoot();
    }
}