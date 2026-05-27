using laba9.Core;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace laba9.Models
{
    // Модель инкапсулирует бизнес-данные (Имя и Телефон)
    public class Contact : ObservableObject
    {
        private string _name = string.Empty;
        private string _phone = string.Empty;

        public Contact(string name, string phone)
        {
            Name = name;
            Phone = phone;

            // Если данные некорректны, выбрасываем исключение при создании
            if (!Validate())
            {
                throw new ArgumentException("Некорректное имя контакта или формат телефона.");
            }
        }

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

        // Валидация: имя не пустое, телефон +7XXXXXXXXXX или просто цифры
        public bool Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                return false;

            if (string.IsNullOrWhiteSpace(Phone))
                return false;

            // Проверка регулярным выражением: начинается с +7 и 10 цифр после, либо от 6 до 11 цифр (местный)
            return Regex.IsMatch(Phone, @"^(\+7\d{10}|\d{6,11})$");
        }
    }
}
