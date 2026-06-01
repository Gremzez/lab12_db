namespace PhoneBook.Services
{
    public interface IDialogService
    {
        /// Показать информационное сообщение.
        void ShowInfo(string message, string title = "Информация");

        /// Показать предупреждение.
        void ShowWarning(string message, string title = "Предупреждение");

        /// Показать сообщение об ошибке.
        void ShowError(string message, string title = "Ошибка");

        /// Показать диалог подтверждения (Да/Нет).
        /// <returns>True - если пользователь нажал "Да", False - если "Нет"</returns>
        bool ShowConfirmation(string message, string title = "Подтверждение");
    }
}