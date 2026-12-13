using System.Reflection;
using System.Resources;

[assembly: AssemblyTitle("NumLock Utility")]
[assembly: AssemblyProduct("NumLock Utility")]
[assembly: NeutralResourcesLanguage("en")]
[assembly: AssemblyVersion(NumLockUtility.AppVersion.Number)]
[assembly: AssemblyFileVersion(NumLockUtility.AppVersion.Number)]
[assembly: AssemblyInformationalVersion(NumLockUtility.AppVersion.Number)]

namespace NumLockUtility
{
    internal static class AppVersion
    {
        public const string Number = "1.0.0";
    }
}
