namespace WB3C.MigrationToolApp.Models.Interfaces
{
    public interface IWizard
    {
        Boolean IsPreviousStepCompleted();
        Boolean IsFirtStep();
        Boolean IsLastStep();
        void SetCurrentStepDisabled();
        void SetCurrentStepCompleted();
        void GoToStep(int step);
        void GoToPrev();
        void GoToNext();
    }
}
