// COPYRIGHT (c) Modifine, 2026
// MPL 2.0 AND BSD 3-Clause
// INCLUDE THE XML FILE: PLACE IT AT C:\Program Data\MNET\LibraryMNET\_netraven. ELSE IT WILL NOT WORK
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace MNET.NetRaven.VTTPS
{
    public class IntegralValuesIO
    {
        public static readonly string IVal = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "MNET", "LibraryMNET", "_netraven", "VPPTS.CVAL.xml");
        public static XDocument XMLDIVal = XDocument.Load(IVal);
        public static XElement? GNI = XMLDIVal.Root?.Element("GoNetInstructions");
        public static XElement? CB = XMLDIVal.Root?.Element("CockatielBinaries");
        public object GetCriticalValue(CValues CValue)
        {
            switch (CValue)
            {
                case CValues.TrustedHeaders:
                    string[] THRes = XMLDIVal.Root?
                        .Element("TrustedRequestHeaders")?
                        .Elements()
                        .Select(el => el.Value.Trim())
                        .ToArray() ?? Array.Empty<string>();
                    return THRes;

                case CValues.Architecture:
                    string ARes = XMLDIVal.Root?
                        .Element("ArchitectureType")?
                        .Value.Trim() ?? "";
                    return ARes;

                case CValues.GoNetInstructionsPortExt:
                    bool[] GNIERes = GNI?
                        .Element("PortExt")?
                        .Elements()
                        .Where(el => !el.HasElements)
                        .Select(el => bool.Parse(el.Value.Trim()))
                        .ToArray() ?? Array.Empty<bool>();
                    return GNIERes;

                case CValues.GoNetInstructionsPortLoc:
                    bool[] GNILRes = GNI?
                        .Element("PortLoc")?
                        .Elements()
                        .Where(el => !el.HasElements)
                        .Select(el => bool.Parse(el.Value.Trim()))
                        .ToArray() ?? Array.Empty<bool>();
                    return GNILRes;

                case CValues.UseCockatielBinaries:
                    bool UCBRes = (bool?)CB?.Element("UseCockatielBinaries") ?? false;
                    return UCBRes;

                case CValues.AvailableCockatielBinaries:
                    bool ACBRes = (bool?)CB?.Element("AvailableCockatielBinaries") ?? false;
                    return ACBRes;
            }
            return "";
        }

        public enum CValues
        {
            Architecture,
            TrustedHeaders,
            AvailableCockatielBinaries,
            UseCockatielBinaries,
            GoNetInstructionsPortExt,
            GoNetInstructionsPortLoc,
        }

    }
}
