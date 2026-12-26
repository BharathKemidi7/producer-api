using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
namespace ProducerAPI
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            var factory = new ConnectionFactory()
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest"

            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();
            channel.QueueDeclare(
                queue: "hello_queue",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
                );
            string message = "Hello from Producer";
            var body = Encoding.UTF8.GetBytes(message);
            channel.BasicPublish(exchange: "", routingKey: "hello_queue", basicProperties: null, body: body);
            Console.WriteLine("Message Sent" + message);
            Console.ReadLine();
        }
    }
}
