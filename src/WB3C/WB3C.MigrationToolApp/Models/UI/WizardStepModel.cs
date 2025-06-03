using WB3C.MigrationToolApp.Models.Enums;

namespace WB3C.MigrationToolApp.Models.UI
{
    public class WizardStepModel
    {
        public required string Label { get; set; }
        public required StepStateEnum Status { get; set; }
    }
}
