using System.Windows;
using SASB_SI_ASSESSMENT_IOT.ViewModels;

namespace SASB_SI_ASSESSMENT_IOT
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

           
            DataContext = new MainViewModel();
        }
    }
}