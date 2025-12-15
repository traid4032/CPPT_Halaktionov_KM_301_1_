using System.Threading.Tasks;
using System.Windows;
using lab2_4.Entity;

namespace lab2_4.Request;

public class LoginRequest
{
    public static async Task<bool> Send(string name, string password)
    {
        await Task.Delay(150);

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Будь ласка, заповніть логін і пароль.");
            return false;
        }
        
        if (name == "admin" && password == "admin")
        {
            LoginEntity.userId = 1;
            return true;
        }

        if (password.Length >= 4)
        {
            LoginEntity.userId = 2;
            return true;
        }

        MessageBox.Show("Невірне ім'я користувача або надто короткий пароль.");
        return false;
    }
}