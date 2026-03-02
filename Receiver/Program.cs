using System;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

namespace Receiver
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Получатель запущен. Ожидание подключения...");

            while (true)
            {
                var pipeServer = new NamedPipeServerStream("mypipe", PipeDirection.In);

                try
                {
                    pipeServer.WaitForConnection();
                    Console.WriteLine("Клиент подключился.");

                    var reader = new StreamReader(pipeServer);
                    string line;

                    while ((line = reader.ReadLine()) != null)
                    {
                        Console.WriteLine($"Получено: {line}");
                    }

                    Console.WriteLine("Клиент отключился.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
                finally
                {
                    pipeServer.Dispose();
                }
            }
        }
    }
}