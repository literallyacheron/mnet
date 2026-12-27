// COPYRIGHT (c) Modifine, 2026
// MPL 2.0 AND BSD 3-Clause
using System.Runtime.CompilerServices;
using static MNET.NetRaven.Mnx.Interactivity.PackageHeaders;

namespace MNET.NetRaven.Mnx.Interactivity
{
    internal static class _res
    {
        public static readonly string DataDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
        "MNET", "LibraryMNET", "_netraven");
    }
    public class PackageHeaders()
    {
        private static readonly string[] TypeSpecification =
    {
        ".mn $e _NRV_MODULE",
        ".mn $e _MACAW_FS",
        ".mn $e _MNET_COM",
        ".mn $e _APN_BUILD",
        ".mn $e _APN_DISPLAY",
        ".mn $e _NRV_COM"
    };

        private static readonly string[] Licensing =
        {
        ".mn $l $?",
        ".mn $l MIT",
        ".mn $l GPL",
        ".mn $l EXT"
    };

        private static readonly string[] ContentSpecification =
        {
        ".mn $- MODIFINE",
        ".mn $- EXT",
        ".mn $- ANYM"
    };

        public enum TypeHeaders
        {
            NetRavenModule,
            FilesystemWorker,
            MNETConnectionLibrary,
            ApplicationDataset,
            ApplicationDisplayData,
            NetRavenConnectionWorker
        }
        public enum ContentHeaders
        {
            External,
            Anonymous
        }

        public enum LicenseHeaders
        {
            OtherSpecified,
            None,
            MCL1_2,
            MCL1_3,
        }

        public string[] AddHeader(Nullable<ContentHeaders> contentHeaders, Nullable<LicenseHeaders> licenseHeaders, Nullable<TypeHeaders> typeHeaders, string[] content)
        {
            if (contentHeaders == null && licenseHeaders == null && typeHeaders == null)
            {
                Console.WriteLine("MNET.NetRaven.Mnx :: FATAL! Could not execute MNX_FSController.AddHeader; at least one value must not be null!");
                return Array.Empty<string>();
            }
            else
            {
                return HeaderFormat(contentHeaders, licenseHeaders, typeHeaders).Concat(content).ToArray();
            }
        }

        public static string[] HeaderFormat(Nullable<ContentHeaders> contentHeaders, Nullable<LicenseHeaders> licenseHeaders, Nullable<TypeHeaders> typeHeaders)
        {
            var _headerFormat = new List<string>();
            switch (contentHeaders)
            {
                case ContentHeaders.Anonymous:
                    _headerFormat.Add(".mn $- ANYM\n");
                    break;
                case ContentHeaders.External:
                    _headerFormat.Add(".mn $- EXT\n");
                    break;
                default:
                    break;
            }
            switch (typeHeaders)
            {
                case TypeHeaders.NetRavenModule:
                    _headerFormat.Add(".mn $e _NRV_MODULE\n");
                    break;
                case TypeHeaders.MNETConnectionLibrary:
                    _headerFormat.Add(".mn $e _MNET_COM\n");
                    break;
                case TypeHeaders.FilesystemWorker:
                    _headerFormat.Add(".mn $e _MACAW_FS\n");
                    break;
                case TypeHeaders.ApplicationDataset:
                    _headerFormat.Add(".mn $e _APN_BUILD\n");
                    break;
                case TypeHeaders.ApplicationDisplayData:
                    _headerFormat.Add(".mn $e _APN_DISPLAY\n");
                    break;
                case TypeHeaders.NetRavenConnectionWorker:
                    _headerFormat.Add(".mn $e _NRV_COM\n");
                    break;
                default: break;
            }
            switch (licenseHeaders)
            {
                case LicenseHeaders.None:
                    _headerFormat.Add(".mn $l $?\n");
                    break;
                case LicenseHeaders.OtherSpecified:
                    _headerFormat.Add(".mn $l EXT\n");
                    break;
                case LicenseHeaders.MCL1_2:
                    _headerFormat.Add(".mn $l MIT\n");
                    break;
                case LicenseHeaders.MCL1_3:
                    _headerFormat.Add(".mn $l GPL\n");
                    break;
            }
            return _headerFormat.ToArray();
        }

    }

    public class FSController
    {
        public readonly string _comPkg = Path.Combine(_res.DataDirectory, "_mnx");
        private readonly List<string> ValidPackageHeaders;
        public FSController()
        {
            Directory.CreateDirectory(_comPkg);
        }

        public string RelativePath(string path) => Path.Combine(_comPkg, path);

        public IEnumerable<string> GetLocalPackages(string packageRoot) => Directory.EnumerateFiles(packageRoot, "*.mnx");

        public string[] GetPackageHeadersFromDirectory(FSController fSController)
        {
            var PackageHeaders = new List<string>();
            foreach (string packageName in Directory.EnumerateFiles(fSController._comPkg))
            {
                PackageHeaders.Add(packageName + "\n");
            }
            return PackageHeaders.ToArray();
        }

        private static bool IsValidName(string? name) =>
            !string.IsNullOrWhiteSpace(name) && Path.GetFileName(name) == name;

        public bool InstallBundle(string path)
        {
            if (!File.Exists(path)) return false;

            string[] bundleContent = File.ReadAllLines(path);

            string? pkgName = ExtractContent(bundleContent, ">..META $PKGNAME").FirstOrDefault()?.Trim();
            string? datasetName = ExtractContent(bundleContent, ">..META $DATNAME").FirstOrDefault()?.Trim();

            if (!IsValidName(pkgName) || !IsValidName(datasetName)) return false;

            string[] pkg = ExtractContent(bundleContent, ">..MNXINS $PKG");
            string[] dataset = ExtractContent(bundleContent, ">..MNXINS $DAT");

            File.WriteAllLines(RelativePath(pkgName + ".mnx"), pkg);
            File.WriteAllLines(RelativePath(datasetName + ".mnx"), dataset);

            return File.Exists(RelativePath(pkgName + ".mnx")) && File.Exists(RelativePath(datasetName + ".mnx"));
        }

        public static string[] ExtractContent(string[] lines, string marker)
        {
            var result = new List<string>();
            bool inside = false;

            foreach (string line in lines)
            {
                if (line == marker)
                {
                    inside = !inside;
                    continue;
                }

                if (inside)
                    result.Add(line);
            }

            return result.ToArray();
        }

        public bool InstallPackage(string path)
        {
            if (!File.Exists(path)) return false;

            string[] bundleContent = File.ReadAllLines(path);
            string? pkgName = ExtractContent(bundleContent, ">..META $PKGNAME").FirstOrDefault()?.Trim();
            if (!IsValidName(pkgName)) return false;

            string[] pkg = ExtractContent(bundleContent, ">..MNXINS $PKG");

            File.WriteAllLines(RelativePath(pkgName + ".mnx"), pkg);
            return File.Exists(RelativePath(pkgName + ".mnx"));
        }

        public bool InstallDataset(string path)
        {
            if (!File.Exists(path)) return false;

            string[] bundleContent = File.ReadAllLines(path);
            string? datasetName = ExtractContent(bundleContent, ">..META $DATNAME").FirstOrDefault()?.Trim();
            if (!IsValidName(datasetName)) return false;

            string[] dataset = ExtractContent(bundleContent, ">..MNXINS $DAT");

            File.WriteAllLines(RelativePath(datasetName + ".mnx"), dataset);
            return File.Exists(RelativePath(datasetName + ".mnx"));
        }

        public bool RemovePackage(string pkgName)
        {
            if (!IsValidName(pkgName)) return false;

            File.Delete(RelativePath(pkgName + ".mnx"));
            return !File.Exists(RelativePath(pkgName + ".mnx"));
        }

        public bool RemoveDataset(string datasetName)
        {
            if (!IsValidName(datasetName)) return false;

            File.Delete(RelativePath(datasetName + ".mnx"));
            return !File.Exists(RelativePath(datasetName + ".mnx"));
        }
    }


    public class Headers
    {
        private readonly string[] _headers = Array.Empty<string>();
        public Headers(ContentHeaders contentHeaders, LicenseHeaders licenseHeaders, TypeHeaders typeHeaders)
        {
            _headers = HeaderFormat(contentHeaders, licenseHeaders, typeHeaders);
        }
    }


}
