namespace Mmda.Core.Events;

/// <summary>
/// 事件接口
/// </summary>
/// <remarks>
/// 一个事件类型+事件发生时间
/// </remarks>
public interface IEvent
{
    /// <summary>
    /// 事件唯一标识，Guid.CreateVersion7()实现按时间排序
    /// </summary>
    Guid Id { get; }
    /// <summary>
    /// 事件类型，例如：JobAssigned
    /// </summary>
    string Type { get; }
    /// <summary>
    /// 事件源，可以是不同的应用程序、组件、服务、定时器、外部系统或物理设备
    /// </summary>
    object? Source {  get; }
    /// <summary>
    /// 消息，描述事件内容，包括什么时间什么位置发生了什么
    /// </summary>
    string Message {  get; }
    /// <summary>
    /// 关联的数据
    /// </summary>
    object? Payload { get; }
    /// <summary>
    /// 事件发生时间
    /// </summary>
    DateTime Timestamp { get; }
    /// <summary>
    /// 事件最大生命周期从事件发生时间开始，超过此时间窗被认为是过期事件，参见<see cref="Expired"/>
    /// </summary>
    TimeSpan? MaxLifetime { get; }

    /// <summary>
    /// 是否过期，过期的事件会被忽略
    /// </summary>
    /// <returns></returns>
    bool Expired() => MaxLifetime.HasValue ? (DateTime.Now - Timestamp) > MaxLifetime.Value : false; 
}
