using System;
using System.IO;
using System.Reflection;

namespace RevitScheduleSync.App
{
    /// <summary>Fixed identifiers and names used across the add-in.</summary>
    internal static class PluginInfo
    {
        public const string ProductName = "ScheduleDock";

        /// <summary>Shared tab for all Pnyx add-ins; each tool adds its own panel.</summary>
        public const string RibbonTabName = "Pnyx Tools";
        public const string RibbonPanelName = ProductName;
        public const string OpenCommandButtonName = "RSS_OpenScheduleSync";
        public const string OpenCommandButtonText = "Schedule\nDock";
        public const string AboutButtonName = "RSS_About";
        public const string AboutButtonText = "About";

        public const string SupportEmail = "pynxsg@gmail.com";
        public const string RepositoryUrl = "https://github.com/noddlesskcho/Revit-Excel-Link";
        public const string LatestReleaseUrl = RepositoryUrl + "/releases/latest";
        public const string PrivacyPolicyUrl = RepositoryUrl + "/blob/main/PRIVACY.md";

        /// <summary>Online help, used when the bundled help page is missing (developer installs).</summary>
        public const string OnlineHelpUrl = RepositoryUrl + "#readme";

        /// <summary>The bundled help page (file path) for the add-in in <paramref name="addinFolder"/>, else the online help.</summary>
        public static string HelpTarget(string addinFolder)
        {
            var bundle = FindBundleFolder(addinFolder);
            var page = bundle == null ? null : Path.Combine(bundle, "Contents", "Resources", "help.html");
            return page != null && File.Exists(page) ? page : OnlineHelpUrl;
        }

        /// <summary>The .bundle folder (holds PackageContents.xml) above the add-in DLL, or null for a developer install.</summary>
        public static string? FindBundleFolder(string start)
        {
            for (var folder = new DirectoryInfo(start); folder != null; folder = folder.Parent)
            {
                if (File.Exists(Path.Combine(folder.FullName, "PackageContents.xml")))
                {
                    return folder.FullName;
                }
            }

            return null;
        }

        /// <summary>Major.minor.patch, compared with the GitHub release tag by the update check.</summary>
        public static Version NumericVersion
        {
            get
            {
                var v = typeof(PluginInfo).Assembly.GetName().Version ?? new Version(0, 0, 0);
                return new Version(v.Major, v.Minor, Math.Max(v.Build, 0));
            }
        }

        public static string Version =>
            typeof(PluginInfo).Assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
                .InformationalVersion.Split('+')[0]
            ?? typeof(PluginInfo).Assembly.GetName().Version?.ToString()
            ?? "unknown";
    }
}
