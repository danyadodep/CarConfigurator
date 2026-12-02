using CarConfigurator.Models;

namespace CarConfigurator.Services;

public interface IPriceCalculator
{
    decimal Calculate(CarConfiguration config);
}

public class PriceCalculator : IPriceCalculator
{
    public decimal Calculate(CarConfiguration config)
    {
        return config.TotalPrice;
    }
}