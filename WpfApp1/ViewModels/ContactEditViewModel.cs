using System.Windows.Input;
using PhoneBook.Models;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    public class ContactEditViewModel : ObservableObject, INavigationAware
    {
        private readonly INavigationService _navigationService;
        private readonly IDialogService _dialogService;
        private readonly PhoneBookContext _context;

        private Contact _editingContact = null!;
        private int _originalId;

        public string EditName
        {
            get => _editingContact?.Name ?? string.Empty;
            set
            {
                if (_editingContact != null)
                {
                    _editingContact.Name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string EditPhone
        {
            get => _editingContact?.Phone ?? string.Empty;
            set
            {
                if (_editingContact != null)
                {
                    _editingContact.Phone = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public ContactEditViewModel(
            INavigationService navigationService,
            IDialogService dialogService,
            PhoneBookContext context)
        {
            _navigationService = navigationService;
            _dialogService = dialogService;
            _context = context;

            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(Cancel);
        }

        public void OnNavigatedTo(object? parameter)
        {
            if (parameter is Contact contact)
            {
                _originalId = contact.Id;
                _editingContact = new Contact
                {
                    Id = contact.Id,
                    Name = contact.Name,
                    Phone = contact.Phone
                };
                OnPropertyChanged(nameof(EditName));
                OnPropertyChanged(nameof(EditPhone));
            }
        }

        private void Save()
        {
            try
            {
                // ВАЛИДАЦИЯ ПЕРЕД СОХРАНЕНИЕМ
                _editingContact.Validate();

                var contactToUpdate = _context.Contacts.Find(_originalId);
                if (contactToUpdate != null)
                {
                    contactToUpdate.Name = EditName;
                    contactToUpdate.Phone = EditPhone;
                    _context.SaveChanges();
                }

                _dialogService.ShowInfo("Контакт сохранён!");
                _navigationService.NavigateTo<ContactsListViewModel>();
            }
            catch (ArgumentException ex)
            {
                _dialogService.ShowWarning(ex.Message);
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка: {ex.Message}");
            }
        }

        private void Cancel()
        {
            _navigationService.NavigateTo<ContactsListViewModel>();
        }
    }
}