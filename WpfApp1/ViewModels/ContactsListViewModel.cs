using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using PhoneBook.Models;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    public class ContactsListViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;
        private readonly PhoneBookContext _context;

        private ObservableCollection<Contact> _contacts = new();
        public ObservableCollection<Contact> Contacts
        {
            get => _contacts;
            set => Set(ref _contacts, value);
        }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand OpenAboutCommand { get; }

        public ContactsListViewModel(
            IDialogService dialogService,
            INavigationService navigationService,
            PhoneBookContext context)
        {
            _dialogService = dialogService;
            _navigationService = navigationService;
            _context = context;

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact?>(DeleteContact, CanDeleteContact);
            EditCommand = new RelayCommand<Contact?>(EditContact, CanDeleteContact);
            OpenAboutCommand = new RelayCommand(OpenAbout);

            // Загрузка контактов из БД
            LoadContacts();
        }

        private void LoadContacts()
        {
            Contacts = new ObservableCollection<Contact>(_context.Contacts.ToList());
        }

        private void AddContact()
        {
            // Проверка дубликата
            if (_context.Contacts.Any(c => c.Phone == _phone))
            {
                _dialogService.ShowWarning("Контакт с таким номером телефона уже существует!");
                return;
            }

            try
            {
                var newContact = new Contact { Name = Name, Phone = Phone };

                // ВАЛИДАЦИЯ ПЕРЕД СОХРАНЕНИЕМ
                newContact.Validate();

                _context.Contacts.Add(newContact);
                _context.SaveChanges();

                Contacts.Add(newContact);

                Name = string.Empty;
                Phone = string.Empty;

                _dialogService.ShowInfo("Контакт успешно добавлен!");
            }
            catch (ArgumentException ex)
            {
                _dialogService.ShowWarning(ex.Message);
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка базы данных: {ex.Message}");
            }
        }

        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Phone);
        }

        private void DeleteContact(Contact? contact)
        {
            if (contact == null) return;

            if (!_dialogService.ShowConfirmation($"Удалить контакт \"{contact.Name}\"?", "Подтверждение"))
                return;

            try
            {
                _context.Contacts.Remove(contact);
                _context.SaveChanges();
                Contacts.Remove(contact);
                _dialogService.ShowInfo("Контакт удалён.");
            }
            catch (System.Exception ex)
            {
                _dialogService.ShowError($"Ошибка: {ex.Message}");
            }
        }

        private bool CanDeleteContact(Contact? contact)
        {
            return contact != null;
        }

        private void EditContact(Contact? contact)
        {
            if (contact == null) return;
            _navigationService.NavigateTo<ContactEditViewModel>(contact);
        }

        private void OpenAbout()
        {
            _navigationService.NavigateTo<AboutViewModel>();
        }
    }
}