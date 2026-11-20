using System.Security.Cryptography;
using System.Text;

namespace Engine.Animation.Assets;

public static class ClipIdentity
{
    public static string Create(string name, bool uniqueName, IReadOnlyList<AnimationChannel> channels)
    {
        if (uniqueName && !string.IsNullOrWhiteSpace(name)) return name;
        using var bytes = new MemoryStream();
        using (var writer = new BinaryWriter(bytes, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write(name);
            foreach (var channel in channels.OrderBy(c => c.NodeIndex))
            {
                writer.Write(channel.NodeIndex);
                writer.Write(channel.Translations.Length);
                foreach (var k in channel.Translations) { writer.Write(k.Time); writer.Write(k.Value.X); writer.Write(k.Value.Y); writer.Write(k.Value.Z); }
                writer.Write(channel.Rotations.Length);
                foreach (var k in channel.Rotations) { writer.Write(k.Time); writer.Write(k.Value.X); writer.Write(k.Value.Y); writer.Write(k.Value.Z); writer.Write(k.Value.W); }
                writer.Write(channel.Scales.Length);
                foreach (var k in channel.Scales) { writer.Write(k.Time); writer.Write(k.Value.X); writer.Write(k.Value.Y); writer.Write(k.Value.Z); }
            }
        }
        return "@" + Convert.ToHexString(SHA256.HashData(bytes.ToArray()));
    }
}
