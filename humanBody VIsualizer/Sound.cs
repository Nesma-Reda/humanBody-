using System.Media;

namespace HumanBody;

// Builds the "lub-dub" heartbeat sound in memory
static class Sound
{
    public static SoundPlayer CreateHeartbeat()
    {
        const int rate = 22050, samples = 8820, bytes = samples * 2;
        var stream = new MemoryStream();
        var w = new BinaryWriter(stream);

        // WAV header: mono, 16-bit
        w.Write("RIFF"u8); w.Write(36 + bytes); w.Write("WAVEfmt "u8);
        w.Write(16); w.Write((short)1); w.Write((short)1);
        w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16);
        w.Write("data"u8); w.Write(bytes);

        for (int i = 0; i < samples; i++)
        {
            float t = i / (float)rate;
            float v = Thump(t, 90, 1f) + Thump(t - 0.22f, 120, 0.7f);
            w.Write((short)(28000 * Math.Clamp(v, -1f, 1f)));
        }

        stream.Position = 0;
        var player = new SoundPlayer(stream);
        player.Load();
        return player;
    }

    // A short sine wave that fades out quickly
    static float Thump(float t, float freq, float volume) =>
        t < 0 ? 0 : volume * MathF.Exp(-28 * t) * MathF.Min(1, 200 * t) * MathF.Sin(MathF.Tau * freq * t);
}