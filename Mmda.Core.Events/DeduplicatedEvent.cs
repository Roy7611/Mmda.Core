using System;
using System.Collections.Generic;
using System.Text;

namespace Mmda.Core.Events;
/// <summary>
/// 去重事件
/// </summary>
/// <remarks>
/// 去重事件在一个时间窗内不允许重复，超过时间窗认为是重试
/// </remarks>
public class DeduplicatedEvent : Event
{
    public DeduplicatedEvent(string deduplicationId, TimeSpan deduplicationWindow, string type, object? source, string message, object? payload, TimeSpan? maxLifetime = null) 
        : base(type, source, message, payload, maxLifetime.HasValue ? (maxLifetime.Value < deduplicationWindow ? deduplicationWindow : maxLifetime) : null)
    {
        DeduplicationId = deduplicationId;
        DeduplicationWindow = deduplicationWindow;
    }

    /// <summary>
    /// 去重ID，由事件发布者唯一标识
    /// </summary>
    public string DeduplicationId { get; private set; }
    /// <summary>
    /// 去重时间窗，在此期间不允许重复
    /// </summary>
    public TimeSpan DeduplicationWindow { get; private set; }
}
