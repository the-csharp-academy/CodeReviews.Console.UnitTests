using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Phone.Book
{
    /// <summary>
    /// Validates contact fields. Extracted from console input so the
    /// same checks can be unit-tested without touching Console.
    /// </summary>
    public static class ContactValidator
    {
        // Phone: '+' followed by 10 to 15 digits, first digit is not zero.
        private const string PhonePattern = @"^\+[1-9][0-9]{9,14}$";

        public static bool IsValidPhoneNumber(string? phoneNumber)
        {
            return phoneNumber is not null && Regex.IsMatch(phoneNumber, PhonePattern);
        }

        public static bool IsValidEmail(string? email)
        {
            if (email is null)
            {
                return false;
            }

            // TryCreate trims spaces and normalizes the address, so the extra
            // comparison rejects inputs like " user@mail.ru " (with spaces).
            return MailAddress.TryCreate(email, out var address)
                   && address.Address == email;
        }
    }
}