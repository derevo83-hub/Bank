/*
 * Банковская задача для крутого Богдана. 
 * Входные данные: сумма и срок вклада
 * Выходные данные: сумма на счету в конце срока 
 * Банковский процент - дсч(датчик случайных чисел
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBankD
{
    internal class Program
    {
        /// <summary>
        /// Точка входа/выхода из  приложения
        /// </summary>
        /// <param name="args">Параметры командной строки</param>
        static void Main(string[] args)
        {
            //Объявление величин
            double summa, percent, bonusInDay, bonusTotal ;
            string temp;
            int countDays;

            //оформление консоли
            Console.Title = "Банковская задача";
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.BackgroundColor = ConsoleColor.DarkGreen;
            Console.Clear();
            //Ввод данных с клавиатуры
            summa = 0;
            Console.Write("Введите сумму вклада: "); //монитор
            temp = Console.ReadLine();
            try
            {
                //Опасные комнады\нестабильные команды
                summa = Convert.ToDouble(temp);
            }
            catch (Exception)

            {

                //обработка возможного сбоя
                Console.ForegroundColor= ConsoleColor.Red;
                Console.WriteLine("Вы ошиблись при сумме ввода счета. Приложение будет завершено");
                Console.ReadKey();
                //return;
                return; // Завершение приложения
            }

            Console.Write("Введите срок вклада: "); //монитор
            temp = Console.ReadLine();
            try
            {
                //Опасные команды\нестабильные команды
                countDays = Convert.ToInt32(temp);
            }
            catch (Exception)

            {

                //обработка возможного сбоя
                Console.WriteLine("Вы ошиблись при сумме ввода счета. Приложение будет завершено");
                Console.ReadKey();
                //return;
                return; // Завершение приложения
            }
            Console.WriteLine("Ваши данные приняты");
            //клавиатура
            //Получения банковского процента при помощи рандом
            Random random = new Random();   //создан объект

            percent = 5.25 + random.NextDouble() * (15.86 - 5.25 + 1);
            Console.WriteLine("Вам назначен банковский годовой процент, равный {0:N2}% ", percent);
            //Банковские расчеты

            bonusInDay = percent / 100 / 365 * summa;
            bonusTotal = bonusInDay * countDays;
            summa += bonusTotal; // сумма на счету

            //Вывод результата
            Console.WriteLine("Сумма вашего дохода = {0:N2} руб", bonusTotal);
            Console.WriteLine("Сумма на вашем счету = {0:N2} руб", summa);
            Console.ReadKey();
        }
    }
}
