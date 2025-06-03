using System.ComponentModel.DataAnnotations;
using WB3C.MigrationToolApp.LanguageLocalizations;

namespace WB3C.MigrationToolApp.Models.Forms
{
    public class PaymentDataForm
    {
        [Required(ErrorMessageResourceType = typeof(Resource), ErrorMessageResourceName = "IdentifierRequired")]
        public string? NameCompanyName { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resource), ErrorMessageResourceName = "IdentifierRequired")]
        [EmailAddress(ErrorMessageResourceType = typeof(Resource), ErrorMessageResourceName = "InvalidEmailFormat")]
        public string? Email { get; set; }
    }
}
