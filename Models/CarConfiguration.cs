using System.Collections.Generic;
using System.Linq;

namespace CarConfigurator.Models;

public class CarConfiguration
{
    public Car? SelectedCar { get; set; }

    public string Engine { get; set; } = "Бензиновый";

    public string Color { get; set; } = "Белый";

    public List<string> Options { get; set; } = new();

    public decimal DownPaymentPercent { get; set; } = 20;

    public int LoanMonths { get; set; } = 60;

    public Client Client { get; set; } = new();

    public decimal EnginePrice =>
        Engine == "Турбо" ? 150000 : 0;

    public decimal ColorPrice =>
        Color switch
        {
            "Металлик" => 30000,
            "Красный" => 20000,
            _ => 0
        };

    public decimal OptionsPrice =>
        Options.Sum(option => option switch
        {
            "Кондиционер" => 50000,
            "Подогрев сидений" => 20000,
            "Камера заднего вида" => 15000,
            "Легкосплавные диски" => 40000,
            _ => 0
        });

    public decimal TotalPrice =>
        (SelectedCar?.BasePrice ?? 0) +
        EnginePrice +
        ColorPrice +
        OptionsPrice;

    public decimal DownPayment =>
        TotalPrice * DownPaymentPercent / 100;

    public decimal CreditAmount =>
        TotalPrice - DownPayment;

    public decimal MonthlyPayment =>
        LoanMonths > 0 ? CreditAmount / LoanMonths : 0;
}