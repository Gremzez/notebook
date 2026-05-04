using System.Windows;
using PhoneBook.ViewModels;

namespace PhoneBook
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Установка контекста данных для привязки
            DataContext = new MainViewModel();
        }
    }
}