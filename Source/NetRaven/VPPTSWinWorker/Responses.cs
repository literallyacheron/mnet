using System;
using System.Collections.Generic;
using System.Text;

namespace VPPTSWinXWorker
{
    public class Responses
    {
        public enum LogType
        {
            Info,
            Warn,
            Error,
            Fatal
        }
        public static string FormatLogMessage(string logMessage, LogType logType)
        {
            return $"[MNET] {logType.ToString().ToUpperInvariant()} : [NetRaven.VPPTSWorker] {logMessage} (at: {DateTime.Now.ToShortTimeString()})";
        }
    }
}
