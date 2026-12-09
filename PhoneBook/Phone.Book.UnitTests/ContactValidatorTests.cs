using Phone.Book;

namespace PhoneBook.UnitTests
{
    [TestFixture]
    public class ContactValidatorTests
    {
        [TestCase("+79991234567")]
        [TestCase("+1234567890")]
        [TestCase("+123456789012345")]
        [TestCase("+9876543210")]
        public void IsValidNumbers(string phoneNumber)
        {
            Assert.That(ContactValidator.IsValidPhoneNumber(phoneNumber), Is.True);
        }


        [TestCase("79991234567")]
        [TestCase("+0123456789")]
        [TestCase("+123456789")]
        [TestCase("+1234567890123456")]
        [TestCase("+abc1234567")]
        [TestCase("+7 999 123 45 67")]
        [TestCase("+7-999-123-45-67")]
        [TestCase("+7 (999) 123 45 67")]
        [TestCase("+1234567890 ")]
        [TestCase("  +1234567890")]
        [TestCase("")]
        [TestCase(null)]
        public void IsInvalidNumbers(string? phoneNumber)
        {
            Assert.That(ContactValidator.IsValidPhoneNumber(phoneNumber), Is.False);
        }


        [TestCase("user@mail.ru")]
        [TestCase("ivan.petrov@my-site.co.uk")]
        [TestCase("a@b.cd")]
        public void IsValidEmail(string email)
        {
            Assert.That(ContactValidator.IsValidEmail(email), Is.True);
        }

        [TestCase("usermail.ru")]
        [TestCase("user@")]
        [TestCase("@mail.ru")]
        [TestCase("user@@mail.ru")]
        [TestCase("user name@mail.ru")]
        [TestCase("user@mail ru")]
        [TestCase(" user@mail.ru ")]
        [TestCase("")]
        [TestCase(null)]
        public void IsInvalidEmail(string? email)
        {
            Assert.That(ContactValidator.IsValidEmail(email), Is.False);
        }
    }
}