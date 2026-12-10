# PhoneBook

PhoneBook is a C# console app for viewing, adding, editing, and deleting contacts. You can also send an email to a saved contact from the menu.

## How it works

The console menu reads user input and calls `ContactRepository`, which stores contacts in a local SQLite database using Entity Framework Core. `ContactValidator` checks phone numbers and email addresses, and `MailSender` handles email delivery through MailKit.

I kept validation and database access separate from the menu so I could test them independently. The repository accepts a database context factory so integration tests can use their own database.

## What I learned

Writing the NUnit tests helped me see where unit and integration tests fit. I could check input rules with small unit tests and use integration tests to verify that contact changes were actually saved.

## Running the tests

Open `PhoneBook.slnx` in Visual Studio, then choose **Test → Test Explorer** and click **Run All**.
