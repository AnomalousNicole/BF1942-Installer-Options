// The master server patch: BF1942.exe and a few files in Mods that make the game's server list work again, through
// master.bf1942.org (EA's game used GameSpy's master server, which closed in 2014). Setup always installs it; the card
// on the Fixes and extras tab says whether every file is still there, and puts the ones that aren't back.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BF1942Options;

// CanReinstall: there is a copy of the patch to install from, and a game folder with a library to put it in
sealed record PatchState(bool Installed, string Text, bool CanReinstall);

static partial class Game
{
    const string LibMasterServer = "Master server patch";   // in the library, with the same subfolders as the game

    // Each file of the patch with its SHA-256. Listed here rather than read from the library, so a copy an antivirus
    // removed or damaged there is noticed. The installers' master_server_patch folders hold the same files.
    const string ModDllSha256 = "5DB94EA730AAC863B53BC4ED6B885A53C5D23834B1A3EECAC265DAB77CCF02AE";
    static readonly (string File, string Sha256)[] MasterServerFiles =
    {
        ("BF1942.exe", "DECBB52F2D10420AED4CE91F6BF0BF56895D42071D3483847026BEBC8B11A57C"),
        (@"Mods\bf1942\contentCrc32.con", "D18C89B2A6C1521B8234C0319B64D1952702F310D1F7331C7CB40C75B59AD883"),
        (@"Mods\bf1942\Init.con", "5301918FB951F409C5642F8416119EC37B821C6BB0C27FC33742A0785AEE8466"),
        (@"Mods\bf1942\Mod.dll", ModDllSha256),
        (@"Mods\XPack1\Mod.dll", ModDllSha256),
        (@"Mods\XPack2\Mod.dll", ModDllSha256),
    };

    static bool HasHash(string path, string sha256) => File.Exists(path) && Hash(path) == sha256;

    // The complete, undamaged copy of the patch: the game folder's library, or the one a standalone copy of the app
    // brings (a folder set up by an older one has none in its library). null when neither is.
    static string? MasterServerSource() =>
        new[] { L(LibMasterServer), Path.Combine(Bundled, LibMasterServer) }
            .FirstOrDefault(dir => MasterServerFiles.All(p => HasHash(Path.Combine(dir, p.File), p.Sha256)));

    // A file is there when its SHA-256 is the patch's. An expansion this game folder doesn't have needs no Mod.dll: a
    // Mods\XPack1 with only that in it would not be a working expansion.
    static List<string> MasterServerMissing(string source) => MasterServerFiles
        .Where(p => !p.File.StartsWith(@"Mods\XPack", StringComparison.OrdinalIgnoreCase) || Directory.Exists(Path.GetDirectoryName(G(p.File))))
        .Where(p => !HasHash(G(p.File), p.Sha256) && !(p.File == "BF1942.exe" && IsPatchedByDataField42(Path.Combine(source, p.File))))
        .Select(p => p.File)
        .ToList();

    // DataField42 writes a patch of its own into BF1942.exe. The game's exe is still the master server patch's when it
    // is identical to it with DataField42's bytes taken out.
    static bool IsPatchedByDataField42(string patchExe)
    {
        string exe = G("BF1942.exe");
        if (!File.Exists(exe) || new FileInfo(exe).Length != new FileInfo(patchExe).Length) return false;
        byte[] data = File.ReadAllBytes(exe);
        return SwapDataField42Patch(data, add: false) && data.AsSpan().SequenceEqual(File.ReadAllBytes(patchExe));
    }

    public static PatchState CheckMasterServerPatch()
    {
        if (!LibraryFound) return new PatchState(false, "Not checked: no game folder yet.", false);
        if (MasterServerSource() is not { } source) return new PatchState(false, "Its files are missing from Options.", false);
        List<string> missing = MasterServerMissing(source);
        if (missing.Count == 0) return new PatchState(true, "Installed.", false);
        string text = "Missing: " + Path.GetFileName(missing[0]) + (missing.Count > 1 ? $" and {missing.Count - 1} more." : ".");
        // DataField42 is installed here and BF1942.exe is the one it patched: Reinstall stays off until it is removed
        return DataField42OwnsExe()
            ? new PatchState(false, text + " Remove DataField42 to reinstall.", false)
            : new PatchState(false, text, true);
    }

    // DataField42 is installed in this game folder, and the game's BF1942.exe has its patch
    static bool DataField42OwnsExe()
    {
        string exe = G("BF1942.exe");
        return DataField42Here && File.Exists(exe) && SwapDataField42Patch(File.ReadAllBytes(exe), add: false);
    }

    // Puts the files that are missing or different back. The game folder's own ones go in Backup first, as with Apply.
    public static void ReinstallMasterServerPatch()
    {
        BackedUp.Clear();
        string source = MasterServerSource() ?? throw new FileNotFoundException("the patch's files are missing from the game folder's Options folder.");
        if (DataField42OwnsExe())
            throw new InvalidOperationException("DataField42 has patched BF1942.exe. Remove DataField42 on the Programs tab first.");
        Log("Reinstalling the master server patch from " + source);
        foreach (string f in MasterServerMissing(source))
        {
            string dest = G(f);
            Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
            Backup(f);
            if (File.Exists(dest)) File.SetAttributes(dest, FileAttributes.Normal);
            File.Copy(Path.Combine(source, f), dest, true);
            Log("Copied " + f + " of the master server patch");
            // The new exe gets DataField42's patch again while that is installed here, so the game still starts it
            // for a missing map
            if (f == "BF1942.exe" && DataField42Here && File.Exists(G("DataField42.exe")))
            {
                byte[] data = File.ReadAllBytes(dest);
                if (SwapDataField42Patch(data, add: true))
                {
                    File.WriteAllBytes(dest, data);
                    Log("Put DataField42's patch in BF1942.exe again");
                }
            }
        }
        // Removing DataField42 puts this copy back, which must not undo the master server patch
        if (File.Exists(BeforeDataField42))
        {
            File.SetAttributes(BeforeDataField42, FileAttributes.Normal);
            File.Copy(Path.Combine(source, "BF1942.exe"), BeforeDataField42, true);
        }
        List<string> still = MasterServerMissing(source);
        if (still.Count > 0) throw new IOException(string.Join(", ", still) + " did not stay in the game folder.");
    }
}
