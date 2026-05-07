using MessageSorterPro.Helpers;
using MessageSorterPro.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Data;

namespace MessageSorterPro.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        // Коллекции для данных
        public ObservableCollection<Message> AllMessages { get; set; }
        public ObservableCollection<Message> FilteredMessages { get; set; }

        // Опции для ComboBox-ов
        public List<string> SortOptions { get; set; }
        public List<string> UserOptions { get; set; }

        // Выбранные значения в ComboBox-ах
        private string _selectedSortOption;
        private string _selectedUserFilter;

        // Счетчик сообщений для TextBlock
        private int _messageCount;

        // Команда для применения фильтров
        public RelayCommand ApplyFiltersCommand { get; set; }

        public MainViewModel()
        {
            // Инициализация коллекций и команды
            AllMessages = new ObservableCollection<Message>();
            FilteredMessages = new ObservableCollection<Message>();
            SortOptions = new List<string> { "Без сортировки", "Дата ↑", "Дата ↓", "Сложная сортировка" };
            UserOptions = new List<string> { "Без фильтрации" };

            ApplyFiltersCommand = new RelayCommand(obj => ApplyFilters());

            LoadMessages();
            ApplyFilters(); // Применить фильтры сразу после загрузки данных
        }

        public string SelectedSortOption
        {
            get => _selectedSortOption;
            set
            {
                _selectedSortOption = value;
                OnPropertyChanged();
                ApplyFilters(); // Применить фильтры сразу при смене опции
            }
        }

        public string SelectedUserFilter
        {
            get => _selectedUserFilter;
            set
            {
                _selectedUserFilter = value;
                OnPropertyChanged();
                ApplyFilters(); // Применить фильтры сразу при смене фильтра
            }
        }

        public int MessageCount
        {
            get => _messageCount;
            set
            {
                _messageCount = value;
                OnPropertyChanged();
            }
        }

        private void LoadMessages()
        {
            // Тестовые данные
            var messages = new List<Message>
            {
                new Message { Sender = "Иван", Text = "Привет! Как дела?", Date = DateTime.Now.AddDays(-2) },
                new Message { Sender = "Мария", Text = "Привет! Все хорошо, спасибо.", Date = DateTime.Now.AddDays(-1) },
                new Message { Sender = "Иван", Text = "Коротко.", Date = DateTime.Now },
                new Message { Sender = "Петр", Text = "Это очень длинное сообщение, которое содержит много текста и символов, чтобы проверить сортировку по длине.", Date = DateTime.Now.AddDays(-3) },
                new Message { Sender = "Мария", Text = "Тоже коротко.", Date = DateTime.Now.AddHours(-5) },
                new Message { Sender = "Петр", Text = "Среднее по длине сообщение.", Date = DateTime.Now.AddDays(-10) }
            };

            foreach (var msg in messages)
            {
                AllMessages.Add(msg);

                // Заполняем список уникальных пользователей для фильтра, если их там еще нет
                if (!UserOptions.Contains(msg.Sender))
                    UserOptions.Add(msg.Sender);
            }

            OnPropertyChanged(nameof(UserOptions)); // Уведомляем View об обновлении списка пользователей
        }

        private void ApplyFilters()
        {
            var query = AllMessages.AsQueryable();

            // --- ФИЛЬТРАЦИЯ ---
            if (SelectedUserFilter != null && SelectedUserFilter != "Без фильтрации")
            {
                query = query.Where(m => m.Sender == SelectedUserFilter);
            }

            // --- СОРТИРОВКА ---
            switch (SelectedSortOption)
            {
                case "Дата ↑":
                    query = query.OrderBy(m => m.Date);
                    break;

                case "Дата ↓":
                    query = query.OrderByDescending(m => m.Date);
                    break;

                case "Сложная сортировка":
                    // Логика: Старые длинные -> Новые короткие.
                    // Сортируем по дате по возрастанию, а при равных датах - по длине текста по убыванию.
                    query = query.OrderBy(m => m.Date).ThenByDescending(m => m.Text.Length);
                    break;

                case "Без сортировки":
                default:
                    // Если сортировка не выбрана, порядок остается как в исходной коллекции.
                    break;
            }

            // Обновляем отображаемый список и счетчик
            FilteredMessages.Clear();

            foreach (var item in query)
            {
                FilteredMessages.Add(item);
            }

            MessageCount = FilteredMessages.Count;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}