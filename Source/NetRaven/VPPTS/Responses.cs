using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace MNET.NetRaven.VTTPS
{
    public class Responses
    {
        public static IntegralValuesIO io = new IntegralValuesIO();
        public static string FormatLogMessage(string message, LogType logType) => $"[MNET] {logType} : [NetRaven.VPPTS] {message}\n";

        public static string InvalidResponse(ResponseCode code, ResponseCodeType codeType)
        {
            string RawCode = $"{(int)code:D3}{codeType}";
            string MessageContent = string.Empty;
            LogType logType;
            switch (RawCode + codeType.ToString())
            {
                case "080F":
                    MessageContent = "FAIL Empty Packet received! Ignored.";
                    logType = LogType.Warning;
                    break;
                case "040F":
                    MessageContent = "FAIL Empty Request! Ignored.";
                    logType = LogType.Warning;
                    break;
                case "380F":
                    MessageContent = "FAIL Invalid Packet received! Ignored.";
                    logType = LogType.Warning;
                    break;
                case "900F":
                    MessageContent = "FAIL Could not complete Request.";
                    logType = LogType.Error;
                    break;
                case "373C":
                    MessageContent = "COMPLETE Initialization Completed!";
                    logType = LogType.Info;
                    break;
                case "378C":
                    MessageContent = "COMPLETE Connection established.";
                    logType = LogType.Info;
                    break;
                case "330C":
                    MessageContent = "COMPLETE Received Content.";
                    logType = LogType.Info;
                    break;
                case "006L":
                    MessageContent = "LOSS Bad Request received.";
                    logType = LogType.Warning;
                    break;
                case "002L":
                    MessageContent = "LOSS Not Found.";
                    logType = LogType.Warning;
                    break;
                case "309P":
                    MessageContent = "DATA Returning requested Content.";
                    logType = LogType.Info;
                    break;
                case "990P":
                    MessageContent = "DATA Invalid Parse! This should not be ignored!";
                    logType = LogType.Fatal;
                    break;
                case "296P":
                    MessageContent = "DATA Not Found.";
                    logType = LogType.Warning;
                    break;
                default:
                    logType = LogType.Error;
                    MessageContent = "That is not a valid code.";
                    break;
            }
            return FormatLogMessage($"{RawCode + codeType.ToString()} > {MessageContent}", logType);
        }

        public enum ResponseCode
        {
            InvalidEmptyPacket080 = 080,
            InvalidEmptyRequest040 = 040,
            InvalidBadPacket380 = 380,
            InvalidCouldNotComplete900 = 900,
            OKInitCompleted373 = 373,
            OKEstablished378 = 378,
            OKReceived330 = 330,
            GatewayBadRequest006 = 006,
            GatewayNotFound002 = 002,
            OKCompleted370 = 370,
            DataReturnContent309 = 309,
            DataInvalidParse990 = 990,
            DataNotFound296 = 296
        }

        public enum ResponseCodeType
        {
            F,
            P,
            L,
            C
        }

        public enum LogType
        {
            Info,
            Warning,
            Error,
            Fatal
        }
        // quick explanation
        // IntIntIntLetter (e.g. 270C) = 2 -> How critical is this to the server's health,
        // 7 -> How critical is this regarding Data/packets, 0 -> How critical is this to the active Connection
        // C -> More elaboration on type (e.g. DataNotFound = 2(Dont' allow this if repeated) 
        // 9(Are we missing critical Data?) 6(This seems a lil sketchy idk) P(Packet, so VPPTS error, not HTTP)
    }
}
