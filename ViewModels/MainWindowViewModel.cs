using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Reactive;
using ACalc.Models;
using ReactiveUI;

namespace ACalc.ViewModels
{
    public class CalculatorModeItem
    {
        public CalculatorMode Mode { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }

    public class MainWindowViewModel : ViewModelBase
    {
        private double _firstValue;
        private Operation? _operation;
        private bool _isNewEntry = true;
        private string _expressionText = string.Empty;
        private string _displayText = "0";
        private CalculatorMode _currentMode = CalculatorMode.Basic;

        // Programozói módhoz: HEX és BIN formátumok
        private string _hexText = "0x0";
        private string _binText = "0b0";

        public CalculatorMode CurrentMode
        {
            get => _currentMode;
            set
            {
                this.RaiseAndSetIfChanged(ref _currentMode, value);
                this.RaisePropertyChanged(nameof(IsBasicMode));
                this.RaisePropertyChanged(nameof(IsScientificMode));
                this.RaisePropertyChanged(nameof(IsFinancialMode));
                this.RaisePropertyChanged(nameof(IsProgrammerMode));
                this.RaisePropertyChanged(nameof(CurrentModeTitle));
            }
        }

        public bool IsBasicMode => CurrentMode == CalculatorMode.Basic;
        public bool IsScientificMode => CurrentMode == CalculatorMode.Scientific;
        public bool IsFinancialMode => CurrentMode == CalculatorMode.Financial;
        public bool IsProgrammerMode => CurrentMode == CalculatorMode.Programmer;

        public string CurrentModeTitle => CurrentMode switch
        {
            CalculatorMode.Basic => "Alap",
            CalculatorMode.Scientific => "Speciális / Tudományos",
            CalculatorMode.Financial => "Pénzügyi",
            CalculatorMode.Programmer => "Programozói",
            _ => "Alap"
        };

        public ObservableCollection<CalculatorModeItem> AvailableModes { get; } = new()
        {
            new() { Mode = CalculatorMode.Basic, Title = "Alap", Icon = "🔢" },
            new() { Mode = CalculatorMode.Scientific, Title = "Speciális (Tudományos)", Icon = "🔬" },
            new() { Mode = CalculatorMode.Financial, Title = "Pénzügyi", Icon = "💰" },
            new() { Mode = CalculatorMode.Programmer, Title = "Programozói", Icon = "💻" }
        };

        public string DisplayText
        {
            get => _displayText;
            set
            {
                this.RaiseAndSetIfChanged(ref _displayText, value);
                UpdateProgrammerRepresentations();
            }
        }

        public string ExpressionText
        {
            get => _expressionText;
            set => this.RaiseAndSetIfChanged(ref _expressionText, value);
        }

        public string HexText
        {
            get => _hexText;
            set => this.RaiseAndSetIfChanged(ref _hexText, value);
        }

        public string BinText
        {
            get => _binText;
            set => this.RaiseAndSetIfChanged(ref _binText, value);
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
        public ReactiveCommand<string, Unit> ExecuteSpecialFunctionCommand { get; }
        public ReactiveCommand<CalculatorMode, Unit> SwitchModeCommand { get; }

        public MainWindowViewModel()
        {
            AddNumberCommand = ReactiveCommand.Create<int>(AddNumber);
            AddDecimalPointCommand = ReactiveCommand.Create(AddDecimalPoint);
            ExecuteOperationCommand = ReactiveCommand.Create<Operation>(ExecuteOperation);
            ExecuteSpecialFunctionCommand = ReactiveCommand.Create<string>(ExecuteSpecialFunction);
            RemoveLastNumberCommand = ReactiveCommand.Create(RemoveLastNumber);
            SwitchModeCommand = ReactiveCommand.Create<CalculatorMode>(m => CurrentMode = m);

            RxApp.DefaultExceptionHandler = Observer.Create<Exception>(
                ex => Console.WriteLine($"RxUI error: {ex.Message}"));
        }

        private void UpdateProgrammerRepresentations()
        {
            long val = (long)CurrentNumericValue;
            HexText = "0x" + val.ToString("X");
            try
            {
                BinText = "0b" + Convert.ToString(val, 2);
            }
            catch
            {
                BinText = "0b0";
            }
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
            Operation.Power => "^",
            Operation.Modulus => "Mod",
            _ => string.Empty
        };

        private static string FormatNumber(double num)
        {
            if (double.IsNaN(num) || double.IsInfinity(num))
                return "Hiba";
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
            Operation.Divide => b != 0 ? a / b : double.NaN,
            Operation.Power => Math.Pow(a, b),
            Operation.Modulus => b != 0 ? a % b : double.NaN,
            _ => b
        };

        private void ExecuteSpecialFunction(string func)
        {
            double val = CurrentNumericValue;
            double result = val;
            string expr = string.Empty;

            switch (func)
            {
                // Speciális / Tudományos
                case "SQRT":
                    result = val >= 0 ? Math.Sqrt(val) : double.NaN;
                    expr = $"√({FormatNumber(val)})";
                    break;
                case "SQR":
                    result = val * val;
                    expr = $"sqr({FormatNumber(val)})";
                    break;
                case "SIN":
                    result = Math.Sin(val * Math.PI / 180.0);
                    expr = $"sin({FormatNumber(val)}°)";
                    break;
                case "COS":
                    result = Math.Cos(val * Math.PI / 180.0);
                    expr = $"cos({FormatNumber(val)}°)";
                    break;
                case "TAN":
                    result = Math.Tan(val * Math.PI / 180.0);
                    expr = $"tan({FormatNumber(val)}°)";
                    break;
                case "PI":
                    result = Math.PI;
                    expr = "π";
                    break;
                case "LN":
                    result = val > 0 ? Math.Log(val) : double.NaN;
                    expr = $"ln({FormatNumber(val)})";
                    break;
                case "RECIPROCAL":
                    result = val != 0 ? 1.0 / val : double.NaN;
                    expr = $"1/({FormatNumber(val)})";
                    break;
                case "NEGATE":
                    result = -val;
                    break;

                // Pénzügyi
                case "VAT_ADD_27":
                    result = val * 1.27; // +27% ÁFA (Bruttósítás)
                    expr = $"{FormatNumber(val)} + 27% ÁFA =";
                    break;
                case "VAT_SUB_27":
                    result = val / 1.27; // Nettósítás 27%-os ÁFA-ból
                    expr = $"{FormatNumber(val)} Nettó (27% ÁFA nélkül) =";
                    break;
                case "VAT_ADD_5":
                    result = val * 1.05; // +5% ÁFA
                    expr = $"{FormatNumber(val)} + 5% ÁFA =";
                    break;
                case "PERCENT":
                    result = val / 100.0;
                    expr = $"{FormatNumber(val)}%";
                    break;
                case "TIP_10":
                    result = val * 1.10; // 10% Borravaló
                    expr = $"{FormatNumber(val)} + 10% Jatt =";
                    break;

                // Programozói
                case "NOT":
                    long intVal = (long)val;
                    result = ~intVal;
                    expr = $"NOT({intVal})";
                    break;
                case "SHL":
                    result = (long)val << 1;
                    expr = $"{FormatNumber(val)} << 1";
                    break;
                case "SHR":
                    result = (long)val >> 1;
                    expr = $"{FormatNumber(val)} >> 1";
                    break;
            }

            ExpressionText = expr;
            DisplayText = FormatNumber(result);
            _isNewEntry = true;
        }
    }
}
