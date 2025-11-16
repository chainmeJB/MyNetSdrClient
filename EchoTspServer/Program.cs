using EchoServer.Interfaces;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EchoServer
{
    public static class Program
    {
        public static async Task Main(string[] args)
        {
            var logger = new ConsoleLogger();
            await RunApplicationAsync(logger, Console.ReadKey);
        }

        public static async Task RunApplicationAsync(
            ILogger logger,
            Func<bool, ConsoleKeyInfo> readKeyFunc,
            int serverPort = 5000,
            string udpHost = "127.0.0.1",
            int udpPort = 60000,
            int intervalMilliseconds = 5000)
        {
            using var server = new EchoServer(serverPort, logger);
            _ = Task.Run(() => server.StartAsync());

            using (var sender = new UdpTimedSender(udpHost, udpPort, logger))
            {
                logger.Log("Press any key to stop sending...");
                sender.StartSending(intervalMilliseconds);

                logger.Log("Press 'q' to quit...");
                while (readKeyFunc(true).Key != ConsoleKey.Q)
                {
                    await Task.Delay(10);
                }

                sender.StopSending();
                server.Stop();
                logger.Log("Sender stopped.");
            }
        }
    }
}