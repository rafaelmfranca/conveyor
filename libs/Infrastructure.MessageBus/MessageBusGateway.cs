using Application.Abstractions;
using MassTransit;

namespace Infrastructure.MessageBus;

public class MessageBusGateway(IPublishEndpoint publishEndpoint) : IMessagePublisher
{
    public async Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class
        => await publishEndpoint.Publish(message, ct);
}