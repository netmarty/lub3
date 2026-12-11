using System.Diagnostics;

namespace Lub_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool rabotaet = true;

            while (rabotaet)
            {
                Console.WriteLine("Выберите пункт меню:");
                Console.WriteLine("1. Игра угадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход");
                string choose = Console.ReadLine();

                switch (choose)
                {
                    case "1":
                        Task();
                        break;
                    case "2":
                        Info();
                        break;
                    case "3":
                        int proverka = InputMasLenght();
                        int[] mass = MakeMass(proverka);
                        Console.WriteLine("Созданный массив: ");
                        PrintMass(mass);
                        int[] mass1 = CloneMass(mass);
                        int[] mass2 = CloneMass(mass);
                        Stopwatch stopwatch = Stopwatch.StartNew();
                        ShellSort(mass1.Length, mass1);
                        stopwatch.Stop();
                        
                        Console.WriteLine($"Время сортировки Шелла: {stopwatch.Elapsed.TotalMilliseconds} мс");
                        PrintMass(mass1);
                        Stopwatch stopwatch2 = Stopwatch.StartNew();
                        InsertionSort(mass2);
                        stopwatch2.Stop();
                        
                        Console.WriteLine($"Время сортировки Вставкой: {stopwatch2.Elapsed.TotalMilliseconds} мс");
                        PrintMass(mass2);
                        break;


                    case "4":
                        rabotaet = York();
                        break;

                    default:

                        Console.WriteLine("Error");
                        break;

                }
            }
        }
        static void Info()
        {
            Console.WriteLine("Маслов Никита Игоревич");
            Console.WriteLine("6104-090301D");
        }

        static bool York()
        {
            Console.WriteLine("Вы действительно хотите выйти? (д/н): ");
            string exit = Console.ReadLine();
            bool rabotaet = true;

            if (exit == "д")
            {
                rabotaet = false;
            }
            else if (exit == "н")
            {
                Console.WriteLine("Вы остались в программе");
            }

            else
            {
                Console.WriteLine("Error!");
            }
            return rabotaet;
        }
        static int InputMasLenght()
        {
            Console.WriteLine("Введите длину массива: ");
            int value = 0;
            while (!(int.TryParse(Console.ReadLine(), out value)))
            {

                Console.WriteLine("Ошибка введите целое число!");

            }

            return value;



        }

        static int[] MakeMass(int value)
        {
            int[] mass = new int[value];
            Random random = new Random();
            for (int i = 0; i < value; i++)
            {
                mass[i] = random.Next(1, 100);

            }

            return mass;

        }

        static int[] CloneMass(int[] mass)
        {
            int[] clone = new int[mass.Length];
            for (int i = 0; i < mass.Length; i++)
            {
                clone[i] = mass[i];
            }
            return clone;
        }

        static void PrintMass(int[] mass)
        {
            if (mass.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");


            }
            else
            {
                for (int i = 0; i < mass.Length; i++)
                {
                    Console.WriteLine(mass[i]);
                }
            }
        }

        static void ShellSort(int n, int[] mass)
        {
            int i, j, step;
            int tmp;
            for (step = n / 2; step > 0; step /= 2)
                for (i = step; i < n; i++)
                {
                    tmp = mass[i];
                    for (j = i; j >= step; j -= step)
                    {
                        if (tmp < mass[j - step])
                            mass[j] = mass[j - step];
                        else
                            break;
                    }
                    mass[j] = tmp;
                }
        }

        static void InsertionSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 1; i < n; i++)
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
        }


        static double CheckInput()
        {
            double value = 0;
            while (!(double.TryParse(Console.ReadLine(), out value)))
            {
                Console.WriteLine("Ошибка введите число с запятой!");
            }
            return value;
        }

        static void Task()
        {
            Console.WriteLine("Функция: sin^2(log5(b)/√cos(2a)");
            double a = 0;
            double b = 0;
            double cos2a = 0;
            bool nornInput = false;
            bool ad = false;
            bool ads = false;




            cos2a = Math.Cos(2 * a);
            while (!ad)
            {
                Console.WriteLine("Введите число а: ");
                a = CheckInput();

                if (cos2a <= 0)
                {
                    Console.WriteLine("Ошибка: cos2a должен быть строго больше нуля");
                }
                else
                {
                    ad = true;
                }
            }
            while (!ads)
            {
                Console.WriteLine("Введите число b: ");
                b = CheckInput();
                if (b <= 0)
                {
                    Console.WriteLine("Ошибка: аргумент логарифма b должен быть строго больше нуля");
                }
                else
                {
                    ads = true;
                }
            }


            double log = Math.Log(b, 5);
            double ccos = Math.Sqrt(cos2a);
            double delen = log / ccos;
            double sinValue = Math.Sin(delen);
            double answer = sinValue * sinValue;
            double raunded = Math.Round(answer, 2);
            double rez = 0;
            int count = 0;
            bool exit = true;

            while (count < 3 && exit == true)
            {
                Console.WriteLine("Введите ответ: ");
                rez = Math.Round(CheckInput(), 2);

                if (raunded == rez)
                {
                    Console.WriteLine("Ответ верный");
                    exit = false;
                }
                else
                {
                    int trys = 2 - count;
                    Console.WriteLine("Ответ неверный, осталось попыток: " + trys);
                    count++;
                }

            }

        }
    }
}

