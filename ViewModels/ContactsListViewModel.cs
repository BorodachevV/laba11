using laba9.Core;
using laba9.Models;
using laba9.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace laba9.ViewModels
{
    public class ContactsListViewModel : ObservableObject
    {
        // Сервис диалогов (MessageBox и т.п.) — внедряется через DI.
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigation;

        public ObservableCollection<Contact> Contacts { get; }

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
        public ICommand EditContactCommand { get; }

        public ContactsListViewModel(INavigationService navigation, IDialogService dialogService)
        {
            _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            Contacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
            EditContactCommand = new RelayCommand<Contact>(EditContact, CanEditContact);
        }

        private void AddContact()
        {
            if (Contacts.Any(c => c.Phone == Phone))
            {
                _dialogService.ShowWarning($"Контакт с номером {Phone} уже существует!", "Отмена добавления");
                return;
            }

            try
            {
                var newContact = new Contact(Name, Phone);
                Contacts.Add(newContact);

                Name = string.Empty;
                Phone = string.Empty;

                _dialogService.ShowInfo("Контакт успешно добавлен.", "Успех");
            }
            catch (Exception ex)
            {
                _dialogService.ShowError(ex.Message, "Ошибка валидации");
            }
        }

        private bool CanAddContact() =>
            !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Phone);

        private void DeleteContact(Contact? contactToDelete)
        {
            if (contactToDelete == null)
                return;

            bool isConfirmed = _dialogService.ShowConfirmation(
                $"Вы действительно хотите удалить контакт '{contactToDelete.Name}'?",
                "Удаление контакта");

            if (isConfirmed)
            {
                Contacts.Remove(contactToDelete);
            }
        }

        private bool CanDeleteContact(Contact? contactToDelete) => contactToDelete != null;

        private void EditContact(Contact? contactToEdit)
        {
            if (contactToEdit == null)
                return;

            _navigation.NavigateTo<ContactEditViewModel>(contactToEdit);
        }

        private bool CanEditContact(Contact? contactToEdit) => contactToEdit != null;
    }
}

