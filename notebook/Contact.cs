using System;
using System.Text.RegularExpressions;

namespace PhoneBook.Models
{
    /// <summary>
    /// Модель данных контакта. Реализует INotifyPropertyChanged для уведомлений об изменениях.
    /// </summary>
    public class Contact : ObservableObject
    {
        private string _name = string.Empty;
        private string _phone = string.Empty;

        // Конструктор с валидацией
        public Contact(string name, string phone)
        {
            Name = name;
            Phone = phone;
            Validate(); // Проверка корректности данных
        }

        public string Name
        {
            get => _name;
            set
            {
                if (Set(ref _name, value))
                    Validate(); // Перепроверка при изменении имени
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                if (Set(ref _phone, value))
                    Validate();
            }
        }

        /// <summary>
        /// Валидация данных контакта.
        /// Имя не должно быть пустым, телефон должен соответствовать формату.
        /// </summary>
        /// <exception cref="ArgumentException">Выбрасывается при невалидных данных</exception>
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new ArgumentException("Имя контакта не может быть пустым.");

            if (!IsValidPhone(Phone))
                throw new ArgumentException("Номер телефона должен быть в формате +7XXXXXXXXXX или 10 цифр.");
        }

        /// <summary>
        /// Проверка номера телефона: +7XXXXXXXXXX или 10 цифр (без кода страны)
        /// </summary>
        private bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Убираем пробелы, дефисы и скобки
            string cleaned = Regex.Replace(phone, @"[\s\-\(\)]", "");

            // Проверка формата +7XXXXXXXXXX (11 цифр с +7)
            if (Regex.IsMatch(cleaned, @"^\+7\d{10}$"))
                return true;

            // Проверка формата 10 цифр (без кода страны)
            if (Regex.IsMatch(cleaned, @"^\d{10}$"))
                return true;

            return false;
        }
    }
}