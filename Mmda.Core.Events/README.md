# 事件总线

事件总线，企业服务总线（ESB）、消息总线的目的主要是为了解耦

## 特征

- 流式、异步
- `InMemory` vs. `Distributed`
- 持久化增加可靠性，Inbox & Outbox模式
- Transport 传输层切换
- Pipeline 管道模式
- 查询和监控

### 性能指标
可靠、高效、易用、安全

- 可靠性：容错、易恢复
- 高性能：响应时间、处理时间及吞吐率，大容量和资源利用率
- 可维护：可监控、易测试
- 安全性：加密传输

## 参考实现

### 分布式

1. [ABP框架](https://abp.io/)是一个流行的.Net应用开发平台，其中有事件总线的实现
2. [NServiceBus](https://github.com/particular/nservicebus)企业服务总线（ESB）提供了强大的消息路由、持久化和监控能力
3. [MassTransit](https://github.com/masstransit/masstransit)分布式应用框架基于消息的异步通信提供了丰富的消息模式（如Saga、重试、超时），并支持多种消息中间件（`文档质量很高`）
4. [Wolverine](https://github.com/JasperFx/wolverine)命令执行和消息处理内置了数据库支持的发件箱（Outbox）和收件箱（Inbox）模式，以可靠性著称

### 进程内

1. [MediatR](https://mediatr.io/)最流行的中介者和命令派发进程内消息库，中介者模式用于解耦命令、查询和事件的处理逻辑。[Github源码](https://github.com/LuckyPennySoftware/MediatR)
1. [LocalEventBus](https://github.com/lejoyke/LocalEventBus)值得学习