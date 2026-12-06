---
sidebar_position: 3190
title: 319 - H.Ipc
description: Generating named-pipe IPC clients and servers
slug: /H.Ipc
---
import Tabs from '@theme/Tabs';
import TabItem from '@theme/TabItem';
import TOCInline from '@theme/TOCInline';
import SameCategory from '../Categories/_PrimitiveMediator.mdx';

# H.Ipc  by HavenDV


<TOCInline toc={toc}  minHeadingLevel={2}  maxHeadingLevel={2} />

## NuGet / site data
[![Nuget](https://img.shields.io/nuget/dt/H.Ipc?label=H.Ipc)](https://www.nuget.org/packages/H.Ipc/)
[![GitHub last commit](https://img.shields.io/github/last-commit/HavenDV/H.Ipc?label=updated)](https://github.com/HavenDV/H.Ipc)
![GitHub Repo stars](https://img.shields.io/github/stars/HavenDV/H.Ipc?style=social)

## Details

### Info
:::info

Name: **H.Ipc**

Core library for Inter-Process Communication.

Author: HavenDV

NuGet: 
*https://www.nuget.org/packages/H.Ipc/*   


You can find more details at https://github.com/HavenDV/H.Ipc

Source: https://github.com/HavenDV/H.Ipc

:::

### Author
:::note
HavenDV 
![Alt text](https://github.com/HavenDV.png)
:::

## Original Readme
:::note

### H.Ipc
This generator allows you to generate boilerplate code for [H.Pipes](https://github.com/HavenDV/H.Pipes) based on the interface you specify.
Generation example: https://github.com/HavenDV/H.ProxyFactory/issues/7#issuecomment-1072287342

######### Nuget
[![NuGet](https://img.shields.io/nuget/dt/H.Ipc.svg?style=flat-square&label=H.Ipc)](https://www.nuget.org/packages/H.Ipc/)
```
Install-Package H.Ipc
```

######### Usage
```cs
// Common interface
public interface IActionService
{
    Task ShowTrayIcon();
    Task HideTrayIcon();
    Task SendText(string text);
    Task<int> GetAnswer(string question);
}

// Server side implementation
[H.IpcGenerators.IpcServer]
public partial class ActionService : IActionService
{
    public Task ShowTrayIcon()
    {
        MessageBox.Show(nameof(ShowTrayIcon));
        return Task.CompletedTask;
    }

    public Task HideTrayIcon()
    {
        MessageBox.Show(nameof(HideTrayIcon));
        return Task.CompletedTask;
    }

    public Task SendText(string text)
    {
        MessageBox.Show(text);
        return Task.CompletedTask;
    }
    
    public async Task<int> GetAnswer(string question)
    {
        return await Simulator.CalculateAnswer(question);
    \}    
}

// Client side implementation
[H.IpcGenerators.IpcClient]
public partial class ActionServiceClient : IActionService
{
}

// Server initialization
await using var server = new PipeServer<string>(ServerName);
var service = new ActionService();
service.Initialize(server);
await server.StartAsync();

// Client initialization
await using var client = new PipeClient<string>(ServerName);
var service = new ActionServiceClient();
service.Initialize(client);
await client.ConnectAsync();

// Client usage
await client.ShowTrayIcon();
await client.SendText("Hello world!");
var result = await client.GetAnswer("What's the answer to the ultimate question of life, the universe, and everything?");
```

######### Notes
The generated code currently requires C# version 8 and above. You can enable this using the following code in your .csproj file:
```xml
<PropertyGroup>
  <LangVersion>latest</LangVersion> <!-- or just 8.0 -->
</PropertyGroup>
```

######### Contacts
* [mail](mailto:havendv@gmail.com)


:::

### About
:::note

Generating named-pipe IPC clients and servers


Creating RPC proxies from ordinary interfaces


Boilerplate-free inter-process communication


:::

## How to use

### Example (source csproj, source files)

<Tabs>

<TabItem value="csproj" label="CSharp Project">

This is the CSharp Project that references **H.Ipc**
```xml showLineNumbers {16}
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <PropertyGroup>
    <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
    <CompilerGeneratedFilesOutputPath>$(BaseIntermediateOutputPath)GX</CompilerGeneratedFilesOutputPath>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="H.Ipc" Version="1.0.1" />
  </ItemGroup>

</Project>

```

</TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\H.Ipc\src\H.IpcDemo\Program.cs" label="Program.cs" >

  This is the use of **H.Ipc** in *Program.cs*

```csharp showLineNumbers 
using H.IpcGenerators;
using H.Pipes;

namespace H.IpcDemo;

public sealed class Measurement
{
    public int X \{ get; set; }
    public int Y \{ get; set; }
    public double Temperature \{ get; set; }
}

public interface IActionService
{
    Task SendText(string text);
    Task<Measurement> GetMeasurement();
}

[IpcServer]
public partial class ActionService : IActionService
{
    public string LastText \{ get; private set; \} = "";

    public Task SendText(string text)
    {
        LastText = text;
        return Task.CompletedTask;
    }

    public Task<Measurement> GetMeasurement()
    {
        return Task.FromResult(
            new Measurement \{ X = 10, Y = 20, Temperature = 25.5 });
    }
}

[IpcClient]
public partial class ActionServiceClient : IActionService
{
}

public static class Program
{
    public static async Task Main()
    {
        const string serverName = "IgnatAndsrei";

        await using var server = new PipeServer<string>(serverName);
        var service = new ActionService();
        service.Initialize(server);
        await server.StartAsync();

        await using var client = new PipeClient<string>(serverName);
        var clientService = new ActionServiceClient();
        clientService.Initialize(client);
        await client.ConnectAsync();

        await clientService.SendText("Hello from H.Ipc");
        await Task.Delay(100);
        Console.WriteLine($"Server received: {service.LastText}");

        var measurement = await clientService.GetMeasurement();
        Console.WriteLine(
            $"Measurement: X={measurement.X}, Y={measurement.Y}, Temperature={measurement.Temperature}");
    }
}

```
  </TabItem>

</Tabs>

### Generated Files

Those are taken from $(BaseIntermediateOutputPath)\GX
<Tabs>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\H.Ipc\src\H.IpcDemo\obj\GX\H.Ipc.Generator\H.Generators.HIpcGenerator\ActionService.IpcServer.generated.cs" label="ActionService.IpcServer.generated.cs" >
```csharp showLineNumbers 

#nullable enable

namespace H.IpcDemo
{
    public partial class ActionService
    {
        #region Events

        public event global::System.EventHandler<global::System.Exception>? ExceptionOccurred;

        private void OnExceptionOccurred(global::System.Exception exception)
        {
            ExceptionOccurred?.Invoke(this, exception);
        }

        #endregion

        public void Initialize(global::H.Pipes.IPipeConnection<string> connection)
        {
            connection = connection ?? throw new global::System.ArgumentNullException(nameof(connection));
            connection.MessageReceived += async (_, args) =>
            {
                try
                {
                    var json = args.Message ?? throw new global::System.InvalidOperationException("Message is null.");
                    var request = Deserialize<global::H.IpcGenerators.RpcRequest>(json);

                    if (request.Type == global::H.IpcGenerators.RpcRequestType.RunMethod)
                    {
                        var method = Deserialize<global::H.IpcGenerators.RunMethodRequest>(json);
                        switch (method.Name)
                        {
                            case nameof(SendText):
                            {
                                var arguments = Deserialize<SendTextServerMethod>(json);
                                await SendText(arguments.Text);
                                break;
                            }
                            case nameof(GetMeasurement):
                            {
                                var arguments = Deserialize<GetMeasurementServerMethod>(json);
                                var resultCore = await GetMeasurement();
                                var result = global::H.IpcGenerators.ReturnMethodResultFactory.Create(resultCore);
                                var jsonStr = Serialize(result);
                                await connection.WriteAsync(jsonStr).ConfigureAwait(false);
                                break;
                            }
                        }
                    }
                }
                catch (global::System.Exception exception)
                {
                    OnExceptionOccurred(exception);
                    var result = new global::H.IpcGenerators.ReturnMethodResultRequest(false, exception.Message);
                    var jsonStr = Serialize(result);
                    await connection.WriteAsync(jsonStr).ConfigureAwait(false);
                }
            };
        }

        private static T Deserialize<T>(string json)
        {
            return
                global::System.Text.Json.JsonSerializer.Deserialize<T>(json) ??
                throw new global::System.ArgumentException($@"Returned null when trying to deserialize to {typeof(T)}.
    json:
    {json}");
        }

        private static string Serialize<T>(T obj)
        {
            return global::System.Text.Json.JsonSerializer.Serialize(obj);
        }
    }
}
```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\H.Ipc\src\H.IpcDemo\obj\GX\H.Ipc.Generator\H.Generators.HIpcGenerator\ActionServiceClient.IpcClient.generated.cs" label="ActionServiceClient.IpcClient.generated.cs" >
```csharp showLineNumbers 

#nullable enable

namespace H.IpcDemo
{
    public partial class ActionServiceClient
    {
        private bool isWaitingForServerResponse = false;

        #region Properties

        private global::H.Pipes.IPipeConnection<string>? _connection;
        private global::H.Pipes.IPipeConnection<string> Connection
        {
            get
            {
                return _connection ?? throw new global::System.InvalidOperationException("You need to call Initialize() first."); 
            }
        }

        #endregion

        #region Events

        public event global::System.EventHandler<global::System.Exception>? ExceptionOccurred;

        private void OnExceptionOccurred(global::System.Exception exception)
        {
            ExceptionOccurred?.Invoke(this, exception);
        }

        #endregion


        private void ThrowIfWaitingForServer()
        {
            if (isWaitingForServerResponse)
            {
                throw new global::System.InvalidOperationException("Cannot perform this operation while waiting for server response.");
            }
        }


        public void Initialize(global::H.Pipes.IPipeConnection<string>? connection)
        {
            _connection = connection ?? throw new global::System.ArgumentNullException(nameof(connection));
        }

        public async System.Threading.Tasks.Task SendText(string text)
        {
            ThrowIfWaitingForServer();
            try
            {
                await WriteAsync(new SendTextClientMethod(text)).ConfigureAwait(false);
            }
            catch (global::System.Exception exception)
            {
                OnExceptionOccurred(exception);
            }
        }

        public async System.Threading.Tasks.Task<H.IpcDemo.Measurement> GetMeasurement()
        {
            ThrowIfWaitingForServer();

            var tcs = new global::System.Threading.Tasks.TaskCompletionSource<IpcDemo.Measurement>();

            void ReceiveResult(object? sender, H.Pipes.Args.ConnectionMessageEventArgs<string?> e)
            {
                var jsonResult = e.Message ?? throw new global::System.ArgumentException("Message property of received H.Pipes.Args.ConnectionMessageEventArgs<string> object is null");
                var result = default(IpcDemo.Measurement);
                var resultGeneral = global::System.Text.Json.JsonSerializer.Deserialize<global::H.IpcGenerators.ReturnMethodResultRequest>(jsonResult);
                if (resultGeneral?.ResultType == "Measurement")
                {
                    var resultSpecific = global::System.Text.Json.JsonSerializer.Deserialize<global::H.IpcGenerators.ReturnMethodResultRequest<IpcDemo.Measurement>>(jsonResult);
                    if (resultSpecific != null)
                    {
                        result = resultSpecific.Result;
                    }
                }

                Connection.MessageReceived -= ReceiveResult;
                
                if (result is null)
                {
                    tcs.SetException(new global::System.Text.Json.JsonException("Failed to deserialize JSON result"));
                }
                else
                {
                    tcs.SetResult(result);
                }

            }

            isWaitingForServerResponse = true;
            try
            {
                Connection.MessageReceived += ReceiveResult;
                await WriteAsync(new GetMeasurementClientMethod()).ConfigureAwait(false);

                var result = await tcs.Task;
                isWaitingForServerResponse = false;
                return result;
            }
            catch (global::System.Exception exception)
            {
                isWaitingForServerResponse = false;
                OnExceptionOccurred(exception);
                return await global::System.Threading.Tasks.Task.FromException<H.IpcDemo.Measurement>(exception);
            }
        }

        private async global::System.Threading.Tasks.Task WriteAsync<T>(
            T method,
            global::System.Threading.CancellationToken cancellationToken = default)
            where T : global::H.IpcGenerators.RpcRequest
        {
            var json = global::System.Text.Json.JsonSerializer.Serialize(method);
            await Connection.WriteAsync(json, cancellationToken).ConfigureAwait(false);
        }
    }
}
```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\H.Ipc\src\H.IpcDemo\obj\GX\H.Ipc.Generator\H.Generators.HIpcGenerator\IActionService.ClientRequests.generated.cs" label="IActionService.ClientRequests.generated.cs" >
```csharp showLineNumbers 

#nullable enable

namespace H.IpcDemo
{
    public class SendTextClientMethod : global::H.IpcGenerators.RunMethodRequest
    {
        public string Text \{ get; set; }
        public SendTextClientMethod(string text)
        {
            Name = "SendText";
            Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
        }
    }

    public class GetMeasurementClientMethod : global::H.IpcGenerators.RunMethodRequest
    {
        public GetMeasurementClientMethod()
        {
            Name = "GetMeasurement";
        }
    }
}
```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\H.Ipc\src\H.IpcDemo\obj\GX\H.Ipc.Generator\H.Generators.HIpcGenerator\IActionService.ServerRequests.generated.cs" label="IActionService.ServerRequests.generated.cs" >
```csharp showLineNumbers 

#nullable enable

namespace H.IpcDemo
{
    public class SendTextServerMethod : global::H.IpcGenerators.RunMethodRequest
    {
        public string Text \{ get; set; }
        public SendTextServerMethod(string text)
        {
            Name = "SendText";
            Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
        }
    }

    public class GetMeasurementServerMethod : global::H.IpcGenerators.RunMethodRequest
    {
        public GetMeasurementServerMethod()
        {
            Name = "GetMeasurement";
        }
    }
}
```
  </TabItem>


</Tabs>
## Useful

### Download Example (.NET  C#)

:::tip

[Download Example project H.Ipc ](/sources/H.Ipc.zip)

:::


### Share H.Ipc 

<ul>
  <li><a href="https://www.facebook.com/sharer/sharer.php?u=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FH.Ipc&quote=H.Ipc" title="Share on Facebook" target="_blank">Share on Facebook</a></li>
  <li><a href="https://twitter.com/intent/tweet?source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FH.Ipc&text=H.Ipc:%20https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FH.Ipc" target="_blank" title="Tweet">Share in Twitter</a></li>
  <li><a href="http://www.reddit.com/submit?url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FH.Ipc&title=H.Ipc" target="_blank" title="Submit to Reddit">Share on Reddit</a></li>
  <li><a href="http://www.linkedin.com/shareArticle?mini=true&url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FH.Ipc&title=H.Ipc&summary=&source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FH.Ipc" target="_blank" title="Share on LinkedIn">Share on Linkedin</a></li>
</ul>

https://ignatandrei.github.io/RSCG_Examples/v2/docs/H.Ipc

<SameCategory />

