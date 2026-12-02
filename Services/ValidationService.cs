using System.Text.RegularExpressions;
using CarConfigurator.Models;

namespace CarConfigurator.Services;

public class ValidationService
{
    public bool Validate(Client client)
    {
        if (client.Name.Trim().Length < 2)
            return false;

        if (client.Phone.Length < 10 ||
            !client.Phone.All(char.IsDigit))
            return false;

        if (!Regex.IsMatch(
            client.Email,
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            return false;

        return true;
    }
}