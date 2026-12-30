using System;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Threading.Tasks;

namespace MNET.NetRaven.VTTPS
{
    public class Runtime
    {
        public static char RCC01 = new char();
        public static char RCC02 = new char();
        public static char RCC03 = new char();
        public static char RCC04 = new char();

        public static char[] CByteChar = Array.Empty<char>();

        public static IntegralValuesIO Vio = new IntegralValuesIO();

        public NamedPipeClientStream MainLI = null!;
        public async Task InitLocal(VPPTService VPPTS)
        {
            while (true)
            {
                var MainLI = new NamedPipeClientStream(".", $"VPPTS@{VPPTS.PortAssignment}", PipeDirection.InOut, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                await MainLI.ConnectAsync();
                _ = HandleAsyncLocal(VPPTS, MainLI);
            }
        }

        async Task HandleAsyncLocal(VPPTService VPPTS, NamedPipeClientStream MainLI)
        {
            using (MainLI)
            {
                using var Read = new StreamReader(MainLI);
                using var Write = new StreamWriter(MainLI) { AutoFlush = true };

                while (await Read.ReadLineAsync() is { } Line)
                {
                    string response = await ActionStringResponse(VPPTS, Write, Line);
                    await Write.WriteLineAsync(response);

                    if (!string.IsNullOrEmpty(Line))
                    {
                        CByteChar = Line.ToCharArray();
                    }
                }
            }
        }

        public static string SimpleStringResponse(string Line)
        {
            var Command = Line.Split('$', 2)[0];

            return Command switch
            {
                _ => "UNKNOWN"
            };
        }

        public async Task<string> ActionStringResponse(VPPTService VPPTS, StreamWriter Write, string Line)
        {
            var Command = Line.Split('$', 2)[0];

            return Command switch
            {
                "INIT" => await InitializeServer(VPPTS, Write) ? "SUCCESS" : "FAILURE",
                _ => "[MNET] Warning : [NetRaven.VPPTS] UNKNOWN"
            };
        }

        public static async Task<string> GetResponse(char[] ByteChar, StreamWriter Write)
        {
            if (ByteChar == null) { return "[MNET] Info : [NetRaven.VPPTS] Empty Packet Received. Ignored."; }

            if (!ValidateResponseCode(ByteChar))
            {
                await ThrowException("Runtime.GetResponseCode could not validate a packet's Response Code Header. Packet ignored.", Write);
                return "370P";
            }

            return new string(ByteChar, 0, 4) switch
            {
                "277P" => "[MNET] Info",
                _ => "370P"
            };
        }

        public async Task<bool> InitializeServer(VPPTService VPPTS, StreamWriter Write)
        {
            if (VPPTS.InitPacket == null)
            {
                await ThrowException("InitializeServer could not find Packet InitPacket in VPPTService VPPTS.", Write);
                return false;
            }

            string Architecture = Vio.GetCriticalValue(IntegralValuesIO.CValues.Architecture).ToString()!;
            string BinaryPath = StaticObjects.LocalServerBinaryPath(Architecture);

            if (!File.Exists(BinaryPath))
            {
                await ThrowException("InitializeServer could not find necessary Binary VPPTSWin" + Architecture + "Local.exe.", Write);
                return false;
            }

            await Write.WriteLineAsync(Responses.FormatLogMessage($"{VPPTS.PortAssignment} {InitPacket.VAdminEnv}, {InitPacket.NvIODBS}", Responses.LogType.Info));

            var StartInfo = new ProcessStartInfo { FileName = BinaryPath };
            StartInfo.ArgumentList.Add("$VAdministrativeEnvironment " + InitPacket.VAdminEnv);
            StartInfo.ArgumentList.Add("$NvIO_DBS " + InitPacket.NvIODBS);
            using var Server = Process.Start(StartInfo);

            await Write.WriteLineAsync("[MNET] Info : [NetRaven.VPPTS] Ready!");
            return true;
        }

        public static bool ValidateResponseCode(char[] ByteChar) =>
            ByteChar.Length >= 4 && ByteChar.Take(4).All(char.IsAsciiLetterOrDigit);

        public static Task ThrowException(string Message, StreamWriter Write) =>
            Write.WriteLineAsync("[MNET] Warning : [NetRaven.VPPTS] Exception at: " + Message);
    }

    public class VPPTService
    {
        public int PortAssignment { get; init; } = 277;
        public PacketType PacketType { get; init; } = new PacketType();
        public ConnectionType ConnectionType { get; init; } = ConnectionType.Local;
        public Header Header = new Header();
        public InitPacket? InitPacket { get; init; } = null;
        public Packet? Packet { get; init; } = null;
    }

    public class Packet
    {
        public Packet(string[] Contents)
        {

        }
    }

    public class InitPacket
    {
        public static VirtualAdministrativeEnvironment VAdminEnv;
        public static NetRavenIODataBaseService NvIODBS;

        public InitPacket(string[] Contents)
        {
            if (Contents.Contains("$VAdministrativeEnvironment NONE")) { VAdminEnv = VirtualAdministrativeEnvironment.NONE; }
            else if (Contents.Contains("$VAdministrativeEnvironment SCOPE_C")) { VAdminEnv = VirtualAdministrativeEnvironment.SCOPE_C; }
            else if (Contents.Contains("$VAdministrativeEnvironment SCOPE_ALL")) { VAdminEnv = VirtualAdministrativeEnvironment.SCOPE_ALL; }
            else if (Contents.Contains("$VAdministrativeEnvironment SCOPE_EXT")) { VAdminEnv = VirtualAdministrativeEnvironment.SCOPE_EXT; }

            if (Contents.Contains("$NvIO_DBS NULL")) { NvIODBS = NetRavenIODataBaseService.NULL; }
            else if (Contents.Contains("$NvIO_DBS LOCAL")) { NvIODBS = NetRavenIODataBaseService.LOCAL; }
            else if (Contents.Contains("$NvIO_DBS EXT_SQL")) { NvIODBS = NetRavenIODataBaseService.EXT_SQL; }
        }

        public static Task IsNull(NamedPipeClientStream MainLI, StreamWriter Write)
        {
            if (MainLI == null)
            { Runtime.ThrowException("[MNET] Error : [NetRaven.VPPTS] MainLI cannot be null.", Write); return Task.FromException(new Exception()); }
            return Task.CompletedTask;
        }
    }



    public enum PacketType
    {
        Request,
        Send,
        ActionRequest,
        Information,
        Init,
        Establish
    }

    public enum ConnectionType
    {
        External,
        Local,
        Pathways
    }

    public enum VirtualAdministrativeEnvironment
    {
        NONE,
        SCOPE_ALL,
        SCOPE_C,
        SCOPE_EXT
    }

    public enum NetRavenIODataBaseService
    {
        NULL,
        LOCAL,
        EXT_SQL
    }
}