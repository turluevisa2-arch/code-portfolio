using System;

class User
{
    private string _password;
    public string Login { get; set; }

    public string Password
    {
        get { return _password; }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                Console.WriteLine("Пароль не может быть пустым!");
                return;
            }
            _password = value;
            Console.WriteLine("Пароль обновлен");
        }
    }

    public bool CheckPassword(string input)
    {
        return input == _password;
    }
}

class Program
{ 
  static void Main()
    
    {
        User user = new User();
        user.Login = "turluev";
        user.Password = "";
        user.Password = "";

        Console.Write("Введите пароль: ");
        string input = Console.ReadLine();

        if (user.CheckPassword(input))
            Console.WriteLine("Пароль верный");
        else
            Console.WriteLine("Неверный пароль");
    }
}