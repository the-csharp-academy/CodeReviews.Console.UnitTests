using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Phone.Book;

public static class ContactValidator
{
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

        return MailAddress.TryCreate(email, out var address)
               && address.Address == email;
    }
}