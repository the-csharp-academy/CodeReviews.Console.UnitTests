namespace Phone.Book
{
    /// <summary>
    /// Console input layer: asks the user for data and loops until it is valid.
    /// Only I/O and prompt text live here; all checks go to ContactValidator.
    /// </summary>
    internal static class UserInput
    {
        public static ContactEntity ReadContact()
        {
            Console.Write("Name: ");
            var name = Console.ReadLine();

            return new ContactEntity
            {
                Name = name ?? "",
                PhoneNumber = ReadPhoneNumber(),
                Email = ReadEmail(),
                Group = ReadGroup()
            };
        }

        public static int ReadContactId(string prompt)
        {
            Console.Write(prompt);
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                throw new InvalidOperationException("Invalid id.");
            }

            return id;
        }

        private static string ReadPhoneNumber()
        {
            while (true)
            {
                Console.Write("Phone number: ");
                var phoneNumber = ReadLineRequired();
                if (ContactValidator.IsValidPhoneNumber(phoneNumber))
                {
                    return phoneNumber;
                }

                Console.WriteLine("Invalid phone number. Enter + followed by 10 to 15 digits.");
            }
        }

        private static string ReadEmail()
        {
            while (true)
            {
                Console.Write("Email: ");
                var email = ReadLineRequired();
                if (ContactValidator.IsValidEmail(email))
                {
                    return email;
                }

                Console.WriteLine("Invalid email.");
            }
        }

        private static string ReadGroup()
        {
            Console.Write("Group (Family, Friends, Work, etc.): ");
            return Console.ReadLine() ?? "";
        }

        private static string ReadLineRequired()
        {
            return Console.ReadLine() ?? throw new InvalidOperationException("Input ended.");
        }
    }
}