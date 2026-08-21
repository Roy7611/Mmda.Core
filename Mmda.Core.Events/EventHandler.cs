using System;
using System.Collections.Generic;
using System.Text;

namespace Mmda.Core.Events;

/// <summary>
/// 事件处理器
/// </summary>
/// <typeparam name="E">事件类型，逆变in为了可以处理子类事件</typeparam>
/// <param name="e">事件</param>
/// <remarks>
/// 逆变和协变参考<see href="https://learn.microsoft.com/zh-cn/dotnet/csharp/programming-guide/concepts/covariance-contravariance/">官方文档</see>。
/// 协变out的作用就是可以将子类泛型隐式转换为父类泛型，而逆变in就是将父类泛型隐式转换为子类泛型。
/// 协变时泛型无法作为参数、逆变时泛型无法作为返回值。
/// 它们只能用在接口或者委托类型中。
/// </remarks>
public delegate void EventHandler<in E>(E e) where E : EventArgs, IEvent;

