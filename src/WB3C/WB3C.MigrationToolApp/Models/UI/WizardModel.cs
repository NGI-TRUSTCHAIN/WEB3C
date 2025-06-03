using WB3C.MigrationToolApp.Models.Enums;
using WB3C.MigrationToolApp.Models.Interfaces;

namespace WB3C.MigrationToolApp.Models.UI
{
    public class WizardModel : IWizard
    {
        public int TotalSteps { get; set; }

        public int CurrentStep { get; private set; }

        public Dictionary<int, WizardStepModel> StepStates { get; private set; } = [];

        public WizardModel(Dictionary<int, WizardStepModel> _stepStates, int _currentStep)
        {
            TotalSteps = _stepStates.Count;
            CurrentStep = _currentStep;

            StepStates = _stepStates;
            
            StepStates[_currentStep].Status = StepStateEnum.ACTIVE;
        }

        public void GoToStep(int step)
        {
            if (step <= CurrentStep)
                CurrentStep = step;
        }

        public void GoToNext()
        {
            if (CurrentStep < TotalSteps)
            {
                CurrentStep++;
                StepStates[CurrentStep].Status = StepStateEnum.ACTIVE;
            }
        }

        public void GoToPrev()
        {
            if (CurrentStep > 1)
            {
                CurrentStep--;
                StepStates[CurrentStep].Status = StepStateEnum.ACTIVE;

                foreach (int key in StepStates.Keys.ToList())
                {
                    if(key != CurrentStep && StepStates[key].Status != StepStateEnum.COMPLETED)
                        StepStates[key].Status = StepStateEnum.DISABLED;
                }
            }
        }

        public void SetCurrentStepDisabled() => StepStates[CurrentStep].Status = StepStateEnum.DISABLED;

        public void SetCurrentStepCompleted() => StepStates[CurrentStep].Status = StepStateEnum.COMPLETED;

        public bool IsPreviousStepCompleted() => CurrentStep > 1 ? StepStates[CurrentStep - 1].Status == StepStateEnum.COMPLETED : IsFirtStep();

        public bool IsFirtStep() => CurrentStep == 1;

        public bool IsLastStep() => CurrentStep == TotalSteps;
    }
}
