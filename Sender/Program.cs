using System;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

namespace Sender
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Отправитель запущен. Введите сообщения (пустая строка для выхода):");

            var pipeClient = new NamedPipeClientStream(".", "mypipe", PipeDirection.Out);

            try
            {
                pipeClient.Connect(5000); 
                Console.WriteLine("Подключено к получателю.");

                var writer = new StreamWriter(pipeClient) { AutoFlush = true };

                string line;
                while ((line = Console.ReadLine()) != null)
                {
                    if (line == "")
                        break;

                    writer.WriteLine(line);
                }

                Console.WriteLine("Завершение работы отправителя.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            finally
            {
                pipeClient.Dispose();
            }
        }
    }
}