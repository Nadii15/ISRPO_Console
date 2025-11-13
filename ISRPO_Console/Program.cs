namespace ISRPO_Console
{
    internal class Program
    {
        static Random r = new Random();

        static void Main()
        {
            Console.WriteLine(" Тест по арифметике");
            Console.WriteLine("====================");

            int totalQuestions = GetInt("Сколько вопросов? (по умолчанию 5): ", 5);
            int maxNumber = GetInt("Максимальное число (по умолчанию 20): ", 20);

            int correct = 0;

            for (int i = 1; i <= totalQuestions; i++)
            {
                Console.WriteLine($"Вопрос {i} из {totalQuestions}");
                var (a, b, op, answer) = GenerateProblem(maxNumber);

                Console.Write($"{a} {op} {b} = ");

                int userAnswer = GetInt("Ваш ответ: ", fallback: int.MinValue, allowRetry: true);

                if (userAnswer == answer)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Верно!");
                    Console.ResetColor();
                    correct++;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Неверно. Правильный ответ: {answer}");
                    Console.ResetColor();
                }
            }

            double score = (double)correct / totalQuestions * 100;
            Console.WriteLine($" Результат: {correct} из {totalQuestions} ({score:F0}%)");

            if (score == 100) Console.WriteLine("Отлично! Вы гений!");
            else if (score >= 80) Console.WriteLine("Хорошо!");
            else if (score >= 60) Console.WriteLine("Удовлетворительно.");
            else Console.WriteLine("Попробуйте ещё раз — тренировка улучшает результат!");
        }

        static (int a, int b, char op, int answer) GenerateProblem(int max)
        {
            int a = r.Next(1, max + 1);
            int b = r.Next(1, max + 1);
            char op = GetRandomOperator();


            if (op == '/')
            {

                b = r.Next(1, max / 2 + 1);
                a = b * r.Next(1, max / b + 1);
                a = Math.Min(a, max);
            }

            int answer = op switch
            {
                '+' => a + b,
                '-' => a - b,
                '*' => a * b,
                '/' => a / b,
                _ => throw new InvalidOperationException()
            };

            return (a, b, op, answer);
        }

        static char GetRandomOperator()
        {
            string ops = "+-*/";
            return ops[r.Next(ops.Length)];
        }

        static int GetInt(string prompt, int fallback = 0, bool allowRetry = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                    return fallback;

                if (int.TryParse(input, out int result))
                    return result;

                if (!allowRetry)
                    return fallback;

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Некорректный ввод. Введите целое число.");
                Console.ResetColor();
            }
        }
    }
}