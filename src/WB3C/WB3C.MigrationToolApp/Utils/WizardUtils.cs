using Microsoft.Extensions.Localization;
using WB3C.Common.DTOS;
using WB3C.MigrationToolApp.LanguageLocalizations;
using WB3C.MigrationToolApp.Models.Enums;
using WB3C.MigrationToolApp.Models.UI;

namespace WB3C.MigrationToolApp.Utils
{
    public static class WizardUtils
    {
        public static Dictionary<int, WizardStepModel> GetBaseStepper(IStringLocalizer<Resource> localizer)
        {
            return new Dictionary<int, WizardStepModel>
            {
                { 1, new WizardStepModel() { Label = localizer["WizardStepOneLabel"], Status = StepStateEnum.DISABLED } },
                { 2, new WizardStepModel() { Label = localizer["WizardStepTwoLabel"], Status = StepStateEnum.DISABLED } },
                { 3, new WizardStepModel() { Label = localizer["WizardStepThreeLabel"], Status = StepStateEnum.DISABLED } },
                { 4, new WizardStepModel() { Label = localizer["WizardStepFourLabel"], Status = StepStateEnum.DISABLED } },
                { 5, new WizardStepModel() { Label = localizer["WizardStepFiveLabel"], Status = StepStateEnum.DISABLED } }
            };
        }
        public static StepStateEnum GetStepStatusForStepOne(DuplicationRequestDTO userRequest)
        {
            if (String.IsNullOrEmpty(userRequest.SourceNFTTransaction) 
                || String.IsNullOrEmpty(userRequest.SourceNFTTransactionUrl))
                return StepStateEnum.DISABLED;
            return StepStateEnum.COMPLETED;
        }

        public static StepStateEnum GetStepStatusForStepTwo(DuplicationRequestDTO userRequest)
        {
            if (String.IsNullOrEmpty(userRequest.SourceNFTName) ||
                String.IsNullOrEmpty(userRequest.SourceNFTAssetId) ||
                String.IsNullOrEmpty(userRequest.SourceNFTUnitName) ||
                String.IsNullOrEmpty(userRequest.SourceNFTSender) ||
                String.IsNullOrEmpty(userRequest.SourceNFTReceiver))
                return StepStateEnum.DISABLED;

            return StepStateEnum.COMPLETED;
        }

        public static StepStateEnum GetStepStatusForStepThree(DuplicationRequestDTO userRequest)
        {
            if (userRequest.DestinationChainId == null)
                return StepStateEnum.DISABLED;

            return StepStateEnum.COMPLETED;
        }

        public static StepStateEnum GetStepStatusForStepFour(DuplicationRequestDTO userRequest)
        {
            if (String.IsNullOrEmpty(userRequest.UserNameCompany) 
                || String.IsNullOrEmpty(userRequest.UserEmail))
                return StepStateEnum.DISABLED;
            return StepStateEnum.COMPLETED;
        }

        public static StepStateEnum GetStepStatusForStepFive(DuplicationRequestDTO userRequest)
        {
            if (string.IsNullOrEmpty(userRequest.DestinationNFTTransaction) ||
                string.IsNullOrEmpty(userRequest.DestinationNFTUrl) ||
                userRequest.DestinationNFTState == null ||
                !string.IsNullOrEmpty(userRequest.DestinationNFTError))
                return StepStateEnum.DISABLED;

            return StepStateEnum.COMPLETED;
        }

        public static bool IsStepperCompleted(Dictionary<int, WizardStepModel> stepper) => stepper.Count > 1 && stepper.Take(stepper.Count - 1).All(step => step.Value.Status == StepStateEnum.COMPLETED);
    }
}
