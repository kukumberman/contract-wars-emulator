using Emulator.WebApi.Services;

namespace Emulator.WebApi.Commands;

internal sealed class FoobarCommandHandler
{
    public static async Task<IResult> InvokeAsync(
        MyTimeService service,
        [AsParameters] ExampleParameters args
    )
    {
        //await Task.Delay(1000);

        return Results.Ok(
            new ExampleResponse(
                args.Id,
                args.Name,
                service.GetNowString(),
                service.GetNowTimestamp()
            )
        );
    }
}

public sealed record ExampleResponse(int Id, string Name, string timeString, long timestamp);
