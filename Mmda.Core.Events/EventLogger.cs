using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mmda.Core.Events;

/// <summary>
/// 事件日志记录器
/// </summary>
/// <remarks>
/// 关于类库如何集成日志参考
/// <list type="number">
///     <item><see href="https://learn.microsoft.com/en-us/dotnet/core/extensions/logging-library-authors">Logging guidance for .NET library authors</see></item>
///     <item><see href="https://learn.microsoft.com/en-us/dotnet/core/extensions/high-performance-logging">High-performance logging in .NET</see></item>
///     <item><see href="https://andrewlock.net/exploring-dotnet-6-part-8-improving-logging-performance-with-source-generators/">Improving logging performance with source generators</see>提升性能</item>
/// </list>
/// 注意避免使用字符串内插
/// </remarks>
internal static partial class EventLogger
{
    [LoggerMessage(Message = "Event {e} occurred.", Level = LogLevel.Information)]
    internal static partial void LogEvent(this ILogger logger, IEvent e);

    [LoggerMessage(Message = "Event {e} error {ex}.", Level = LogLevel.Error)]
    internal static partial void LogEventError(this ILogger logger, IEvent e, Exception ex);
      
}
