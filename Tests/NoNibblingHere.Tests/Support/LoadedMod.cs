using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

namespace NoNibblingHere.Tests
{
    /// <summary>
    /// The built mod, loaded along with the installed game's code but without starting the game.
    /// Tools/Check.ps1 builds the mod before it runs the tests.
    /// </summary>
    internal static class LoadedMod
    {
        private static readonly string AssembliesDir = Path.Combine(RepoRoot.Path, "1.7", "Assemblies");
        private static readonly Lazy<Assembly> Loaded = new(Load);

        public static Assembly Assembly => Loaded.Value;

        private static Assembly Load()
        {
            string path = Path.Combine(AssembliesDir, "NoNibblingHere.dll");
            if (!File.Exists(path))
            {
                throw new InvalidOperationException("Build the mod first: dotnet build Source/NoNibblingHere -c Release");
            }
            AssemblyLoadContext.Default.Resolving += (context, name) =>
            {
                string gameFile = Path.Combine(GameInstall.Dir, name.Name + ".dll");
                return File.Exists(gameFile) ? context.LoadFromAssemblyPath(gameFile) : null;
            };
            return AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
        }
    }
}
