using System.ComponentModel.DataAnnotations;
using Tema.Models;

namespace Tema.Validators
{
    public static class ValidationHelper
    {
        public static List<ValidationResult> ValidateObject(object obj)
        {
            var context = new ValidationContext(obj);
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(obj, context, results, true);
            return results;
        }

        public static bool IsValid(object obj, out List<ValidationResult> validationResults)
        {
            validationResults = ValidateObject(obj);
            return !validationResults.Any();
        }
    }
}