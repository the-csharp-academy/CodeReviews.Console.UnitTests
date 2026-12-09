using Microsoft.EntityFrameworkCore;

namespace Phone.Book.InterationTests
{
    [TestFixture]
    public class ContactRepositoryTests
    {
        private ContactRepository _repository = null!;
        private DbContextOptions<AppDbContext> _options = null!;

        [SetUp]
        public void SetUp()
        {
            _options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite("Data Source=:memory:")
                .Options;

            var connection = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
            connection.Open();

            _repository = new ContactRepository(() =>
            {
                var options = new DbContextOptionsBuilder<AppDbContext>()
                    .UseSqlite(connection)
                    .Options;
                return new AppDbContext(options);
            });

            using var context = new AppDbContext(_options);
            context.Database.OpenConnection();
            context.Database.EnsureCreated();
            context.Database.CloseConnection();
        }

        [Test]
        public async Task AddContact()
        {
            var contact = new ContactEntity
            {
                Name = "Ivan Petrov",
                PhoneNumber = "+79991234567",
                Email = "ivan@example.com",
                Group = "Friends"
            };

            await _repository.AddContact(contact);
            var retrieved = await _repository.GetContact(contact.Id);

            Assert.That(retrieved, Is.Not.Null);
            Assert.That(retrieved!.Name, Is.EqualTo("Ivan Petrov"));
            Assert.That(retrieved.PhoneNumber, Is.EqualTo("+79991234567"));
            Assert.That(retrieved.Email, Is.EqualTo("ivan@example.com"));
            Assert.That(retrieved.Group, Is.EqualTo("Friends"));
        }

        [Test]
        public async Task AddContactWithDuplicateEmail()
        {
            var contact1 = new ContactEntity
            {
                Name = "First Contact",
                PhoneNumber = "+79991111111",
                Email = "duplicate@example.com",
                Group = "Work"
            };

            var contact2 = new ContactEntity
            {
                Name = "Second Contact",
                PhoneNumber = "+79992222222",
                Email = "duplicate@example.com",
                Group = "Family"
            };

            await _repository.AddContact(contact1);

            Assert.ThrowsAsync<DbUpdateException>(async () => await _repository.AddContact(contact2));
        }

        [Test]
        public async Task AddContactWithDuplicatePhoneNumber()
        {
            var contact1 = new ContactEntity
            {
                Name = "First Contact",
                PhoneNumber = "+79993333333",
                Email = "first@example.com",
                Group = "Work"
            };

            var contact2 = new ContactEntity
            {
                Name = "Second Contact",
                PhoneNumber = "+79993333333",
                Email = "second@example.com",
                Group = "Family"
            };

            await _repository.AddContact(contact1);
            Assert.ThrowsAsync<DbUpdateException>(async () =>  await _repository.AddContact(contact2));
        }

        [Test]
        public async Task GetContactById()
        {
            var contact = new ContactEntity
            {
                Name = "Maria Ivanova",
                PhoneNumber = "+79994444444",
                Email = "maria@example.com",
                Group = "Friends"
            };
            await _repository.AddContact(contact);
            var result = await _repository.GetContact(contact.Id);
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Name, Is.EqualTo("Maria Ivanova"));
        }

        [Test]
        public async Task GetNonExistingContactById()
        {
            var result = await _repository.GetContact(99999);
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task UpdateContact()
        {
            var contact = new ContactEntity
            {
                Name = "Original Name",
                PhoneNumber = "+79995555555",
                Email = "original@example.com",
                Group = "Work"
            };
            await _repository.AddContact(contact);

            var updatedContact = new ContactEntity
            {
                Name = "Updated Name",
                PhoneNumber = "+79996666666",
                Email = "updated@example.com",
                Group = "Family"
            };

            await _repository.UpdateContact(contact.Id, updatedContact);
            var retrieved = await _repository.GetContact(contact.Id);

            Assert.That(retrieved, Is.Not.Null);
            Assert.That(retrieved!.Name, Is.EqualTo("Updated Name"));
            Assert.That(retrieved.PhoneNumber, Is.EqualTo("+79996666666"));
            Assert.That(retrieved.Email, Is.EqualTo("updated@example.com"));
            Assert.That(retrieved.Group, Is.EqualTo("Family"));
        }

        [Test]
        public async Task UpdateNonExistingContact()
        {
            var updatedContact = new ContactEntity
            {
                Name = "Any Name",
                PhoneNumber = "+79997777777",
                Email = "any@example.com",
                Group = "Work"
            };
            Assert.ThrowsAsync<InvalidOperationException>(async () => await _repository.UpdateContact(99999, updatedContact));
        }

        [Test]
        public async Task DeleteContact()
        {
            var contact = new ContactEntity
            {
                Name = "To Be Deleted",
                PhoneNumber = "+79998888888",
                Email = "delete@example.com",
                Group = "Temp"
            };
            await _repository.AddContact(contact);
            await _repository.DeleteContact(contact.Id);
            var retrieved = await _repository.GetContact(contact.Id);
            Assert.That(retrieved, Is.Null);
        }

        [Test]
        public async Task DeleteContactNonExistingId()
        {
            Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await _repository.DeleteContact(99999));
        }

        [Test]
        public async Task GetAllSeedContacts()
        {
            var result = _repository.GetAllContacts();
            Assert.That(result, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task GetAllContacts()
        {
            var contacts = new[]
            {
                new ContactEntity { Name = "Contact 1", PhoneNumber = "+79991234501", Email = "c1@example.com", Group = "A" },
                new ContactEntity { Name = "Contact 2", PhoneNumber = "+79991234502", Email = "c2@example.com", Group = "B" },
                new ContactEntity { Name = "Contact 3", PhoneNumber = "+79991234503", Email = "c3@example.com", Group = "C" }
            };

            foreach (var contact in contacts)
            {
                await _repository.AddContact(contact);
            }
            var result = _repository.GetAllContacts();
            Assert.That(result, Has.Count.EqualTo(5));
            Assert.That(result.Select(c => c.Name), Does.Contain("Contact 1"));
            Assert.That(result.Select(c => c.Name), Does.Contain("Contact 2"));
            Assert.That(result.Select(c => c.Name), Does.Contain("Contact 3"));
        }
    }
}