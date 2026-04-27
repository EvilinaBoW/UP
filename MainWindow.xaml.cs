using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace LearnSmart
{
    public class ResultViewModel : INotifyPropertyChanged
    {
        private double _score;
        private string _studentName = string.Empty;
        private string _testName = string.Empty;

        public int StudentId { get; set; }
        
        public string StudentName 
        { 
            get => _studentName; 
            set { _studentName = value; OnPropertyChanged(nameof(StudentName)); } 
        }

        public string TestName 
        { 
            get => _testName; 
            set { _testName = value; OnPropertyChanged(nameof(TestName)); } 
        }

        public double Score 
        { 
            get => _score; 
            set 
            { 
                _score = value; 
                OnPropertyChanged(nameof(Score));
                OnPropertyChanged(nameof(Status));
                OnPropertyChanged(nameof(StatusColor));
                OnPropertyChanged(nameof(StatusBg));
            } 
        }

        public string Status => Score >= 60 ? "ПРОЙДЕНО" : "ПЕРЕСДАЧА";

        public SolidColorBrush StatusColor => Score >= 60 
            ? new SolidColorBrush(Color.FromRgb(21, 115, 71)) 
            : new SolidColorBrush(Color.FromRgb(185, 28, 28));

        public SolidColorBrush StatusBg => Score >= 60 
            ? new SolidColorBrush(Color.FromRgb(209, 231, 221)) 
            : new SolidColorBrush(Color.FromRgb(248, 215, 218));

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public partial class MainWindow : Window
    {
        private ObservableCollection<ResultViewModel> _resultsData;

        public MainWindow()
        {
            InitializeComponent();
            _resultsData = new ObservableCollection<ResultViewModel>();
            dgResults.ItemsSource = _resultsData;
            
            newStudentName.Text = "ФИО студента";
            newTestName.Text = "Название теста";
            newScore.Text = "0";
        }

        private void BtnAddRecord_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(newScore.Text, out double score))
            {
                _resultsData.Add(new ResultViewModel
                {
                    StudentId = new Random().Next(1000, 9999),
                    StudentName = newStudentName.Text,
                    TestName = newTestName.Text,
                    Score = score
                });
                UpdateAnalytics();
            }
        }

        private void DgResults_CellEditEnding(object sender, System.Windows.Controls.DataGridCellEditEndingEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() => UpdateAnalytics()), System.Windows.Threading.DispatcherPriority.Background);
        }

        private void UpdateAnalytics()
        {
            if (!_resultsData.Any()) return;
            txtAvgScore.Text = _resultsData.Average(x => x.Score).ToString("F1");
            txtSuccessRate.Text = $"{(_resultsData.Count(x => x.Score >= 60) / (double)_resultsData.Count * 100):F0}%";
        }

        private void BtnLoadData_Click(object sender, RoutedEventArgs e)
        {
            _resultsData.Clear();
            _resultsData.Add(new ResultViewModel { StudentId = 101, StudentName = "Иван Иванов", TestName = "C# Advanced", Score = 85 });
            _resultsData.Add(new ResultViewModel { StudentId = 102, StudentName = "Мария Петрова", TestName = "SQL Базы данных", Score = 45 });
            UpdateAnalytics();
        }
    }
}
