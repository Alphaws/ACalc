using System;
using System.Reactive;
using ACalc.Models;
using ReactiveUI;

namespace ACalc.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private double _firstValue;
        private double _secondValue;
        private Operation? _operation;
        private bool _isNewEntry = true;
        private string _expressionText = string.Empty;

        public double ShownValue
        {
            get => _secondValue;
            set => this.RaiseAndSetIfChanged(ref _secondValue, value);
        }

        public string ExpressionText
        {
            get => _expressionText;
            set => this.RaiseAndSetIfChanged(ref _expressionText, value);
        }

        public ReactiveCommand<int, Unit> AddNumberCommand { get; }
        public ReactiveCommand<Unit, Unit> RemoveLastNumberCommand { get; }
        public ReactiveCommand<Operation, Unit> ExecuteOperationCommand { get; }

        public MainWindowViewModel()
        {
            AddNumberCommand = ReactiveCommand.Create<int>(AddNumber);
            ExecuteOperationCommand = ReactiveCommand.Create<Operation>(ExecuteOperation);
            RemoveLastNumberCommand = ReactiveCommand.Create(RemoveLastNumber);

            RxApp.DefaultExceptionHandler = Observer.Create<Exception>(
                ex => Console.WriteLine($"RxUI error: {ex.Message}"));
        }

        private void AddNumber(int value)
        {
            if (_isNewEntry)
            {
                ShownValue = value;
                _isNewEntry = false;
            }
            else
            {
                ShownValue = ShownValue * 10 + value;
            }
        }

        public void ClearScreen()
        {
            ShownValue = 0;
            _firstValue = 0;
            _operation = null;
            _isNewEntry = true;
            ExpressionText = string.Empty;
        }

        public void Exit()
        {
            Environment.Exit(0);
        }

        public void RemoveLastNumber()
        {
            if (!_isNewEntry)
            {
                ShownValue = Math.Truncate(ShownValue / 10);
            }
        }

        private static string GetOperatorSymbol(Operation op) => op switch
        {
            Operation.Add => "+",
            Operation.Subtract => "−",
            Operation.Multiply => "×",
            Operation.Divide => "÷",
            _ => string.Empty
        };

        private void ExecuteOperation(Operation operation)
        {
            if (operation == Operation.Result)
            {
                if (_operation.HasValue)
                {
                    double prev = _firstValue;
                    double curr = _secondValue;
                    string symbol = GetOperatorSymbol(_operation.Value);

                    double result = Calculate(_firstValue, _secondValue, _operation.Value);
                    ExpressionText = $"{prev:N0} {symbol} {curr:N0} =";
                    ShownValue = result;

                    _firstValue = result;
                    _operation = null;
                    _isNewEntry = true;
                }
            }
            else
            {
                if (_operation.HasValue && !_isNewEntry)
                {
                    _firstValue = Calculate(_firstValue, _secondValue, _operation.Value);
                    ShownValue = _firstValue;
                }
                else
                {
                    _firstValue = ShownValue;
                }

                _operation = operation;
                _isNewEntry = true;
                ExpressionText = $"{_firstValue:N0} {GetOperatorSymbol(operation)}";
            }
        }

        private static double Calculate(double a, double b, Operation op) => op switch
        {
            Operation.Add => a + b,
            Operation.Subtract => a - b,
            Operation.Multiply => a * b,
            Operation.Divide => b != 0 ? a / b : 0,
            _ => b
        };
    }
}
