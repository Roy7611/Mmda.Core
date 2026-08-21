using System;
using System.Collections.Generic;
using System.Text;

namespace Mmda.Core.Events;

/// <summary>
/// 事件总线接口
/// </summary>
public interface IEventBus
{
    /// <summary>
    /// 无条件订阅事件
    /// </summary>
    /// <typeparam name="E">事件类型</typeparam>
    /// <param name="handler">事件处理器</param>
    void Subscribe<E>(EventHandler<E> handler)  where E : EventArgs, IEvent;

    /// <summary>
    /// 订阅事件
    /// </summary>
    /// <typeparam name="E">事件类型</typeparam>
    /// <param name="handler">事件处理器</param>
    /// <param name="filter">过滤器</param>
    void Subscribe<E>(EventHandler<E> handler, Predicate<E> filter)  where E : EventArgs, IEvent;

    /// <summary>
    /// 取消订阅事件
    /// </summary>
    /// <typeparam name="E">事件类型</typeparam>
    /// <param name="handler">事件处理器</param>
    void Unsubscribe<E>(EventHandler<E> handler) where E : EventArgs, IEvent;

    /// <summary>
    /// 发布事件
    /// </summary>
    /// <typeparam name="E">事件类型</typeparam>
    /// <param name="e">事件</param>
    /// <returns>是否成功发布，若事件被总线忽略则返回false</returns>
    bool Publish<E>(E e) where E : EventArgs, IEvent;
    /// <summary>
    /// 异步发布事件
    /// </summary>
    /// <typeparam name="E">事件类型</typeparam>
    /// <param name="e">事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    ValueTask PublishAsync<E>(E e, CancellationToken cancellationToken = default) where E : EventArgs, IEvent;
}
