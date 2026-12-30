using Antlr4.Runtime;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Security.Cryptography;
using System.Text;
using static VPPTSWinXWorker.AsyncHandling;
using static VPPTSWinXWorker.Responses;

namespace VPPTSWinXWorker
{
    public class StaticDefinitions
    {
        public abstract class NvIOHeader
        {
            public string ResponseCode { get; init; } = "080F";
            public byte VersionByte { get; init; } = 0x31;
            public abstract byte[] GetAuthKey();
        }

        internal sealed class ProtectedValues : NvIOHeader
        {
            private readonly byte[] _encryptedKey;

            public ProtectedValues(byte[] encryptedKey) => _encryptedKey = encryptedKey;

            public override byte[] GetAuthKey() =>
                ProtectedData.Unprotect(_encryptedKey, null, DataProtectionScope.CurrentUser);
        }

        internal sealed record PacketHeader(byte VersionByte, string ResponseCode);
        internal sealed record PacketContent(string Map, string Wing, string DWing, string CSpec, string Argmn);

        internal sealed record Packet(PacketHeader Header, PacketContent Content)
        {
            public byte[] ToBytes()
            {
                var c = Content;
                string text = $"$MAP {c.Map} $WING {c.Wing} $DWING {c.DWing} $CSPEC {c.CSpec} $ARGMN {c.Argmn}";

                return [Header.VersionByte,
            .. Encoding.ASCII.GetBytes(Header.ResponseCode),
            .. Encoding.ASCII.GetBytes(text)];
            }
            public static Packet? Parse(byte[] headerData, byte[] contentData)
            {
                if (headerData.Length < 5 || headerData[0] != 0x31) return null;

                var fields = new Dictionary<string, string>();
                string text = Encoding.ASCII.GetString(contentData);

                foreach (string section in text.Split('$', StringSplitOptions.RemoveEmptyEntries))
                {
                    string[] parts = section.Split((char[]?)null, 2, StringSplitOptions.TrimEntries);
                    if (parts.Length != 2 || !fields.TryAdd(parts[0], parts[1])) return null;
                }

                if (!fields.TryGetValue("MAP", out var map) ||
                    !fields.TryGetValue("WING", out var wing) ||
                    !fields.TryGetValue("DWING", out var dWing) ||
                    !fields.TryGetValue("CSPEC", out var cSpec) ||
                    !fields.TryGetValue("ARGMN", out var argmn))
                {
                    return null;
                }

                string code = Encoding.ASCII.GetString(headerData, 1, 4);
                return new Packet(new PacketHeader(headerData[0], code),
                                  new PacketContent(map, wing, dWing, cSpec, argmn));
            }
        }

        public async static Task ValidityCheck(string packetContent, NamedPipeServerStream MainLI, ILogger<Worker> Logger)
        {
            var Errors = new ThrowingListener();

            var Lexer = new PacketLexer(new AntlrInputStream(packetContent));
            Lexer.RemoveErrorListeners();
            Lexer.AddErrorListener(Errors);

            var Parser = new PacketParser(new CommonTokenStream(Lexer));
            Parser.RemoveErrorListeners();
            Parser.AddErrorListener(Errors);

            try
            {
                var packet = Parser.prog().packet();

                byte[] Key = Encoding.ASCII.GetBytes(packet.KEY().GetText().Substring(2));
                byte[] SealedKey = ProtectedData.Protect(Key, null, DataProtectionScope.CurrentUser);
                CryptographicOperations.ZeroMemory(Key);

                await CommunicatePipeAsync(MainLI, $"!!{Convert.ToBase64String(SealedKey)}", TalkMethod.Send);
                await CommunicatePipeAsync(MainLI, $"VER {Convert.ToInt32(packet.VER().GetText(), 16)}", TalkMethod.Send);
                await CommunicatePipeAsync(MainLI, $"RESPC {packet.RESPC().GetText()}", TalkMethod.Send);
                Logger.LogInformation(FormatLogMessage($"Got Packet at Port {MainLI}", LogType.Info));

                foreach (var n in packet.nominator())
                {
                    if (n.CONT() != null)
                    {
                        var parts = n.CONT().GetText().Split('>', 2);
                        await CommunicatePipeAsync(MainLI, $"{parts[0]} CONT={parts[1]}", TalkMethod.Send);
                    }
                    else
                    {
                        var arg = n.PKARG()?.GetText() ?? "(NONE)";
                        await CommunicatePipeAsync(MainLI, $"{n.CLASS().GetText()} PKARG={arg}", TalkMethod.Send);
                    }
                }
            }
            catch (FormatException)
            {
                await CommunicatePipeLogAsync(MainLI, $"$LI |i| BADPACKET", Responses.LogType.Warn);
            }
        }

        class ThrowingListener : BaseErrorListener, IAntlrErrorListener<int>
        {
            public override void SyntaxError(TextWriter output, IRecognizer recognizer,
                IToken symbol, int line, int col, string msg, RecognitionException e)
                => throw new FormatException($"{line}:{col} {msg}");

            public void SyntaxError(TextWriter output, IRecognizer recognizer,
                int symbol, int line, int col, string msg, RecognitionException e)
                => throw new FormatException($"{line}:{col} {msg}");
        }
    }
}



