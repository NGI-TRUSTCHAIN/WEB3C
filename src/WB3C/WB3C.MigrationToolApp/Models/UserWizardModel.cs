using WB3C.Common.DTOS;
using WB3C.MigrationToolApp.Models.UI;

namespace WB3C.MigrationToolApp.Models
{
    public class UserWizardModel
    {
        public DuplicationRequestDTO? DuplicationRequest { get; set; }
        public List<SelectOptionModel<ChainClientDTO>>? DestinationBlockchains { get; set; }
    }
}
