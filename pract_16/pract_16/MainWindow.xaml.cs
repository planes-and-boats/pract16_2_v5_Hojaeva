using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace pract_16
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Student> students = new ObservableCollection<Student>();
        
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string input = txtInput.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(input) || cbGroup.SelectedIndex == -1
                || string.IsNullOrEmpty(txtMajor.Text))
            {
                MessageBox.Show("Заполните поля!",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (students.Any(s => s.Name == input))
            {
                MessageBox.Show("Такой студент уже есть в списке!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            Student newStudent = new Student();
            string rawSubjects = txtSubjects.Text.Trim();
            if (!string.IsNullOrEmpty(rawSubjects))
            {
                string[] pairs = rawSubjects.Split(',');
                foreach (string pair in pairs)
                {
                    string[] parts = pair.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length == 2)
                    {
                        string subject = parts[0];
                        if (int.TryParse(parts[1], out int grade))
                        {
                            newStudent.Subjects.Add(new Subject
                            {
                                Title = subject.ToUpper(),
                                Grade = grade
                            });
                        }
                        else
                        {
                            MessageBox.Show("Введите оценки в числовом формате!", "Внимание",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }

                    }
                }
            }
            newStudent.Name = input.ToUpper();
            newStudent.Group = cbGroup.Text.ToUpper();
            newStudent.Major = txtMajor.Text.ToUpper();
            txtInput.Clear();
            txtSubjects.Clear();
            cbGroup.SelectedIndex = -1;
            students.Add(newStudent);
        }

        private void Delete_lst(object sender, RoutedEventArgs e)
        {
            students.Clear();
            MessageBox.Show("Список чист!", "Очистка", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void SortName_Click(object sender, RoutedEventArgs e)
        {
            var sorted = students.OrderBy(s => s.Name).ToList();
            students.Clear();
            foreach (var student in sorted)
            {
                students.Add(student);
            }
        }

        private void SortGroup_Click(object sender, RoutedEventArgs e)
        {
            var sorted = students.OrderBy(s => s.Group).ToList();
            students.Clear();
            foreach (var student in sorted)
            {
                students.Add(student);
            }
        }

        private void Filt_Click(object sender, RoutedEventArgs e)
        {
            FiltList.Items.Clear();
            if (cbFilter.SelectedIndex != -1)
            {
                var filtStudents = students.Where(s => s.Group == cbFilter.Text).ToList();
                for (int i = 0; i < filtStudents.Count; i++) FiltList.Items.Add(filtStudents[i].Name);
            }
            else { MessageBox.Show("Выберите группу для фильтрации!", "Внимание",
                MessageBoxButton.OK, MessageBoxImage.Information); }
        }

        private void DeleteSelected_Click(object sender, RoutedEventArgs e)
        {
            var selected = dtStudent.SelectedItems.Cast<Student>().ToList();
            if (selected.Count == 0)
            {
                MessageBox.Show("Выберите студентов для удаления!", "Внимание",
                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            foreach (var student in selected)
            {
                students.Remove(student);
            }
            MessageBox.Show($"Удалено студентов: {selected.Count}", "Удаление",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void MoveUp_Click(object sender, RoutedEventArgs e)
        {
            var selectedIndices = dtStudent.SelectedItems.Cast<Student>()
            .Select(s => students.IndexOf(s))
            .OrderBy(idx => idx)
            .ToList();
            if (selectedIndices.Count == 0 || selectedIndices.First() == 0) return;
            foreach (int idx in selectedIndices)
            {
                students.Move(idx, idx - 1);
            }
        }

        private void MoveDown_Click(object sender, RoutedEventArgs e)
        {
            var selectedIndices = dtStudent.SelectedItems.Cast<Student>()
            .Select(s => students.IndexOf(s))
            .OrderByDescending(idx => idx)
            .ToList();
            if (selectedIndices.Count == 0 || selectedIndices.First() == students.Count - 1) return;
            foreach (int idx in selectedIndices)
            {
                students.Move(idx, idx + 1);
            }
        }

        private void MergeSelected_Click(object sender, RoutedEventArgs e)
        {
            var selected = dtStudent.SelectedItems.Cast<Student>().ToList();
            if (selected.Count < 2)
            {
                MessageBox.Show("Для объединения выберите минимум 2 студентов!", "Внимание",
                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var mainStudent = selected.First();
            var allSubjects = selected.SelectMany(s => s.Subjects);
            mainStudent.Subjects = allSubjects
                .GroupBy(s => s.Title.ToUpper())
                .Select(group => group.Last())
                .ToList();
            for (int i = 1; i < selected.Count; i++)
            {
                students.Remove(selected[i]);
            }
            dtStudent.Items.Refresh();
            MessageBox.Show("Студенты успешно объединены! Предметы и оценки суммированы.", "Объединение",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

    }
}
