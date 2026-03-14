using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text.Json;

namespace Messaging.Common.Consuming
{
    public abstract class BaseConsumer<T>
    {
        protected readonly IModel _channel;

        public BaseConsumer(IModel channel)
        {
            _channel = channel;
        }

        public void Consume(string queueName)
        {
            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = JsonSerializer.Deserialize<T>(Encoding.UTF8.GetString(body));

                if (message != null)
                {
                    await ProcessMessage(message, ea.BasicProperties.CorrelationId);
                }

                _channel.BasicAck(ea.DeliveryTag, multiple: false);
            };

            _channel.BasicConsume(queue: queueName, autoAck: false, consumer: consumer);
        }

        protected abstract Task ProcessMessage(T message, string correlationId);
    }
}
