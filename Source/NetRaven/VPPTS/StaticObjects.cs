// COPYRIGHT (c) Modifine, 2026
// MPL 2.0 AND BSD 3-Clause
// INCLUDE THE XML FILE: PLACE IT AT C:\Program Data\MNET\LibraryMNET\_netraven. ELSE IT WILL NOT WORK
using System;
using System.Collections.Generic;
using System.Text;

namespace MNET.NetRaven.VTTPS
{
    public class StaticObjects
    {
        public static string BasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET");
        public static string NetRavenPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "LibraryMNET", "_netraven");
        public static string BinaryPath(string Architecture) => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "LibraryMNET", "_netraven", "BinaryModules");
        public static string LocalServerBinaryPath(string Architecture) => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "LibraryMNET", "_netraven", "BinaryModules", "VPPTSWin" + Architecture + "Local.exe");
        public static string WorkerServiceInstallationBinaryPath(string Architecture) => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "LibraryMNET", "_netraven", "BinaryModules", "VPPTSWin" + Architecture + "WorkerInit.exe");
    }
}
