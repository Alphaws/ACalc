using System;
using System.Globalization;
using System.Reactive;
using ACalc.Models;
using ReactiveUI;

namespace ACalc.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private double _firstValue;
        private Operation? _operation;
        private bool _isNewEntry = true;
        private string _expressionText = string.Empty;
        private string _displayText = "0";

        public string DisplayText
        {
            get => _displayText;
            set => this.RaiseAndSetIfChanged(ref _displayText, value);
        }

        public string ExpressionText
        {
            get => _expressionText;
            set => this.RaiseAndSetIfChanged(ref _expressionText, value);
        }

        public double CurrentNumericValue
        {
            get
            {
                if (double.TryParse(DisplayText, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                    return val;
                return 0;
            }
        }

        public ReactiveCommand<int, Unit> AddNumberCommand { get; }
        public ReactiveCommand<Unit, Unit> AddDecimalPointCommand { get; }
        public ReactiveCommand<Unit, Unit> RemoveLastNumberCommand { get; }
        public ReactiveCommand<Operation, Unit> ExecuteOperationCommand { get; }

        public MainWindowViewModel()
        {
            AddNumberCommand = ReactiveCommand.Create<int>(AddNumber);
            AddDecimalPointCommand = ReactiveCommand.Create(AddDecimalPoint);
            ExecuteOperationCommand = ReactiveCommand.Create<Operation>(ExecuteOperation);
            RemoveLastNumberCommand = ReactiveCommand.Create(RemoveLastNumber);

            RxApp.DefaultExceptionHandler = Observer.Create<Exception>(
                ex => Console.WriteLine($"RxUI error: {ex.Message}"));
        }

        private void AddNumber(int value)
        {
            if (_isNewEntry || DisplayText == "0")
            {
                DisplayText = value.ToString(CultureInfo.InvariantCulture);
                _isNewEntry = false;
            }
            else
            {
                DisplayText += value.ToString(CultureInfo.InvariantCulture);
            }
        }

        private void AddDecimalPoint()
        {
            if (_isNewEntry)
            {
                DisplayText = "0.";
                _isNewEntry = false;
            }
            else if (!DisplayText.Contains('.'))
            {
                DisplayText += ".";
            }
        }

        public void ClearScreen()
        {
            DisplayText = "0";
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
            if (_isNewEntry) return;

            if (DisplayText.Length > 1)
            {
                DisplayText = DisplayText[..^1];
                if (DisplayText == "-")
                    DisplayText = "0";
            }
            else
            {
                DisplayText = "0";
                _isNewEntry = true;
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

        private static string FormatNumber(double num)
        {
            // Ha egész szám, tizedes nélkül írjuk ki, ha tört, max 8 tizedesjegyig
            return num.ToString("0.########", CultureInfo.InvariantCulture);
        }

        private void ExecuteOperation(Operation operation)
        {
            if (operation == Operation.Result)
            {
                if (_operation.HasValue)
                {
                    double prev = _firstValue;
                    double curr = CurrentNumericValue;
                    string symbol = GetOperatorSymbol(_operation.Value);

                    double result = Calculate(_firstValue, curr, _operation.Value);
                    ExpressionText = $"{FormatNumber(prev)} {symbol} {FormatNumber(curr)} =";
                    DisplayText = FormatNumber(result);

                    _firstValue = result;
                    _operation = null;
                    _isNewEntry = true;
                }
            }
            else
            {
                if (_operation.HasValue && !_isNewEntry)
                {
                    _firstValue = Calculate(_firstValue, CurrentNumericValue, _operation.Value);
                    DisplayText = FormatNumber(_firstValue);
                }
                else
                {
                    _firstValue = CurrentNumericValue;
                }

                _operation = operation;
                _isNewEntry = true;
                ExpressionText = $"{FormatNumber(_firstValue)} {GetOperatorSymbol(operation)}";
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
