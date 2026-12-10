using System;
using System.Diagnostics;
using System.IO;
using XUnity.AutoTranslator.Plugin.Core.Updating;
static class Harness
{
    static int Main(string[] a)
    {
        if (Environment.GetEnvironmentVariable("HARNESS_STRIP_TEST") == "1")
        {
            var psi = new ProcessStartInfo("x") { UseShellExecute = false };
            psi.EnvironmentVariables["doorstop_lowercase_key"] = "1";
            var removed = ShadowUpdateGate.StripLoaderEnv(psi);
            Console.WriteLine("STRIPPED=" + string.Join(",", removed));
            foreach (var k in new[] { "DOORSTOP_INITIALIZED", "DOORSTOP_PROCESS_PATH", "DOORSTOP_DISABLE", "SteamAppId", "PATH" })
                Console.WriteLine("HAS_" + k + "=" + (psi.EnvironmentVariables.ContainsKey(k) ? "yes" : "no"));
            return 0;
        }
        var fake = Environment.GetEnvironmentVariable("FAKE_GAME_EXE");
        var t0 = DateTime.UtcNow;
        Console.WriteLine("HARNESS start args=[" + string.Join("|", a) + "] justUpdated=" + Environment.GetEnvironmentVariable("SHADOWTRANSLATE_JUST_UPDATED"));
        ShadowUpdateGate.Run(Environment.GetEnvironmentVariable("PLUGIN_VERSION") ?? "0.1.0", Console.WriteLine, fake);
        Console.WriteLine("GAME_CONTINUES after " + (int)(DateTime.UtcNow - t0).TotalMilliseconds + " ms");
        return 0;
    }
}
