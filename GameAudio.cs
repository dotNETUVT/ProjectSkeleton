using NAudio.Wave;

namespace TheAdventure;

public sealed class GameAudio : IDisposable
{
    private readonly AudioLoop? _backgroundMusic;
    private readonly SoundEffectPool? _shotSounds;
    private readonly SoundEffectPool? _chickenKillSounds;

    public GameAudio(string audioFolder)
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        _backgroundMusic = AudioLoop.TryCreate(FindAudioFile(audioFolder, "background"));
        _shotSounds = SoundEffectPool.TryCreate(FindAudioFile(audioFolder, "shot"), 5);
        _chickenKillSounds = SoundEffectPool.TryCreate(FindAudioFile(audioFolder, "chicken-kill"), 3);
    }

    public void StartBackgroundMusic()
    {
        _backgroundMusic?.Play();
    }

    public void PlayShot()
    {
        _shotSounds?.Play();
    }

    public void PlayChickenKill()
    {
        _chickenKillSounds?.Play();
    }

    public void Dispose()
    {
        _backgroundMusic?.Dispose();
        _shotSounds?.Dispose();
        _chickenKillSounds?.Dispose();
    }

    private static string? FindAudioFile(string folder, string fileNameWithoutExtension)
    {
        foreach (var extension in new[] { ".mp3", ".wav" })
        {
            var path = Path.Combine(folder, fileNameWithoutExtension + extension);
            if (File.Exists(path))
            {
                return path;
            }
        }

        return null;
    }
}

internal sealed class AudioLoop : IDisposable
{
    private readonly AudioFileReader _reader;
    private readonly WaveOutEvent _output;

    private AudioLoop(AudioFileReader reader, WaveOutEvent output)
    {
        _reader = reader;
        _output = output;
    }

    public static AudioLoop? TryCreate(string? path)
    {
        if (path is null)
        {
            return null;
        }

        try
        {
            var reader = new AudioFileReader(path);
            var output = new WaveOutEvent();
            output.Init(new LoopingSampleProvider(reader));
            return new AudioLoop(reader, output);
        }
        catch (Exception)
        {
            return null;
        }
    }

    public void Play()
    {
        _reader.Position = 0;
        _output.Play();
    }

    public void Dispose()
    {
        _output.Dispose();
        _reader.Dispose();
    }
}

internal sealed class SoundEffectPool : IDisposable
{
    private readonly SoundEffect[] _sounds;
    private int _nextSound;

    private SoundEffectPool(SoundEffect[] sounds)
    {
        _sounds = sounds;
    }

    public static SoundEffectPool? TryCreate(string? path, int poolSize)
    {
        if (path is null)
        {
            return null;
        }

        var sounds = new List<SoundEffect>();
        for (var i = 0; i < poolSize; i++)
        {
            var sound = SoundEffect.TryCreate(path);
            if (sound is not null)
            {
                sounds.Add(sound);
            }
        }

        return sounds.Count == 0 ? null : new SoundEffectPool(sounds.ToArray());
    }

    public void Play()
    {
        if (_sounds.Length == 0)
        {
            return;
        }

        _sounds[_nextSound].Play();
        _nextSound = (_nextSound + 1) % _sounds.Length;
    }

    public void Dispose()
    {
        foreach (var sound in _sounds)
        {
            sound.Dispose();
        }
    }
}

internal sealed class SoundEffect : IDisposable
{
    private readonly AudioFileReader _reader;
    private readonly WaveOutEvent _output;

    private SoundEffect(AudioFileReader reader, WaveOutEvent output)
    {
        _reader = reader;
        _output = output;
    }

    public static SoundEffect? TryCreate(string path)
    {
        try
        {
            var reader = new AudioFileReader(path);
            var output = new WaveOutEvent();
            output.Init(reader);
            return new SoundEffect(reader, output);
        }
        catch (Exception)
        {
            return null;
        }
    }

    public void Play()
    {
        _output.Stop();
        _reader.Position = 0;
        _output.Play();
    }

    public void Dispose()
    {
        _output.Dispose();
        _reader.Dispose();
    }
}

internal sealed class LoopingSampleProvider : ISampleProvider
{
    private readonly AudioFileReader _source;

    public LoopingSampleProvider(AudioFileReader source)
    {
        _source = source;
    }

    public WaveFormat WaveFormat => _source.WaveFormat;

    public int Read(float[] buffer, int offset, int count)
    {
        if (_source.Length == 0)
        {
            return 0;
        }

        var totalRead = 0;
        while (totalRead < count)
        {
            var read = _source.Read(buffer, offset + totalRead, count - totalRead);
            if (read == 0)
            {
                _source.Position = 0;
                continue;
            }

            totalRead += read;
        }

        return totalRead;
    }
}
