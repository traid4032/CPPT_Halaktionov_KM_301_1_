using System.Threading.Tasks;
using System.Windows;
using lab2_4.Entity;

namespace lab2_4.Request;

public class RegisterRequest
{
    private static int _nextUserId = 10;

    public static async Task<bool> Send(string name, string password)
    {
        await Task.Delay(150);

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Ім'я та пароль обов'язкові.");
            return false;
        }

        if (name == "admin")
        {
            MessageBox.Show("Користувач з таким іменем вже існує.");
            return false;
        }

        if (password.Length < 4)
        {
            MessageBox.Show("Пароль має містити щонайменше 4 символи.");
            return false;
        }

        // Успішна "реєстрація"
        LoginEntity.userId = _nextUserId++;
        return true;
    }
}