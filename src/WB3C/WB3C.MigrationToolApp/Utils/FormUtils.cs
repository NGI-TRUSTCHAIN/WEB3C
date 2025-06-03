using System.ComponentModel.DataAnnotations;

namespace WB3C.MigrationToolApp.Utils
{
    public static class FormUtils
    {
        public static bool ValidateProperty<T>(T model, string propertyName, out string? errorMessage)
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(model);

            // Complete validation, included IValidatableObject
            bool isValid = Validator.TryValidateObject(
                model,
                validationContext,
                validationResults,
                validateAllProperties: true
            );

            // Filter errors only for specific property
            var propertyErrors = validationResults
                .Where(r => r.MemberNames.Contains(propertyName))
                .ToList();

            if (propertyErrors.Any())
            {
                errorMessage = propertyErrors.First().ErrorMessage;
                return false;
            }

            errorMessage = null;
            return true;
        }
    }
}
