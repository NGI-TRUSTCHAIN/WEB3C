using WB3C.MigrationToolApp.Models;

namespace WB3C.MigrationToolApp.Services
{
    public class UserWizardStateService
    {
        public UserWizardModel CurrentState { get; private set; } = new();

        public event Action? OnStateChanged;

        public void SetState(UserWizardModel newState)
        {
            CurrentState = newState;
            NotifyStateHasChanged();
        }

        public void ClearState()
        {
            CurrentState = new UserWizardModel();
            NotifyStateHasChanged();
        }

        private void NotifyStateHasChanged() => OnStateChanged?.Invoke();
    }
}
