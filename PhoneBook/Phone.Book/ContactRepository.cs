using Microsoft.EntityFrameworkCore;

namespace Phone.Book
{
    public class ContactRepository
    {
        private readonly Func<AppDbContext> _contextFactory;

        public ContactRepository()
        {
            _contextFactory = () => new AppDbContext();
        }

        public ContactRepository(Func<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public List<ContactEntity> GetAllContacts()
        {
            using var context = _contextFactory();
            return context.Contacts.ToList();
        }

        public async Task AddContact(ContactEntity contact)
        {
            using var context = _contextFactory();
            await context.Contacts.AddAsync(contact);
            await context.SaveChangesAsync();
        }

        public async Task<ContactEntity?> GetContact(int id)
        {
            using var context = _contextFactory();
            return await context.Contacts.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateContact(int contactId, ContactEntity editedContact)
        {
            using var context = _contextFactory();
            var contact = await context.Contacts.FirstOrDefaultAsync(c => c.Id == contactId);
            if (contact == null)
            {
                throw new InvalidOperationException($"Contact with id {contactId} not found");
            }
            contact.Name = editedContact.Name;
            contact.Email = editedContact.Email;
            contact.PhoneNumber = editedContact.PhoneNumber;
            contact.Group = editedContact.Group;
            await context.SaveChangesAsync();
        }

        public async Task DeleteContact(int contactId)
        {
            using var context = _contextFactory();
            var contact = await context.Contacts.FirstOrDefaultAsync(c => c.Id == contactId);
            if (contact == null)
            {
                throw new InvalidOperationException($"Contact with id {contactId} not found");
            }
            context.Contacts.Remove(contact);
            await context.SaveChangesAsync();
        }
    }
}
