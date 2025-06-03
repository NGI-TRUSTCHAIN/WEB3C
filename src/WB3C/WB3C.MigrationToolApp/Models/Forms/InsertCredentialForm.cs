using System.ComponentModel.DataAnnotations;
using WB3C.MigrationToolApp.LanguageLocalizations;

namespace WB3C.MigrationToolApp.Models.Forms
{
    public class InsertCredentialForm : IValidatableObject
    {
        [Required(ErrorMessageResourceType = typeof(Resource), ErrorMessageResourceName = "IdentifierRequired")]
        public string SourceCredential { get; set; }

        public string BadgeUrl { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!String.IsNullOrWhiteSpace(BadgeUrl))
            {
                if (!Uri.TryCreate(BadgeUrl, UriKind.Absolute, out var uriResult) ||
                    (uriResult.Scheme != Uri.UriSchemeHttp && uriResult.Scheme != Uri.UriSchemeHttps))
                {
                    yield return new ValidationResult(
                        Resource.InvalidBadgeUrl,
                        [nameof(BadgeUrl)]
                    );
                }
            }
        }
    }

}
