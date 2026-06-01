using System.Text.RegularExpressions;

namespace PhoneBook.Models
{
    public class Contact : ObservableObject
    {
        private string _name = string.Empty;
        private string _phone = string.Empty;

        public Contact() { }

        // Конструктор для создания нового контакта
        public Contact(string name, string phone)
        {
            _name = name;
            _phone = phone;
        }

        public int Id { get; set; }

        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        /// Валидация контакта. Выбрасывает исключение при ошибке.
        /// Вызывается только при сохранении, а не при каждом изменении свойства.
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(_name))
                throw new ArgumentException("Имя контакта не может быть пустым.");

            if (!IsValidPhone(_phone))
                throw new ArgumentException("Номер телефона должен быть в формате +7XXXXXXXXXX, 8XXXXXXXXXX или 10 цифр.");
        }

        private bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            string cleaned = Regex.Replace(phone, @"[\s\-\(\)]", "");

            if (Regex.IsMatch(cleaned, @"^\+7\d{10}$")) return true;
            if (Regex.IsMatch(cleaned, @"^8\d{10}$")) return true;
            if (Regex.IsMatch(cleaned, @"^\d{10}$")) return true;
            if (Regex.IsMatch(cleaned, @"^7\d{10}$")) return true;

            return false;
        }
    }
}