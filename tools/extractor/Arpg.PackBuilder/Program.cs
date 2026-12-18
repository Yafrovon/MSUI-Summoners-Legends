using Arpg.PackBuilder.Cli;

if (args is ["war-maps", var data, var output])
{
    using var mount = new Arpg.Formats.MpqMount(data);
    MapArtwork.Export(output, mount);
    return 0;
}

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellation.Cancel();
};

return await PackBuilderCli.RunAsync(
    args,
    Console.Out,
    Console.Error,
    cancellation.Token);
