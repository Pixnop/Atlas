using System.IO.Compression;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;
using Vintagestory.API.Common;

namespace Atlas.Internal.Staging;

/// <summary>Reads the side a staged mod declares in its modinfo, without loading it, and words the
/// failure for a mod the 1.23 loader disabled for it. Since 1.23 the mod loader disables a mod whose
/// modinfo side does not include the server before unpacking it, logging at Notification level
/// only; Atlas boots the server, so such a mod would be silently absent.</summary>
internal static class StagedModSide
{
    /// <summary>Whether a declared side includes the server. An absent or unreadable value counts
    /// as including it, the engine's own default being universal.</summary>
    /// <param name="side">The declared side, as the modinfo spells it.</param>
    /// <returns><see langword="false"/> only for a side that is a known value without the server flag.</returns>
    public static bool IncludesServer(string? side)
        => !Enum.TryParse(side, ignoreCase: true, out EnumAppSide parsed)
            || !Enum.IsDefined(parsed)
            || parsed.HasFlag(EnumAppSide.Server);

    /// <summary>Words the boot failure for a staged mod that is not loaded and does not include the server.</summary>
    /// <param name="modName">The mod, as the user staged it.</param>
    /// <param name="side">The side its modinfo declares.</param>
    /// <returns>The exception message.</returns>
    public static string Describe(string modName, string side)
        => $"Staged mod '{modName}' declares side '{side}' in its modinfo, which does not include the " +
           "server, so Vintage Story 1.23 and later disable it on the server Atlas boots and it never loads. " +
           "Set its side to 'Universal' or 'Server' (modinfo.json \"side\", or ModInfo(Side = ...)) " +
           "to test it here, or remove it from [AtlasMod].";

    /// <summary>Reads the side a staged mod declares: <c>modinfo.json</c> for a folder or zip, the
    /// <c>ModInfo</c> assembly attribute for a dll.</summary>
    /// <param name="stagedPath">The staged dll, folder or zip.</param>
    /// <returns>The declared side, or <see langword="null"/> when none is declared or readable.</returns>
    public static string? Read(string stagedPath)
    {
        try
        {
            if (Directory.Exists(stagedPath))
            {
                string json = Path.Combine(stagedPath, "modinfo.json");
                return File.Exists(json) ? SideOfJson(File.ReadAllText(json)) : null;
            }

            if (stagedPath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
            {
                using ZipArchive zip = ZipFile.OpenRead(stagedPath);
                ZipArchiveEntry? entry = zip.Entries.FirstOrDefault(
                    e => string.Equals(e.FullName, "modinfo.json", StringComparison.OrdinalIgnoreCase));
                if (entry is null)
                {
                    return null;
                }

                using var reader = new StreamReader(entry.Open());
                return SideOfJson(reader.ReadToEnd());
            }

            return stagedPath.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) ? SideOfAssembly(stagedPath) : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException
            or JsonException or BadImageFormatException or InvalidOperationException)
        {
            return null;
        }
    }

    // The engine reads modinfo.json leniently (Newtonsoft: comments, trailing commas, any key case).
    private static string? SideOfJson(string json)
    {
        using JsonDocument doc = JsonDocument.Parse(
            json,
            new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
        if (doc.RootElement.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        foreach (JsonProperty property in doc.RootElement.EnumerateObject())
        {
            if (string.Equals(property.Name, "side", StringComparison.OrdinalIgnoreCase)
                && property.Value.ValueKind == JsonValueKind.String)
            {
                return property.Value.GetString();
            }
        }

        return null;
    }

    // ModInfoAttribute takes string constructor arguments and named properties of string, bool and
    // string[] type, so the blob is read by hand: prolog, one serialized string per constructor
    // parameter, then the named arguments (kind, type, name, value). Bool and string[] values are
    // skipped to reach Side; any other named-argument type stops the read.
    private static string? SideOfAssembly(string path)
    {
        using var pe = new PEReader(File.OpenRead(path));
        if (!pe.HasMetadata)
        {
            return null;
        }

        MetadataReader md = pe.GetMetadataReader();
        foreach (CustomAttributeHandle handle in md.GetAssemblyDefinition().GetCustomAttributes())
        {
            CustomAttribute attribute = md.GetCustomAttribute(handle);
            if (!IsModInfo(md, attribute.Constructor))
            {
                continue;
            }

            BlobReader ctor = md.GetBlobReader(md.GetMemberReference((MemberReferenceHandle)attribute.Constructor).Signature);
            ctor.ReadByte();
            int parameters = ctor.ReadCompressedInteger();
            BlobReader blob = md.GetBlobReader(attribute.Value);
            blob.ReadUInt16();
            for (int i = 0; i < parameters; i++)
            {
                blob.ReadSerializedString();
            }

            for (int named = blob.ReadUInt16(); named > 0; named--)
            {
                blob.ReadByte();
                byte type = blob.ReadByte();
                bool stringArray = type == 0x1D && blob.ReadByte() == 0x0E;
                if (type is not (0x0E or 0x02) && !stringArray)
                {
                    return null;
                }

                string? name = blob.ReadSerializedString();
                if (type == 0x02)
                {
                    blob.ReadByte();
                }
                else if (stringArray)
                {
                    // 0xFFFFFFFF is a null array.
                    for (int count = blob.ReadInt32(); count > 0; count--)
                    {
                        blob.ReadSerializedString();
                    }
                }
                else
                {
                    string? value = blob.ReadSerializedString();
                    if (name == "Side")
                    {
                        return value;
                    }
                }
            }
        }

        return null;
    }

    private static bool IsModInfo(MetadataReader md, EntityHandle ctor)
        => ctor.Kind == HandleKind.MemberReference
            && md.GetMemberReference((MemberReferenceHandle)ctor).Parent is { Kind: HandleKind.TypeReference } parent
            && md.GetString(md.GetTypeReference((TypeReferenceHandle)parent).Name) == "ModInfoAttribute";
}
