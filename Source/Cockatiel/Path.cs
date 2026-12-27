// COPYRIGHT (c) Modifine, 2026
// MPL 2.0 AND BSD 3-Clause
namespace MNET.InputTransform.BaseValues
{
    public class BasePath
    {
        public readonly string MNETRoot = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET");
        public readonly string ResourcesStatic = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "MNET", "ResourcesStatic");
        public readonly string FilesystemSchema = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "MNET", "FilesystemSchema");
        public readonly string LibraryAssembly = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "LibraryAssembly");
        public readonly string LibraryMNET = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "LibraryMNET");
        public readonly string LibraryModules = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "LibraryModules");
        public readonly string NetRavenModules = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "LibraryMNET", "_netraven");
        public readonly string MNETCockatiel = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "LibraryAssembly", "_cockatiel");
        public readonly string NetRavenMNX = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "LibraryMNET", "_netraven", "_mnx");
        public readonly string InputTransformModules = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "LibraryMNET", "_inputTransform");
        public readonly string CombinedApplicationData = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "DynamicContent", "_appData");
    }

    public class MacawStudioPath
    {
        public readonly string Projects = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "DynamicContent", "_appData", "MacawStudio", "mcs");
        public readonly string IconTemplates = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "DynamicContent", "_appData", "MacawStudio", "staticTemplates");
        public readonly string YAMLOutput = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "DynamicContent", "_appData", "MacawStudio", "YAML");
    }
}
