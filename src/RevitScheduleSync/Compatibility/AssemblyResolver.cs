#if NETFRAMEWORK
using System;
using System.IO;
using System.Reflection;

namespace RevitScheduleSync
{
    /// <summary>
    /// Revit 2024 (.NET Framework) has no binding redirects for add-ins. ClosedXML's dependencies reference
    /// slightly different versions of each other (System.Memory, System.Buffers, ...), so a load that fails on
    /// the exact version is answered with the copy shipped next to this add-in, or for System.Memory and
    /// System.Buffers with Revit's own copy (see <see cref="HostShared"/>).
    /// </summary>
    internal static class AssemblyResolver
    {
        private static readonly string Folder = Path.GetDirectoryName(typeof(AssemblyResolver).Assembly.Location)!;

        public static void Register()
        {
            AppDomain.CurrentDomain.AssemblyResolve += Resolve;
            MoveToFront();
        }

        public static void Unregister() => AppDomain.CurrentDomain.AssemblyResolve -= Resolve;

        /// <summary>
        /// Puts this handler before those of add-ins loaded earlier. Some (e.g. DiRoots One) answer any
        /// System.Memory request with their own copy, so ClosedXML would get theirs while its parser binds to
        /// Revit's copy. The first handler that returns an assembly wins; this one returns null for everything
        /// that is not a request from our own folder, so other add-ins are not affected.
        /// </summary>
        private static void MoveToFront()
        {
            try
            {
                var field = typeof(AppDomain).GetField("_AssemblyResolve", BindingFlags.NonPublic | BindingFlags.Instance);
                if (field?.GetValue(AppDomain.CurrentDomain) is ResolveEventHandler all)
                {
                    ResolveEventHandler ours = Resolve;
                    var others = (ResolveEventHandler?)Delegate.Remove(all, ours);
                    field.SetValue(AppDomain.CurrentDomain, (ResolveEventHandler)Delegate.Combine(ours, others));
                }
            }
            catch (Exception)
            {
                // Not available on this runtime: the handler stays at the end of the list.
            }
        }

        private static Assembly? Resolve(object? sender, ResolveEventArgs args)
        {
            var requested = new AssemblyName(args.Name);
            var path = Path.Combine(Folder, requested.Name + ".dll");
            if (!File.Exists(path))
            {
                return null;
            }

            // This handler sees every failed load in Revit's AppDomain. Answer our own assemblies' requests, and
            // other requests only when our copy is not older than the version asked for; anything else would
            // hand another add-in a library it cannot use.
            var requester = args.RequestingAssembly;
            bool fromUs = requester != null
                ? IsOurs(requester)
                : CalledFromOurFolder(); // the runtime often does not say who asked, e.g. for ClosedXML's dependencies
            if (!fromUs && requested.Version != null)
            {
                var ours = AssemblyName.GetAssemblyName(path).Version;
                if (ours == null || ours < requested.Version)
                {
                    return null;
                }
            }

            // Types from these libraries (ReadOnlySpan, ArrayPool ...) are passed between ClosedXML and its parser.
            // Revit 2024 ships its own copies, and a request that matches Revit's version exactly binds to Revit's
            // copy without asking us. Answering the other requests with our copy would load the library twice and
            // ClosedXML fails with "Method 'ErrorValue' ... does not have an implementation". So use Revit's copy.
            if (fromUs && HostShared(requested.Name) is { } host)
            {
                return host;
            }

            foreach (var loaded in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (!loaded.IsDynamic && string.Equals(loaded.Location, path, StringComparison.OrdinalIgnoreCase))
                {
                    return loaded;
                }
            }

            return Assembly.LoadFrom(path);
        }

        private static bool IsOurs(Assembly assembly) =>
            !assembly.IsDynamic
            && string.Equals(Path.GetDirectoryName(assembly.Location), Folder, StringComparison.OrdinalIgnoreCase);

        /// <summary>True when code from our folder (this add-in or ClosedXML) is on the stack, outside this class.</summary>
        private static bool CalledFromOurFolder()
        {
            foreach (var frame in new System.Diagnostics.StackTrace(false).GetFrames() ?? [])
            {
                var type = frame.GetMethod()?.DeclaringType;
                if (type != null && type != typeof(AssemblyResolver) && IsOurs(type.Assembly))
                {
                    return true;
                }
            }

            return false;
        }

        private static readonly string[] SharedWithHost = ["System.Memory", "System.Buffers"];

        /// <summary>Revit's own copy of a shared library (already loaded, or next to Revit.exe), else null.</summary>
        private static Assembly? HostShared(string? name)
        {
            if (name == null || Array.IndexOf(SharedWithHost, name) < 0)
            {
                return null;
            }

            var hostPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name + ".dll");
            if (!File.Exists(hostPath))
            {
                return null;
            }

            foreach (var loaded in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (!loaded.IsDynamic && string.Equals(loaded.Location, hostPath, StringComparison.OrdinalIgnoreCase))
                {
                    return loaded;
                }
            }

            // Loading by its exact name puts it in the same load context as Revit's own binds to it.
            return Assembly.Load(AssemblyName.GetAssemblyName(hostPath));
        }
    }
}
#endif
