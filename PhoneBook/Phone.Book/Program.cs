using Microsoft.EntityFrameworkCore;

namespace Phone.Book
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var repository = new ContactRepository();
            var mailSender = new MailSender();

            while (true)
            {
                ShowMenu();
                var option = Console.ReadLine();
                if (option == "0" || option == null)
                {
                    return;
                }

                try
                {
                    await HandleOption(option, repository, mailSender);
                }
                catch (InvalidOperationException exception)
                {
                    Console.WriteLine(exception.Message);
                }
                catch (DbUpdateException)
                {
                    Console.WriteLine("Could not save contact. Check that phone number and email are unique.");
                }
            }
        }

        private static void ShowMenu()
        {
            Console.WriteLine("\n1. View contacts");
            Console.WriteLine("2. Add contact");
            Console.WriteLine("3. Update contact");
            Console.WriteLine("4. Delete contact");
            Console.WriteLine("5. Send email");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");
        }

        private static async Task HandleOption(string option, ContactRepository repository, IMessageSender mailSender)
        {
            switch (option)
            {
                case "1":
                    ViewContacts(repository);
                    break;
                case "2":
                    await repository.AddContact(UserInput.ReadContact());
                    Console.WriteLine("Contact added.");
                    break;
                case "3":
                    await UpdateContact(repository);
                    break;
                case "4":
                    await DeleteContact(repository);
                    break;
                case "5":
                    await SendEmail(repository, mailSender);
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }

        private static void ViewContacts(ContactRepository repository)
        {
            foreach (var contact in repository.GetAllContacts())
            {
                Console.WriteLine($"{contact.Id}. {contact.Name} | {contact.PhoneNumber} | {contact.Email} | {contact.Group}");
            }
        }

        private static async Task UpdateContact(ContactRepository repository)
        {
            var id = UserInput.ReadContactId("Contact id: ");
            await repository.UpdateContact(id, UserInput.ReadContact());
            Console.WriteLine("Contact updated.");
        }

        private static async Task DeleteContact(ContactRepository repository)
        {
            var id = UserInput.ReadContactId("Contact id: ");
            await repository.DeleteContact(id);
            Console.WriteLine("Contact deleted.");
        }

        private static async Task SendEmail(ContactRepository repository, IMessageSender mailSender)
        {
            var id = UserInput.ReadContactId("Contact id: ");
            var recipient = await repository.GetContact(id);
            if (recipient == null)
            {
                Console.WriteLine("Contact not found.");
                return;
            }

            Console.Write("Subject: ");
            var subject = Console.ReadLine() ?? "";
            Console.Write("Message: ");
            var body = Console.ReadLine() ?? "";

            try
            {
                await mailSender.Send(recipient.Email, recipient.Name, subject, body);
                Console.WriteLine("Email sent.");
            }
            catch (Exception exception)
            {
                Console.WriteLine($"Could not send email: {exception.Message}");
            }
        }
    }
}
