using System;
using System.Numerics;
using System.Threading;
using System.Diagnostics; // Додано для використання Stopwatch (точного секундоміра)

namespace CSharpThreadTask_1
{
    internal class Program
    {
        // --- ПАРАМЕТРИ ---
        static int numberOfThreads = 8;
        static int step = 10;
        // -----------------

        private bool[] canStop;

        // Масив, де ми будемо зберігати випадковий час роботи для кожного потоку
        private int[] stopTimesMs;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.Unicode;
            new Program().Start();
        }

        void Start()
        {
            canStop = new bool[numberOfThreads];
            stopTimesMs = new int[numberOfThreads];

            // Об'єкт для генерації випадкових чисел
            Random rnd = new Random();

            // Запуск робочих потоків
            for (int i = 0; i < numberOfThreads; i++)
            {
                // Генеруємо випадковий час для потоку від 1000 до 10000 мілісекунд (1-10 сек)
                stopTimesMs[i] = rnd.Next(1000, 10001);

                int threadIndex = i;
                int threadId = i + 1;

                Console.WriteLine($"Запуск потоку {threadId}. Запланований час роботи: {stopTimesMs[i] / 1000.0:F1} с.");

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
            } while (!canStop[index]);

            // Виводимо також згенерований час, щоб на скріншоті було видно, що він різний
            Console.WriteLine($"Потік {id} | Сума: {sum} | Доданків: {count}");
        }

        // Метод керуючого потоку
        public void Stoper()
        {
            // Запускаємо точний таймер
            Stopwatch stopwatch = Stopwatch.StartNew();
            int stoppedCount = 0; // Лічильник зупинених потоків

            // Керуючий потік працює, поки не зупинить усі робочі потоки
            while (stoppedCount < numberOfThreads)
            {
                long elapsed = stopwatch.ElapsedMilliseconds;

                for (int i = 0; i < canStop.Length; i++)
                {
                    // Якщо потік ще працює І час його роботи вже вийшов
                    if (!canStop[i] && elapsed >= stopTimesMs[i])
                    {
                        canStop[i] = true; // Даємо дозвіл на зупинку
                        stoppedCount++;    // Фіксуємо, що зупинили ще один потік
                    }
                }
            }

            stopwatch.Stop();
        }
    }
}






























//using System;
//using System.Numerics;
//using System.Threading;

//namespace CSharpThreadTask_1
//{
//    internal class Program
//    {
//        // --- ПАРАМЕТРИ ---
//        static int numberOfThreads = 25;  // Кількість потоків
//        static int step = 10;             // Крок послідовності
//        // -----------------

//        private bool[] canStop;

//        static void Main(string[] args)
//        {
//            Console.OutputEncoding = System.Text.Encoding.Unicode;
//            new Program().Start();
//        }

//        void Start()
//        {
//            canStop = new bool[numberOfThreads];

//            // Запуск робочих потоків
//            for (int i = 0; i < numberOfThreads; i++)
//            {
//                int threadIndex = i;
//                int threadId = i + 1;

//                Thread worker = new Thread(() => Calculator(threadId, step, threadIndex));
//                worker.Start();
//            }

//            // Запуск керуючого потоку
//            Thread stoper = new Thread(Stoper);
//            stoper.Start();
//        }

//        // Метод робочого потоку
//        void Calculator(int id, int seqStep, int index)
//        {
//            BigInteger sum = 0;
//            long currentTerm = 0;
//            long count = 0;

//            do
//            {
//                sum += currentTerm;
//                currentTerm += seqStep;
//                count++;
//            } while (!canStop[index]);

//            Console.WriteLine($"Потік {id} | Сума: {sum} | Доданків: {count}");
//        }

//        // Метод керуючого потоку
//        public void Stoper()
//        {
//            // Створюємо об'єкт для генерації випадкових чисел
//            Random rnd = new Random();

//            for (int i = 0; i < canStop.Length; i++)
//            {
//                // Генеруємо випадковий час затримки від 1000 до 10000 мілісекунд (1-10 секунд)
//                int randomDelayMs = rnd.Next(1000, 10001);

//                // Чекаємо цю випадкову кількість часу перед тим, як зупинити потік
//                Thread.Sleep(randomDelayMs);

//                // Видаємо дозвіл на зупинку конкретному потоку
//                canStop[i] = true;

//                Console.WriteLine($"[Контролер]: Зупинено потік {i + 1} після паузи {randomDelayMs / 1000.0:F1} с.");
//            }
//        }
//    }
//}



































//using System;
//using System.Numerics; // Необхідно для використання BigInteger
//using System.Threading;

//namespace CSharpThreadTask_1
//{
//    internal class Program
//    {
//        // --- ПАРАМЕТРИ ---
//        static int numberOfThreads = 25;  // Змінювана кількість потоків
//        static int step = 10;             // Крок послідовності
//        static int delayMs = 2000;       // Затримка керуючого потоку (2 секунди)
//        // -----------------

//        // Масив прапорців для роздільної зупинки кожного потоку
//        private bool[] canStop;

//        static void Main(string[] args)
//        {
//            Console.OutputEncoding = System.Text.Encoding.Unicode;
//            new Program().Start();
//        }

//        void Start()
//        {
//            // Ініціалізуємо масив дозволів відповідно до кількості потоків
//            canStop = new bool[numberOfThreads];

//            // Запуск робочих потоків
//            for (int i = 0; i < numberOfThreads; i++)
//            {
//                // У C# важливо скопіювати змінну циклу для коректної роботи замикання (closure)
//                int threadIndex = i;
//                int threadId = i + 1;

//                // Передаємо параметри у метод потоку через лямбда-вираз
//                Thread worker = new Thread(() => Calculator(threadId, step, threadIndex));
//                worker.Start();
//            }

//            // Запуск керуючого потоку
//            Thread stoper = new Thread(Stoper);
//            stoper.Start();
//        }

//        // Метод робочого потоку
//        void Calculator(int id, int seqStep, int index)
//        {
//            BigInteger sum = 0;
//            long currentTerm = 0;
//            long count = 0;

//            do
//            {
//                sum += currentTerm;
//                currentTerm += seqStep;
//                count++;

//                // Перевіряємо дозвіл на зупинку саме для цього потоку за його індексом
//            } while (!canStop[index]);

//            Console.WriteLine($"Потік {id} | Сума: {sum} | Доданків: {count}");
//        }

//        // Метод керуючого потоку
//        public void Stoper()
//        {
//            for (int i = 0; i < canStop.Length; i++)
//            {
//                // Чекаємо заданий час перед зупинкою наступного
//                Thread.Sleep(delayMs);

//                // Видаємо дозвіл на зупинку конкретному потоку
//                canStop[i] = true;
//            }
//        }
//    }
//}