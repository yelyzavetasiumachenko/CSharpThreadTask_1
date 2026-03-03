using System;
using System.Numerics; // Необхідно для використання BigInteger
using System.Threading;

namespace CSharpThreadTask_1
{
    internal class Program
    {
        // --- ПАРАМЕТРИ ---
        static int numberOfThreads = 25;  // Змінювана кількість потоків
        static int step = 10;             // Крок послідовності
        static int delayMs = 2000;       // Затримка керуючого потоку (2 секунди)
        // -----------------

        // Масив прапорців для роздільної зупинки кожного потоку
        private bool[] canStop;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.Unicode;
            new Program().Start();
        }

        void Start()
        {
            // Ініціалізуємо масив дозволів відповідно до кількості потоків
            canStop = new bool[numberOfThreads];

            // Запуск робочих потоків
            for (int i = 0; i < numberOfThreads; i++)
            {
                // У C# важливо скопіювати змінну циклу для коректної роботи замикання (closure)
                int threadIndex = i;
                int threadId = i + 1;

                // Передаємо параметри у метод потоку через лямбда-вираз
                Thread worker = new Thread(() => Calculator(threadId, step, threadIndex));
                worker.Start();
            }

            // Запуск керуючого потоку
            Thread stoper = new Thread(Stoper);
            stoper.Start();
        }

        // Метод робочого потоку
        void Calculator(int id, int seqStep, int index)
        {
            BigInteger sum = 0;
            long currentTerm = 0;
            long count = 0;

            do
            {
                sum += currentTerm;
                currentTerm += seqStep;
                count++;

                // Перевіряємо дозвіл на зупинку саме для цього потоку за його індексом
            } while (!canStop[index]);

            Console.WriteLine($"Потік {id} | Сума: {sum} | Доданків: {count}");
        }

        // Метод керуючого потоку
        public void Stoper()
        {
            for (int i = 0; i < canStop.Length; i++)
            {
                // Чекаємо заданий час перед зупинкою наступного
                Thread.Sleep(delayMs);

                // Видаємо дозвіл на зупинку конкретному потоку
                canStop[i] = true;
            }
        }
    }
}