using System.Diagnostics;

namespace Lab3withTarasov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int enter;
            bool exit = false;
            while (exit == false)
            {
                Console.WriteLine("Выберите действие:\n1. Отгадай ответ\n2. Об авторе\n3. Сортировка\n4. Выход");
                while (!int.TryParse(UserEnterStr(), out enter))
                {
                    Console.Clear();
                    Console.WriteLine("Выберите действие:\n1. Отгадай ответ\n2. Об авторе\n3. Сортировка\n4. Выход");
                }
                switch (enter)
                {
                    case 1:
                        Console.Clear();
                        GuessGame();
                        Console.Clear();
                        break;
                    case 2:
                        Console.Clear();
                        Author();
                        Console.Clear();
                        break;
                    case 3:
                        Console.Clear();
                        SortArray();
                        Console.Clear();
                        break;
                    case 4:
                        exit = ExitMenu(exit);
                        Console.Clear();
                        break;
                    default:
                        exit = false;
                        break;
                }
            }
        }
        static void GuessGame()
        {
            Console.Clear();
            double a;
            double b;
            double answer;

            Console.WriteLine("Введите значения переменных a и b");

            a = UserEnterDouble();
            b = UserEnterDouble();
            Console.Clear();

            answer = GuessFunkEval(a, b);
            if (answer != 0) Guessing(answer);
            else Console.WriteLine("Неверные значения!");

        }
        static double GuessFunkEval(double a, double b)
        {
            double num = Math.Pow(Math.Sin(a), 2) + Math.Pow(Math.Cos(b), 3);
            double denum = Math.Pow(Math.Sin(a), 3) - Math.Pow(Math.Cos(b), 2);

            if ((num >= 0 && denum > 0) || (num < 0 && denum < 0))
            {
                double answer = Math.Sqrt(num / denum);
                return answer;
            }
            else
            {
                Console.WriteLine("Ошибка вычислений!");
                Console.ReadKey();
                GuessGame();
            }
            return 0;
        }
        static void Guessing(double answer)
        {
            for (int i = 2; i > -1; i--)
            {
                Console.Clear();
                Console.WriteLine("Угадайте ответ!");
                double userAnswer = UserEnterDouble();
                Console.Clear();

                if (userAnswer == Math.Round(answer, 2))
                {
                    Console.WriteLine($"Вы угадали!\nВаш ответ:{userAnswer}\nРезультат вычислений:{Math.Round(answer, 2)}");
                    Console.WriteLine($"Количество попыток:{i + 1}");
                    Console.ReadKey();
                    i = -1;
                }
                else
                {
                    Console.WriteLine($"Вы НЕ угадали!\nВаш ответ:{userAnswer}");
                    Console.WriteLine($"Осталось попыток:{i}");
                    if (i == 0) Console.WriteLine($"Правильный ответ:{Math.Round(answer, 2)}");
                    Console.ReadKey();
                }
            }
        }
        static void Author()
        {
            Console.WriteLine("Носенко Данил Денисович группа:6101-090301D\n");
            Console.ReadKey();
        }
        static void SortArray()
        {
            int len = ArrLenEnter();
            while (len == -1)
            {
                len = ArrLenEnter();
            }

            int[] arr = ArrCreation(len);
            int[] insertionArr = ArrCopy(arr);
            int[] shellArr = ArrCopy(arr);

            var sw1 = Stopwatch.StartNew();
            insertionArr = InsertionSort(insertionArr);
            sw1.Stop();

            var sw2 = Stopwatch.StartNew();
            shellArr = ShellSort(shellArr);
            sw2.Stop();

            if (len < 10)
            {
                Console.Write("Исходный массив:");
                ArrOut(arr);
                Console.WriteLine('\n');

                Console.WriteLine("Сортировка вставками:");
                ArrOut(insertionArr);
                Console.WriteLine();
                Console.WriteLine($"Время действия: {sw1}\n");

                Console.WriteLine("Сортировка Шелла:");
                ArrOut(shellArr);
                Console.WriteLine();
                Console.WriteLine($"Время действия: {sw2}");
                Console.ReadKey();
            }
            else
            {
                ArrOut(arr);
                Console.WriteLine();
                Console.WriteLine($"Время действия сортировки вставками: {sw1}");

                Console.WriteLine($"Время действия сортировки Шелла:     {sw2}");
                Console.ReadKey();
            }
        }
        static int ArrLenEnter()
        {
            Console.WriteLine("Введите длину массива:");
            int arrLen = UserEnterInt();
            Console.Clear();
            if (!(arrLen > 0))
            {
                Console.WriteLine("Неправильная длина массива!");
                Console.ReadKey();
                Console.Clear();
                return -1;
            }
            else return arrLen;
        }
        static int[] ArrCreation(int len)
        {
            int[] arr = new int[len];
            Random rnd = new Random();
            for (int i = 0; i < len; i++)
            {
                arr[i] = rnd.Next(-1000, 1000);
            }
            return arr;
        }
        static int[] ArrCopy(int[] arr)
        {
            int[] arrNew = new int[arr.Length];
            for (int i = 0; i < arr.Length; i++) arrNew[i] = arr[i];
            return arrNew;
        }
        static int[] InsertionSort(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;

                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
            return arr;
        }
        static int[] ShellSort(int[] arr)
        {
            for (int gap = arr.Length / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < arr.Length; i++)
                {
                    int key = arr[i];
                    int j = i;

                    while (j >= gap && arr[j - gap] > key)
                    {
                        arr[j] = arr[j - gap];
                        j -= gap;
                    }
                    arr[j] = key;
                }
            }
            return arr;
        }
        static void ArrOut(int[] arr)
        {
            if (arr.Length > 10) Console.Write("Длина массива больше 10!");
            else
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    if (i != arr.Length - 1) Console.Write($"{arr[i]}, ");
                    else Console.Write($"{arr[i]}.");
                }
            }
        }
        static bool ExitMenu(bool exit)
        {
            bool exitMenu = true;
            while (exitMenu)
            {
                Console.Clear();
                Console.WriteLine("Вы уверены, что хотите выйти? y/n");
                switch (UserEnterStr())
                {
                    case "y":
                        exitMenu = false;
                        exit = true;
                        break;
                    case "n":
                        exitMenu = false;
                        break;
                    default:
                        exitMenu = true;
                        Console.Clear();
                        Console.WriteLine("Неверное значение!");
                        Console.ReadKey();
                        break;
                }
            }
            return exit;
        }
        static string UserEnterStr()
        {
            return Console.ReadLine();
        }
        static double UserEnterDouble()
        {
            if (!double.TryParse(Console.ReadLine(), out double enter))
            {
                Console.WriteLine("Неверный ввод!");
                Console.ReadKey();
            }
            return enter;
        }
        static int UserEnterInt()
        {
            if (!int.TryParse(Console.ReadLine(), out int enter))
            {
                Console.WriteLine("Неверный ввод!");
                Console.ReadKey();
            }
            return enter;
        }
    }
}