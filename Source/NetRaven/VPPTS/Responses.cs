// COPYRIGHT (c) Modifine, 2026
// MPL 2.0 AND BSD 3-Clause
// INCLUDE THE XML FILE: PLACE IT AT C:\Program Data\MNET\LibraryMNET\_netraven. ELSE IT WILL NOT WORK
using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Text;

namespace MNET.NetRaven.VTTPS
{
    public class Responses
    {
        public static IntegralValuesIO io = new IntegralValuesIO();
        public static string[] InitResponseX7XC(int Port, int Prefix, int Suffix, VirtualAdministrativeEnvironment VAdminEnv, NetRavenIODataBaseService NvIODBS)
        {
            return new string[] {
                "[MNET]",
                " Info : ",
                "[NetRaven.VPPTS]",
                Prefix + "7" + Suffix + "C",
                "> INIT [EXTERNAL] VPPTSWin" + io.GetCriticalValue(IntegralValuesIO.CValues.Architecture) + "Local.exe ?ARGMN=",
                "$VAdministrativeEnvironment "+ VAdminEnv.ToString() + " $NvIO_DBS " + NvIODBS.ToString()
            };
        }

        public static string[] EmptyResponse0X0P(int Port, int ResponseValue)
        {
            return new string[]
            {
                "[MNET]",
                " Info : ",
                "[NetRaven.VPPTS]",
                "0" + ResponseValue + "0P",
                "> EMPTY Null Packet Received. Ignored.",
                ""
            };
        }

        public static string[] InvalidResponse3X0P(int Port, int ResponseValue)
        {
            return new string[]
            {
                "[MNET]",
                " Warning : ",
                "[NetRaven.VPPTS]",
                "3" + ResponseValue + "0P",
                "> NOTFOUND Packet with INVALID Headers received! Ignored.",
                ""
            };
        }
    }
}
