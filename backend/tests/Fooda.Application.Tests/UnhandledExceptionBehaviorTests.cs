using Fooda.Application.Common.Behaviors;
using Fooda.Application.Features.Auth.Commands.Login;
using Fooda.Application.Common.Models;
using Microsoft.Extensions.Logging;

namespace Fooda.Application.Tests;

public class UnhandledExceptionBehaviorTests
{
    private sealed class CapturingLogger<T> : ILogger<T>
    {
        public List<string> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            Entries.Add(formatter(state, exception));
            // Structured values reach log sinks even if the message text omits them.
            if (state is IEnumerable<KeyValuePair<string, object?>> values)
            {
                Entries.AddRange(values.Select(v => $"{v.Key}={v.Value}"));
            }
        }
    }

    [Fact]
    public async Task Logs_the_request_name_but_not_its_contents()
    {
        var logger = new CapturingLogger<UnhandledExceptionBehavior<LoginCommand, AuthResult>>();
        var behavior = new UnhandledExceptionBehavior<LoginCommand, AuthResult>(logger);

        await Assert.ThrowsAsync<InvalidOperationException>(() => behavior.Handle(
            new LoginCommand("private@example.com", "hunter2-password"),
            _ => throw new InvalidOperationException("database down"),
            CancellationToken.None));

        var log = string.Join('\n', logger.Entries);
        Assert.Contains("LoginCommand", log);
        Assert.DoesNotContain("hunter2-password", log);
        Assert.DoesNotContain("private@example.com", log);
    }
}
