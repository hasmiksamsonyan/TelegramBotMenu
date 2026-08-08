using System;

namespace TelegramBotMenu
{
    class Program
    {
        static string userName = null;

        static void Main(string[] args)
        {
            Console.WriteLine("Добро пожаловать в Телеграм бот!");
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("/start - начать работу с ботом");
            Console.WriteLine("/help - получить справку");
            Console.WriteLine("/info - информация о программе");
            Console.WriteLine("/echo [текст] - повторить ваш текст (доступно после /start)");
            Console.WriteLine("/exit - выйти из программы");
            Console.WriteLine();

            
            bool isRunning = true;
            while (isRunning)
            {
                Console.Write("Введите команду: ");
                string input = Console.ReadLine();

               
                if (input == "/start")
                {
                    ProcessStartCommand();
                }
                else if (input == "/help")
                {
                    ProcessHelpCommand();
                }
                else if (input == "/info")
                {
                    ProcessInfoCommand();
                }
                else if (input == "/exit")
                {
                    Console.WriteLine("До свидания!");
                    isRunning = false;
                }
                else if (input.StartsWith("/echo "))
                {
                    ProcessEchoCommand(input);
                }
                else
                {
                    Console.WriteLine("Неизвестная команда. Используйте /help для списка команд.");
                }

                Console.WriteLine(); 
            }
        }

        static void ProcessStartCommand()
        {
            Console.Write("Введите ваше имя: ");
            userName = Console.ReadLine();

            if (string.IsNullOrEmpty(userName))
            {
                Console.WriteLine("Вы не ввели имя. Попробуйте еще раз.");
                userName = null;
            }
            else
            {
                Console.WriteLine($"Привет, {userName}! Я ваш бот. Чем могу помочь?");
            }
        }

        
        static void ProcessHelpCommand()
        {
            Console.WriteLine("Справка по командам:");
            Console.WriteLine("/start - начать работу и ввести имя");
            Console.WriteLine("/help - показать справку");
            Console.WriteLine("/info - показать информацию о программе");
            Console.WriteLine("/echo [текст] - повторить ваш текст (доступно после /start)");
            Console.WriteLine("/exit - выйти из программы");
        }

       
        static void ProcessInfoCommand()
        {
            Console.WriteLine("Версия программы: 1.0.0");
            Console.WriteLine("Дата создания: 01.08.2026");
            Console.WriteLine("Язык: C#");
            Console.WriteLine("Основа: Консольное приложение");
        }

    
        static void ProcessEchoCommand(string fullCommand)
        {
           
            if (string.IsNullOrEmpty(userName))
            {
                Console.WriteLine("Сначала используйте команду /start, чтобы представиться!");
                return;
            }


            string echoText = fullCommand.Substring(6); 

            
            if (string.IsNullOrEmpty(echoText))
            {
                Console.WriteLine($"{userName}, вы не ввели текст для повтора. Используйте: /echo [текст]");
            }
            else
            {
                Console.WriteLine($"{userName}, вы сказали: {echoText}");
            }
        }
    }
}