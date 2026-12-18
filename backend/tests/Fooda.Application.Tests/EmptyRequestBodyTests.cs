using Fooda.Api.Contracts;
using Fooda.Api.Controllers;
using Fooda.Application.Common.Models;
using Fooda.Application.Features.Auth.Commands.Login;
using Fooda.Application.Features.Cart.Commands.AddToCart;
using Fooda.Application.Features.Favorites.Commands.ToggleFavorite;
using Fooda.Application.Features.Orders.Commands.CreateOrder;
using FluentValidation;
using MediatR;

namespace Fooda.Application.Tests;

/// <summary>A missing body, `{}` or a null item must reach validation (422), never throw (500).</summary>
public class EmptyRequestBodyTests
{
    /// <summary>Records what the controller sends and stops there.</summary>
    private sealed class Sent : Exception;

    private sealed class RecordingMediator : IMediator
    {
        public object? Request { get; private set; }

        private Exception Record(object request)
        {
            Request = request;
            return new Sent();
        }

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default) => throw Record(request);
        public Task Send<TRequest>(TRequest request, CancellationToken ct = default) where TRequest : IRequest => throw Record(request);
        public Task<object?> Send(object request, CancellationToken ct = default) => throw Record(request);
        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken ct = default) => throw new NotSupportedException();
        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken ct = default) => throw new NotSupportedException();
        public Task Publish(object notification, CancellationToken ct = default) => throw new NotSupportedException();
        public Task Publish<TNotification>(TNotification notification, CancellationToken ct = default) where TNotification : INotification => throw new NotSupportedException();
    }

    private static async Task<T> Capture<T>(Func<IMediator, Task> call)
    {
        var mediator = new RecordingMediator();
        await Assert.ThrowsAsync<Sent>(() => call(mediator));
        return Assert.IsType<T>(mediator.Request);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Cart_add_without_body_or_items_sends_an_empty_list(bool noBody)
    {
        var command = await Capture<AddToCartCommand>(m =>
            new CartController(m).Add(noBody ? null! : new AddToCartRequest(null!), default));

        Assert.Empty(command.Items);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Order_without_body_or_items_sends_an_empty_list(bool noBody)
    {
        var command = await Capture<CreateOrderCommand>(m =>
            new OrderController(m).Store(noBody ? null! : new CreateOrderRequest(null!), default));

        Assert.Empty(command.Items);
    }

    [Fact]
    public async Task Login_without_body_sends_empty_credentials()
    {
        var command = await Capture<LoginCommand>(m => new AuthController(m).Login(null!, default));

        Assert.False((await new LoginCommandValidator().ValidateAsync(command)).IsValid);
    }

    [Fact]
    public async Task Toggle_favorite_without_body_sends_an_invalid_product_id()
    {
        var command = await Capture<ToggleFavoriteCommand>(m => new FavoriteController(m).Toggle(null!, default));

        Assert.Equal(0, command.ProductId);
    }

    [Fact]
    public async Task Cart_add_with_a_null_item_fails_validation()
    {
        var command = await Capture<AddToCartCommand>(m =>
            new CartController(m).Add(new AddToCartRequest([null!]), default));

        Assert.False((await new AddToCartCommandValidator(null!).ValidateAsync(command)).IsValid);
    }

    [Fact]
    public async Task Order_with_a_null_item_fails_validation()
    {
        var command = await Capture<CreateOrderCommand>(m =>
            new OrderController(m).Store(new CreateOrderRequest([null!]), default));

        Assert.False((await new CreateOrderCommandValidator(null!).ValidateAsync(command)).IsValid);
    }
}
