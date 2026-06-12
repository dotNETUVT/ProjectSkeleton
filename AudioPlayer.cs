using NVorbis;
using Silk.NET.SDL;

namespace TheAdventure;

//Intreaga clasa este scrisa exclusiv de AI, am dorit sa pun si sunet/muzica jocului deoarece simteam ca lipseste ceva fara :D
public sealed class AudioPlayer : IDisposable
{
    private const int SampleRate = 44100;
    private const ushort AudioFormatS16 = 0x8010; 
    private const byte Channels = 1;

    private const uint MaxQueuedSfxBytes = 22050; 

    private const uint MusicQueueTargetBytes = 44100;
    private const int MusicChunkBytes = 22050;

    private const string MusicTrackName = "soundtrack";

    private readonly Sdl _sdl;
    private readonly uint _sfxDeviceId;
    private readonly uint _musicDeviceId;
    private readonly Dictionary<string, byte[]> _sounds = new();

    private byte[]? _musicBytes;
    private int _musicPos;
    private bool _musicPaused;
    private bool _disposed;

    public unsafe AudioPlayer(Sdl sdl)
    {
        _sdl = sdl;

        if (_sdl.Init(Sdl.InitAudio) < 0)
        {
            return;
        }

        AudioSpec desired = default;
        desired.Freq = SampleRate;
        desired.Format = AudioFormatS16;
        desired.Channels = Channels;
        desired.Samples = 1024;

        AudioSpec obtainedSfx;
        AudioSpec obtainedMusic;
        _sfxDeviceId   = _sdl.OpenAudioDevice((byte*)null, 0, &desired, &obtainedSfx, 0);
        _musicDeviceId = _sdl.OpenAudioDevice((byte*)null, 0, &desired, &obtainedMusic, 0);

        if (_sfxDeviceId != 0)   _sdl.PauseAudioDevice(_sfxDeviceId, 0);
        if (_musicDeviceId != 0) _sdl.PauseAudioDevice(_musicDeviceId, 0);

        var audioRoot = Path.Combine(AppContext.BaseDirectory, "assets", "audio");
        if (Directory.Exists(audioRoot))
        {
            foreach (var path in Directory.EnumerateFiles(audioRoot))
            {
                var ext = Path.GetExtension(path).ToLowerInvariant();
                if (ext != ".ogg" && ext != ".wav") continue;

                var name = Path.GetFileNameWithoutExtension(path);
                var pcm = ext == ".ogg" ? DecodeOgg(path) : DecodeWav(path);

                if (name == MusicTrackName)
                {
                    _musicBytes = pcm;
                }
                else
                {
                    _sounds[name] = pcm;
                }
            }
        }
    }

    private static byte[] DecodeOgg(string path)
    {
        using var reader = new VorbisReader(path);
        var totalSamples = (int)reader.TotalSamples * reader.Channels;
        var floatBuf = new float[totalSamples];
        var read = reader.ReadSamples(floatBuf, 0, totalSamples);

        var bytes = new byte[read * 2];
        for (int i = 0; i < read; i++)
        {
            var sample = floatBuf[i];
            if (sample > 1f) sample = 1f;
            else if (sample < -1f) sample = -1f;
            short s = (short)(sample * short.MaxValue);
            bytes[i * 2]     = (byte)(s & 0xFF);
            bytes[i * 2 + 1] = (byte)((s >> 8) & 0xFF);
        }
        return bytes;
    }
    
    private static byte[] DecodeWav(string path)
    {
        var bytes = File.ReadAllBytes(path);
        if (bytes.Length < 12
            || bytes[0] != (byte)'R' || bytes[1] != (byte)'I' || bytes[2] != (byte)'F' || bytes[3] != (byte)'F'
            || bytes[8] != (byte)'W' || bytes[9] != (byte)'A' || bytes[10] != (byte)'V' || bytes[11] != (byte)'E')
        {
            throw new InvalidOperationException($"Not a valid WAV file: {path}");
        }

        int i = 12;
        while (i + 8 <= bytes.Length)
        {
            int chunkSize = BitConverter.ToInt32(bytes, i + 4);
            bool isData = bytes[i] == (byte)'d' && bytes[i + 1] == (byte)'a'
                       && bytes[i + 2] == (byte)'t' && bytes[i + 3] == (byte)'a';
            if (isData)
            {
                var pcm = new byte[chunkSize];
                Array.Copy(bytes, i + 8, pcm, 0, chunkSize);
                return pcm;
            }
            i += 8 + chunkSize + (chunkSize % 2);
        }

        throw new InvalidOperationException($"WAV data chunk not found in {path}.");
    }

    public unsafe void Play(string name)
    {
        if (_sfxDeviceId == 0) return;
        if (!_sounds.TryGetValue(name, out var bytes)) return;
        if (_sdl.GetQueuedAudioSize(_sfxDeviceId) > MaxQueuedSfxBytes) return;

        fixed (byte* p = bytes)
        {
            _sdl.QueueAudio(_sfxDeviceId, p, (uint)bytes.Length);
        }
    }

    public void SetMusicPaused(bool paused)
    {
        if (_musicDeviceId == 0 || _musicPaused == paused) return;
        _musicPaused = paused;
        _sdl.PauseAudioDevice(_musicDeviceId, paused ? 1 : 0);
    }
    
    public unsafe void Update()
    {
        if (_musicDeviceId == 0 || _musicBytes == null || _musicPaused) return;

        while (_sdl.GetQueuedAudioSize(_musicDeviceId) < MusicQueueTargetBytes)
        {
            var remaining = _musicBytes.Length - _musicPos;
            var chunk = remaining < MusicChunkBytes ? remaining : MusicChunkBytes;

            fixed (byte* basePtr = _musicBytes)
            {
                _sdl.QueueAudio(_musicDeviceId, basePtr + _musicPos, (uint)chunk);
            }

            _musicPos += chunk;
            if (_musicPos >= _musicBytes.Length)
            {
                _musicPos = 0;
            }
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        if (_sfxDeviceId != 0)
        {
            _sdl.PauseAudioDevice(_sfxDeviceId, 1);
            _sdl.CloseAudioDevice(_sfxDeviceId);
        }
        if (_musicDeviceId != 0)
        {
            _sdl.PauseAudioDevice(_musicDeviceId, 1);
            _sdl.CloseAudioDevice(_musicDeviceId);
        }
    }
}
