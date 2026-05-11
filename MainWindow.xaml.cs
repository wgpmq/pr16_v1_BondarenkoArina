using System.Windows;
using System.Windows.Controls;

namespace WpfStudentList;

public partial class MainWindow : Window
{
    private readonly List<Student> _students = new();

    public MainWindow()
    {
        InitializeComponent();

        GroupComboBox.ItemsSource = new List<string>
        {
            "ПР-11",
            "ПР-12",
            "ПР-13",
            "ИС-21",
            "ИС-22",
            "ИС-23"
        };
        GroupComboBox.SelectedIndex = 0;
        SortComboBox.SelectedIndex = 0;

        SeedStudents();
        RefreshGrid(_students);
    }

    private void SeedStudents()
    {
        _students.Add(new Student { FullName = "Иванова Анна", Group = "ПР-11" });
        _students.Add(new Student { FullName = "Петрова Мария", Group = "ИС-21" });
        _students.Add(new Student { FullName = "Сидоров Кирилл", Group = "ПР-12" });
        _students.Add(new Student { FullName = "Кузнецова Дарья", Group = "ИС-22" });
    }

    private void RefreshGrid(IEnumerable<Student> source)
    {
        var list = source.ToList();
        StudentsGrid.ItemsSource = null;
        StudentsGrid.ItemsSource = list;
        InfoTextBlock.Text = $"Всего студентов: {list.Count}";
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var name = NameTextBox.Text;
        var group = GroupComboBox.SelectedItem?.ToString() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Введите фамилию и имя студента.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (_students.Any(s => s.FullName.Equals(name, StringComparison.OrdinalIgnoreCase) && s.Group == group))
        {
            MessageBox.Show("Такой студент уже есть в списке.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        _students.Add(new Student
        {
            FullName = name,
            Group = group
        });

        NameTextBox.Clear();
        NameTextBox.Focus();
        RefreshGrid(_students);
        MessageBox.Show("Студент добавлен.", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (StudentsGrid.SelectedItem is not Student selected)
        {
            MessageBox.Show("Выберите студента в таблице.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show($"Удалить студента {selected.FullName}?", "Подтверждение",
            MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            _students.Remove(selected);
            RefreshGrid(_students);
            MessageBox.Show("Студент удалён.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void SearchButton_Click(object sender, RoutedEventArgs e)
    {
        var query = SearchTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(query))
        {
            RefreshGrid(_students);
            return;
        }

        var filtered = _students
            .Where(s => s.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        s.Group.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();

        RefreshGrid(filtered);
        MessageBox.Show($"Найдено: {filtered.Count}", "Поиск", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ShowAllButton_Click(object sender, RoutedEventArgs e)
    {
        SearchTextBox.Clear();
        RefreshGrid(_students);
    }

    private void SortButton_Click(object sender, RoutedEventArgs e)
    {
        var selectedSort = (SortComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "По фамилии";

        IEnumerable<Student> sorted = selectedSort == "По группе"
            ? _students.OrderBy(s => s.Group).ThenBy(s => s.FullName)
            : _students.OrderBy(s => s.FullName).ThenBy(s => s.Group);

        RefreshGrid(sorted.ToList());
        MessageBox.Show("Список отсортирован.", "Сортировка", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
