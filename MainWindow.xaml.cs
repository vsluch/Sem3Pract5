using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Sem3Pract5.Models;
using Sem3Pract5.Services;

namespace Sem3Pract5
{
    public partial class MainWindow : Window
    {
        private readonly XmlService _xmlService;
        private ObservableCollection<IntArray> _arrays;
        private ObservableCollection<IntArray> _filteredArrays;

        public MainWindow()
        {
            InitializeComponent();
            _xmlService = new XmlService();
            _arrays = new ObservableCollection<IntArray>();
            _filteredArrays = new ObservableCollection<IntArray>();

            ArraysListView.ItemsSource = _filteredArrays;
            InitializeSampleData();
            SearchTextBox.TextChanged += SearchTextBox_TextChanged;
        }

        private void InitializeSampleData()
        {
            var sampleData = new[]
            {
                new int[] {1, 2, 3, 4, 5, 6, 7},
                new int[] {10, 20, 30, 40, 50},
                new int[] {2, 4, 6, 8, 10, 12},
                new int[] {5, 10, 15, 20, 25},
                new int[] {1, 3, 5, 7, 9, 11, 13},
                new int[] {100, 200, 300},
                new int[] {8, 6, 7, 5, 3, 0, 9},
                new int[] {12, 24, 36, 48},
                new int[] {11, 22, 33, 44, 55},
                new int[] {9, 8, 7, 6, 5, 4},
                new int[] {15, 30, 45, 60},
                new int[] {1, 1, 2, 3, 5, 8, 13},
                new int[] {7, 14, 21, 28, 35},
                new int[] {4, 8, 12, 16, 20, 24},
                new int[] {25, 50, 75, 100},
                new int[] {6, 12, 18, 24, 30},
                new int[] {3, 6, 9, 12, 15, 18},
                new int[] {20, 40, 60, 80},
                new int[] {13, 26, 39, 52},
                new int[] {23, 46, 69, 92},
                new int[] {27, 54, 81},
                new int[] {31, 62, 93},
                new int[] {35, 70},
                new int[] {0, 0, 0, 0, 0}
            };

            foreach (var data in sampleData)
            {
                _arrays.Add(new IntArray(data));
            }

            ShowAllArrays();
        }

        private void ShowAllArrays()
        {
            _filteredArrays.Clear();
            foreach (var array in _arrays)
            {
                _filteredArrays.Add(array);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                ShowAllArrays();
                return;
            }

            if (int.TryParse(SearchTextBox.Text, out int number))
            {
                _filteredArrays.Clear();
                foreach (var array in _arrays.Where(a => a.Contains(number)))
                {
                    _filteredArrays.Add(array);
                }
            }
        }

        private void ShowAll_Click(object sender, RoutedEventArgs e) => ShowAllArrays();

        private void ShowEvenArrays_Click(object sender, RoutedEventArgs e)
        {
            _filteredArrays.Clear();
            foreach (var array in _arrays.Where(a => a.AllEven))
            {
                _filteredArrays.Add(array);
            }
        }

        private void SaveToXml_Click(object sender, RoutedEventArgs e)
        {
            _xmlService.SaveArraysToXml(_arrays.ToList());
            XmlTextBox.Text = _xmlService.GetXmlDocument().ToString();
        }

        private void LoadFromXml_Click(object sender, RoutedEventArgs e)
        {
            var loaded = _xmlService.LoadArraysFromXml();
            _arrays.Clear();
            foreach (var array in loaded)
            {
                _arrays.Add(array);
            }
            ShowAllArrays();
            XmlTextBox.Text = _xmlService.GetXmlDocument().ToString();
        }

        private void AddArray_Click(object sender, RoutedEventArgs e)
        {
            _arrays.Add(new IntArray(new int[] { 1, 2, 3 }));
            ShowAllArrays();
        }

        private void DeleteArray_Click(object sender, RoutedEventArgs e)
        {
            if (ArraysListView.SelectedItem is IntArray selected)
            {
                _arrays.Remove(selected);
                _filteredArrays.Remove(selected);
            }
        }

        private void ShowMaxSum_Click(object sender, RoutedEventArgs e)
        {
            var maxArray = _arrays.OrderByDescending(a => a.Sum).FirstOrDefault();
            _filteredArrays.Clear();
            if (maxArray != null)
                _filteredArrays.Add(maxArray);
        }

        private void ShowMinCount_Click(object sender, RoutedEventArgs e)
        {
            var minArray = _arrays.OrderBy(a => a.Count).FirstOrDefault();
            _filteredArrays.Clear();
            if (minArray != null)
                _filteredArrays.Add(minArray);
        }

        private void EditArray_Click(object sender, RoutedEventArgs e)
        {
            if (ArraysListView.SelectedItem is IntArray selectedArray)
            {
                // Простая реализация через InputBox
                string input = Microsoft.VisualBasic.Interaction.InputBox(
                    "Введите новые элементы через запятую:",
                    "Редактирование",
                    string.Join(", ", selectedArray.Items));

                if (!string.IsNullOrEmpty(input))
                {
                    try
                    {
                        var newItems = input.Split(',')
                            .Select(x => int.Parse(x.Trim()))
                            .ToArray();

                        int index = _arrays.IndexOf(selectedArray);
                        _arrays[index] = new IntArray(newItems);
                        ShowAllArrays();
                    }
                    catch { MessageBox.Show("Ошибка ввода чисел"); }
                }
            }
        }
    }
}