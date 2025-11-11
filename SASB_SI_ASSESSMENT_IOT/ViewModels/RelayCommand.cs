using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SASB_SI_ASSESSMENT_IOT.ViewModels
{
    public class RelayCommand: ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null) //constructor to initialize command
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }
    

        public bool CanExecute(object parameter) //implement ICommand.CanExecute
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object parameter) //execute the command
        {
            _execute(parameter);
        }

        public event EventHandler CanExecuteChanged //event to notify UI when canExecute changes
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
