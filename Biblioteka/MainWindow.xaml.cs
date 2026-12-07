using System.Windows;
using Biblioteka.ViewModels;

namespace Biblioteka
{
    public partial class MainWindow : Window
    {
        private MainViewModel? _subscribedVm;
        public MainWindow()
        {
            InitializeComponent();
            DataContextChanged += MainWindow_DataContextChanged;
        }

        private void MainWindow_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (_subscribedVm is not null)
            {
                _subscribedVm.BladWystapil -= OnBladWystapil;
            }

            _subscribedVm = e.NewValue as MainViewModel;

            if (_subscribedVm is not null)
            {
                _subscribedVm.BladWystapil += OnBladWystapil;
            }
        }
        private void OnBladWystapil(string komunikat)
        {
            MessageBox.Show(this, komunikat, "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Асинхронную загрузку данных вызываем по событию Loaded, а не в конструкторе ViewModel,
            // потому что конструктор не может быть async и запускать Task без await / "fire-and-forget"
            // опасно (ошибки могут потеряться или произойти до готовности UI и DataContext).
            if (DataContext is MainViewModel vm && vm.OdswiezCommand.CanExecute(null))
            {
                vm.OdswiezCommand.Execute(null);
            }
        }
    }
}