using System.Diagnostics;
using System.Reflection;

namespace Hotline.Panels
{
    /// <summary>
    /// Finds the mod that registered a panel, action, toggle or slider. The Hotline.Api shim is compiled into each
    /// consumer mod and calls the bridge delegates directly, so the nearest stack frame outside Hotline and the
    /// framework assemblies belongs to that mod. Its assembly owns the label, which the overlay translates from that
    /// mod's own language tables when it draws it.
    /// </summary>
    internal static class Owner
    {
        private static readonly Assembly Self = typeof(Owner).Assembly;

        /// <summary>The registering mod's assembly, or null when only Hotline itself is on the stack.</summary>
        internal static Assembly Caller()
        {
            try
            {
                var frames = new StackTrace(1, false).GetFrames();
                if (frames == null) return null;
                foreach (var f in frames)
                {
                    Assembly a = f.GetMethod()?.DeclaringType?.Assembly;
                    if (a == null || a == Self) continue;
                    string n = a.GetName().Name;
                    if (n == "mscorlib" || n.StartsWith("System") || n.StartsWith("Il2Cpp") || n.StartsWith("Unity")
                        || n.StartsWith("MelonLoader") || n.StartsWith("0Harmony") || n.StartsWith("Microsoft")
                        || n.StartsWith("Assembly-CSharp")) continue;
                    return a;
                }
            }
            catch (System.Exception e)
            {
                Core.Log?.Warning("[hotline] could not tell which mod registered a panel control, its label stays in English: " + e.Message);
            }
            return null;
        }
    }
}
