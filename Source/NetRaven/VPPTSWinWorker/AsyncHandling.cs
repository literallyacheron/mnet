using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using Microsoft.AspNetCore.Http;
using VPPTSWinXWorker;
using static VPPTSWinXWorker.StaticDefinitions;
using static VPPTSWinXWorker.Responses;
using System.IO.Pipes;

namespace VPPTSWinXWorker
{
    public class AsyncHandling
    {
        public async Task HandleHTTPAsync(HttpContext httpContext)
        {
            using var Buffer = new MemoryStream();
            await httpContext.Request.Body.CopyToAsync(Buffer, httpContext.RequestAborted);
            byte[] Data = Buffer.ToArray();

            Packet? Packet = Data.Length >= 5 ? Packet.Parse(Data[..5], Data[5..]) : null;

            byte[] Reply;
            if (Data.Length == 0)
                Reply = "080F"u8.ToArray();
            else if (Data.Length >= 5 && Packet.Parse(Data[..5], Data[5..]) is { } Parsed)
                Reply = Parsed.ToBytes();
            else
                Reply = "880P"u8.ToArray();

            httpContext.Response.StatusCode = StatusCodes.Status200OK;
            httpContext.Response.ContentType = "application/octet-stream";
            await httpContext.Response.Body.WriteAsync(Reply, httpContext.RequestAborted);
        }
        public async Task InitPipeAsync(CancellationToken Token, ILogger<Worker> Logger)
        {
            int Port = 0;

            using (var Server = new NamedPipeServerStream("VPPTS", PipeDirection.InOut, 2,
                PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly))
            {
                await Server.WaitForConnectionAsync(Token);
                using var Read = new StreamReader(Server);

                while (await Read.ReadLineAsync(Token) is { } Line)
                    if (Line.StartsWith("INIT ") && int.TryParse(Line.AsSpan(5), out Port)) break;
            }

            if (Port > 0) await HandlePipeAsync(Port, Token, Logger);
        }

        public async Task HandlePipeAsync(int Port, CancellationToken Token, ILogger<Worker> Logger)
        {
            using var MainLI = new NamedPipeServerStream($"VPPTS@{Port}",
                PipeDirection.InOut, 12, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
            await MainLI.WaitForConnectionAsync(Token);

            using var Read = new StreamReader(MainLI);
            if (await Read.ReadLineAsync(Token) is { } Content)
                await ValidityCheck(Content, MainLI, Logger);
        }

        private static char[] RequestTemplate(string requestMessage) => ($"$LI > |RQS| {requestMessage}").ToCharArray();
        public static async Task CommunicatePipeAsync(NamedPipeServerStream MainLI, string message, TalkMethod talkMethod)
        {
            if (string.IsNullOrEmpty(message)) return;

            char[] Content = talkMethod == TalkMethod.Request
                ? RequestTemplate(message)
                : message.ToCharArray();

            await WritePipeLineAsync(MainLI, Content);
        }

        public static Task CommunicatePipeLogAsync(NamedPipeServerStream MainLI, string logMessage, LogType logType) =>
            WritePipeLineAsync(MainLI, ($"{FormatLogMessage(logMessage, logType)}").ToCharArray());

        private static async Task WritePipeLineAsync(NamedPipeServerStream MainLI, char[] line)
        {
            await using var writer = new StreamWriter(
                MainLI, new UTF8Encoding(false), bufferSize: 1024, leaveOpen: true);
            await writer.WriteLineAsync(line);
        }

        public enum TalkMethod
        {
            Send,
            Request
        }
    }
}
