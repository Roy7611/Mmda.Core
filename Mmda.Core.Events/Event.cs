using System;
using System.Collections.Generic;
using System.Text;

namespace Mmda.Core.Events;
/// <summary>
/// 事件
/// </summary>
public class Event : EventArgs, IEvent
{
    public Event(string type, object? source, string message, object? payload, TimeSpan? maxLifetime = null)
    {
        Id = Guid.CreateVersion7();//时间戳+随机数
        Type = type;
        Source = source;
        Message = message;
        Payload = payload;
        Timestamp = DateTime.Now;
        MaxLifetime = maxLifetime;
    }

    public Guid Id {  get; private set; }

    public string Type { get; private set; }

    public object? Source { get; private set; }

    public string Message { get; private set; }

    public object? Payload { get; private set; }

    public DateTime Timestamp { get; private set; }

    public TimeSpan? MaxLifetime { get; private set; }
}
