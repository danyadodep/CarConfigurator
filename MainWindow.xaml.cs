using System.Windows;
using System.Windows.Controls;
using CarConfigurator.Models;
using CarConfigurator.Services;

namespace CarConfigurator;

public partial class MainWindow : Window
{
    private int currentStep = 1;

    private readonly CarConfiguration config = new();

    private readonly ValidationService validator = new();

    private readonly IPriceCalculator calculator =
        new PriceCalculator();

    private readonly List<Car> cars = new()
    {
        new Car("Lada Granta", 900000),
        new Car("Lada Vesta", 1500000),
        new Car("Lada Niva", 1300000)
    };

    public MainWindow()
    {
        InitializeComponent();
        ShowPage();
    }

    private void SaveData()
    {
        if (CarBox.SelectedIndex >= 0)
            config.SelectedCar = cars[CarBox.SelectedIndex];

        if (EngineBox.SelectedIndex >= 0)
            config.Engine = EngineBox.SelectedIndex == 1
                ? "Турбо"
                : "Бензиновый";

        if (ColorBox.SelectedIndex >= 0)
        {
            config.Color = ColorBox.SelectedIndex switch
            {
                1 => "Металлик",
                2 => "Красный",
                _ => "Белый"
            };
        }

        config.Options.Clear();

        if (AirBox.IsChecked == true)
            config.Options.Add("Кондиционер");

        if (SeatBox.IsChecked == true)
            config.Options.Add("Подогрев сидений");

        if (CameraBox.IsChecked == true)
            config.Options.Add("Камера заднего вида");

        if (WheelsBox.IsChecked == true)
            config.Options.Add("Легкосплавные диски");

        config.DownPaymentPercent =
            (decimal)PaymentSlider.Value;

        config.LoanMonths =
            (int)MonthsSlider.Value;

        config.Client.Name = NameBox.Text;
        config.Client.Phone = PhoneBox.Text;
        config.Client.Email = EmailBox.Text;
    }

    private void ShowPage()
    {
        Page1.Visibility = Visibility.Collapsed;
        Page2.Visibility = Visibility.Collapsed;
        Page3.Visibility = Visibility.Collapsed;
        Page4.Visibility = Visibility.Collapsed;
        Page5.Visibility = Visibility.Collapsed;

        switch (currentStep)
        {
            case 1:
                Page1.Visibility = Visibility.Visible;
                break;

            case 2:
                Page2.Visibility = Visibility.Visible;
                break;

            case 3:
                Page3.Visibility = Visibility.Visible;
                UpdatePrice();
                break;

            case 4:
                Page4.Visibility = Visibility.Visible;
                UpdateCredit();
                break;

            case 5:
                Page5.Visibility = Visibility.Visible;
                UpdateFinalResult();
                break;
        }

        Progress.Value = currentStep;

        NextButton.Visibility = currentStep == 5
            ? Visibility.Collapsed
            : Visibility.Visible;

        SendButton.Visibility = currentStep == 5
            ? Visibility.Visible
            : Visibility.Collapsed;

        ValidateClient();
    }

    private void Next_Click(object sender, RoutedEventArgs e)
    {
        SaveData();

        if (currentStep < 5)
        {
            currentStep++;
            ShowPage();
        }
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        if (currentStep == 5 && !validator.Validate(config.Client))
        {
            var answer = MessageBox.Show(
                "Введённые контактные данные будут потеряны. Продолжить?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (answer != MessageBoxResult.Yes)
                return;

            NameBox.Clear();
            PhoneBox.Clear();
            EmailBox.Clear();
        }

        SaveData();

        if (currentStep > 1)
        {
            currentStep--;
            ShowPage();
        }
    }

    private void UpdatePrice()
    {
        SaveData();

        PriceResult.Text =
            $"Модель: {config.SelectedCar?.Name}\n\n" +
            $"Базовая цена: {config.SelectedCar?.BasePrice:N0} ₽\n" +
            $"Двигатель: {config.EnginePrice:N0} ₽\n" +
            $"Цвет: {config.ColorPrice:N0} ₽\n" +
            $"Опции: {config.OptionsPrice:N0} ₽\n\n" +
            $"ИТОГО: {calculator.Calculate(config):N0} ₽";
    }

    private void Credit_Changed(
        object sender,
        RoutedPropertyChangedEventArgs<double> e)
    {
        if (IsInitialized)
            UpdateCredit();
    }

    private void UpdateCredit()
    {
        SaveData();

        PercentText.Text =
            $"Первоначальный взнос: {PaymentSlider.Value}%";

        MonthsText.Text =
            $"Срок: {(int)MonthsSlider.Value} месяцев";

        CreditResult.Text =
            $"Стоимость автомобиля: {config.TotalPrice:N0} ₽\n\n" +
            $"Первоначальный взнос: {config.DownPayment:N0} ₽\n\n" +
            $"Сумма кредита: {config.CreditAmount:N0} ₽\n\n" +
            $"Ежемесячный платёж: {config.MonthlyPayment:N2} ₽";
    }

    private void UpdateFinalResult()
    {
        SaveData();

        FinalResult.Text =
            $"Автомобиль: {config.SelectedCar?.Name}\n" +
            $"Двигатель: {config.Engine}\n" +
            $"Цвет: {config.Color}\n" +
            $"Стоимость: {config.TotalPrice:N0} ₽\n" +
            $"Первоначальный взнос: {config.DownPayment:N0} ₽\n" +
            $"Ежемесячный платёж: {config.MonthlyPayment:N2} ₽";
    }

    private void Client_Changed(
        object sender,
        TextChangedEventArgs e)
    {
        ValidateClient();
    }

    private void ValidateClient()
    {
        if (NameBox == null ||
            PhoneBox == null ||
            EmailBox == null)
            return;

        config.Client.Name = NameBox.Text;
        config.Client.Phone = PhoneBox.Text;
        config.Client.Email = EmailBox.Text;

        SendButton.IsEnabled =
            currentStep == 5 &&
            validator.Validate(config.Client);
    }

    private void Send_Click(object sender, RoutedEventArgs e)
    {
        SaveData();

        if (!validator.Validate(config.Client))
        {
            MessageBox.Show("Проверьте введённые данные.");
            return;
        }

        MessageBox.Show(
            "Заявка успешно оформлена!\n\n" +
            $"Клиент: {config.Client.Name}\n" +
            $"Автомобиль: {config.SelectedCar?.Name}\n" +
            $"Стоимость: {config.TotalPrice:N0} ₽\n" +
            $"Телефон: {config.Client.Phone}",
            "Заявка",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}