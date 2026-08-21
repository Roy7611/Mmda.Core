using Jitbit.Utils;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace Mmda.Core.Events;
/// <summary>
/// 事件总线
/// </summary>
/// <remarks>
/// 默认实现是单机本地队列
/// </remarks>
public class EventBus : IEventBus, IDisposable
{
    //https://www.jitbit.com/alexblog/fast-memory-cache/
    private readonly FastCache<string,DeduplicatedEvent> _cache;
    private readonly Channel<IEvent> _channel = Channel.CreateUnbounded<IEvent>(new UnboundedChannelOptions
    {
        SingleWriter = false, // 允许多个发布者
        SingleReader = false  // 允许多个消费者
    });

    public bool Publish<E>(E e) where E : EventArgs, IEvent
        => _channel.Writer.TryWrite(e);

    public ValueTask PublishAsync<E>(E e, CancellationToken cancellationToken = default) where E : EventArgs, IEvent
        => _channel.Writer.WriteAsync(e, cancellationToken);

    public void Subscribe<E>(EventHandler<E> handler) where E : EventArgs, IEvent
    {
        throw new NotImplementedException();
    }

    public void Subscribe<E>(EventHandler<E> handler, Predicate<E> filter) where E : EventArgs, IEvent
    {
        throw new NotImplementedException();
    }

    public void Unsubscribe<E>(EventHandler<E> handler) where E : EventArgs, IEvent
    {
        throw new NotImplementedException();
    }



    public void Dispose()
    {
        throw new NotImplementedException();
    }
}
