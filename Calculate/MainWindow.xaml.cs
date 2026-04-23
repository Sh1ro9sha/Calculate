using System;
using System.Collections.Generic;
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

namespace Calculate
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string currentNumber = "";
        private string previousNumber = "";
        private string operation = "";
        private bool isNewOperation = true;

        public MainWindow()
        {
            InitializeComponent();
            DisplayTextBox.Text = "0";
        }
        private void NumberButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string number = button.Tag.ToString();

            if (isNewOperation)
            {
                currentNumber = "";
                isNewOperation = false;
            }

            if (number == ".")
            {
                if (currentNumber.Contains("."))
                    return;
                if (string.IsNullOrEmpty(currentNumber))
                    currentNumber = "0";
            }
            currentNumber += number;
            DisplayTextBox.Text = currentNumber;
        }
        private void OperationButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string op = button.Tag.ToString();
            if (!string.IsNullOrEmpty(previousNumber) && !string.IsNullOrEmpty(currentNumber) && !isNewOperation)
            {
                Calculate();
            }
            if (!string.IsNullOrEmpty(currentNumber))
            {
                previousNumber = currentNumber;
            }
            else if (string.IsNullOrEmpty(previousNumber))
            {
                previousNumber = "0";
            }

            operation = op;
            isNewOperation = true;
        }
        private void EqualButton_Click(object sender, RoutedEventArgs e)
        {
            Calculate();
            operation = "";
        }
        private void Calculate()
        {
            if (string.IsNullOrEmpty(previousNumber) || string.IsNullOrEmpty(currentNumber) || string.IsNullOrEmpty(operation))
                return;

            try
            {
                double num1 = Convert.ToDouble(previousNumber);
                double num2 = Convert.ToDouble(currentNumber);
                double result = 0;

                switch (operation)
                {
                    case "+":
                        result = num1 + num2;
                        break;
                    case "-":
                        result = num1 - num2;
                        break;
                    case "*":
                        result = num1 * num2;
                        break;
                    case "/":
                        if (num2 != 0)
                            result = num1 / num2;
                        else
                        {
                            MessageBox.Show("Деление на ноль невозможно!", "Ошибка",
                                          MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        break;
                }

                DisplayTextBox.Text = result.ToString();
                currentNumber = result.ToString();
                previousNumber = "";
                isNewOperation = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка вычисления: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}