using Tyuiu.RomanMO.Sprint5.Task1.V21.Lib;

namespace Tyuiu.RomanMO.Sprint5.Task1.V21
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #5 | Выполнил: Роман М. О. | ПКТб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #21                                                             *");
            Console.WriteLine("* Выполнил: Роман Матвей Олегович | ПКТб-26-1                             *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Табулировать F(x) = (2x - 3)/(cos(x) - 2x) + 5x - sin(x).               *");
            Console.WriteLine("* Диапазон [-5, 5], шаг 1. При делении на ноль вернуть 0.                 *");
            Console.WriteLine("* Округлить до двух знаков, сохранить в OutPutFileTask1.txt.              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int StartValue = -5;
            int StopValue = 5;
            Console.WriteLine($"Начальное значение = {StartValue}");
            Console.WriteLine($"Конечное значение = {StopValue}");
            string res = ds.SaveToFileTextData(StartValue, StopValue);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine($"Файл: {res}");
            Console.WriteLine("X\tF(x)");
            string[] values = File.ReadAllLines(res);
            for (int i = 0; i < values.Length; i++)
            {
                Console.WriteLine($"{StartValue + i}\t{values[i]}");
            }

        }
    }
}
