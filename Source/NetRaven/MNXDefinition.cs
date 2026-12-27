using MNET.NetRaven.Mnx.Interactivity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MNET.NetRaven.Mnx.PackageDefinition
{
    public class MNXExecutableComponents
    {
        public bool PackageMnx(Headers headers, MNXExecutableComponents components)
        {
            return true;
        }
        public enum MNXExecutableAction
        {
            NetRavenLoad,
            MNETFetch,
            MNETUpload,
            MNETAuthorization,
            MNETLocal,
            MacawLoad,
            YAMLBuild,
            ModelDisplayTest,
            TextureDisplayTest,
            LocalSpigotRuntime
        }
        public MNXExecutableComponents(string? csharp)
        {

        }
    }
}
