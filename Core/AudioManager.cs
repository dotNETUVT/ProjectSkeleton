using NAudio.Wave;

namespace TheAdventure.Core;

public class AudioManager : IDisposable
{
    private WaveOutEvent? _musicOutput;
    private LoopStream? _loopStream;
    private string _currentTrack = "";
    private readonly Random _rnd = new();

    private readonly List<WaveOutEvent> _effects = new();

    public void Update(GameLogic logic)
    {
        string wantedTrack = logic.State==GameState.Title
            ? Path.Combine("Assets","Tracks","MainTitleTrack.mp3")
            : Path.Combine("Assets","Tracks","InGameTrack.mp3");

        if (_currentTrack!=wantedTrack)
            PlayLoop(wantedTrack);

        if (logic.ConsumeCatMeow())
        {
            PlayEffect(Path.Combine("Assets","Tracks","CatMeow.mp3"));

            double roll = _rnd.NextDouble();

            if (roll < 0.5) 
            {
                int r = _rnd.Next(3); // 0,1,2
                string rally = r switch
                {
                    0 => "Raly1.mp3",
                    1 => "Raly2.mp3",
                    _ => "Raly3.mp3"
                };

                PlayEffect(Path.Combine("Assets","Tracks",rally));
            }
            else if (roll > 0.9) 
            {
                int t = _rnd.Next(4); // 0..3
                string taunt = t switch
                {
                    0 => "Taunt1.mp3",
                    1 => "Taunt2.mp3",
                    2 => "Taunt3.mp3",
                    _ => "Taunt4.mp3"
                };

                PlayEffect(Path.Combine("Assets","Tracks",taunt));
            }
        }
        if (logic.ConsumeTaunt())
        {
            double roll = _rnd.NextDouble();

            if (roll < 0.3) 
            {
                int t = _rnd.Next(4); // 0..3
                string taunt = t switch
                {
                    0 => "Taunt1.mp3",
                    1 => "Taunt2.mp3",
                    2 => "Taunt3.mp3",
                    _ => "Taunt4.mp3"
                };

                PlayEffect(Path.Combine("Assets","Tracks",taunt));
            }
        }
        if (logic.ConsumeCatCry()){
            PlayEffect(Path.Combine("Assets","Tracks","CatDeathHero.mp3"));
            PlayEffect(Path.Combine("Assets","Tracks","CatCry.mp3"));
            PlayEffect(Path.Combine("Assets","Tracks","WizardLaughCatDeath.mp3"));
        }
        if (logic.ConsumeMagicHit())
            PlayEffect(Path.Combine("Assets","Tracks","MagicHit.mp3"));
        if (logic.ConsumeMagicMiss())
            PlayEffect(Path.Combine("Assets","Tracks","MagicMiss.mp3"));
        if (logic.ConsumeSlashSpell())
            PlayEffect(Path.Combine("Assets","Tracks","SlashSpell.mp3"));
        if (logic.ConsumeGameOverTaunt()){
            PlayEffect(Path.Combine("Assets","Tracks","Gameover.mp3"));
        }
        if (logic.ConsumeExplosionSpell()){
            PlayEffect(Path.Combine("Assets","Tracks","ExplosionSpell.mp3"));
        }
    }

    private void PlayLoop(string path)
    {
        StopMusic();

        var reader = new AudioFileReader(path);
        _loopStream = new LoopStream(reader);

        _musicOutput = new WaveOutEvent();
        _musicOutput.Init(_loopStream);
        _musicOutput.Play();

        _currentTrack = path;
    }

    private void PlayEffect(string path)
    {
        var reader = new AudioFileReader(path);
        var output = new WaveOutEvent();

        output.Init(reader);
        output.PlaybackStopped += (_,_) =>
        {
            output.Dispose();
            reader.Dispose();
            _effects.Remove(output);
        };

        _effects.Add(output);
        output.Play();
    }

    private void StopMusic()
    {
        _musicOutput?.Stop();
        _musicOutput?.Dispose();
        _musicOutput = null;

        _loopStream?.Dispose();
        _loopStream = null;
    }

    public void Dispose()
    {
        StopMusic();

        foreach (var effect in _effects.ToList())
        {
            effect.Stop();
            effect.Dispose();
        }

        _effects.Clear();
    }
}

public class LoopStream : WaveStream
{
    private readonly WaveStream _sourceStream;

    public LoopStream(WaveStream sourceStream)
    {
        _sourceStream = sourceStream;
    }

    public override WaveFormat WaveFormat => _sourceStream.WaveFormat;
    public override long Length => _sourceStream.Length;

    public override long Position
    {
        get => _sourceStream.Position;
        set => _sourceStream.Position = value;
    }

    public override int Read(byte[] buffer,int offset,int count)
    {
        int totalBytesRead = 0;

        while (totalBytesRead<count)
        {
            int bytesRead = _sourceStream.Read(buffer,offset+totalBytesRead,count-totalBytesRead);

            if (bytesRead==0)
            {
                _sourceStream.Position = 0;
                continue;
            }

            totalBytesRead += bytesRead;
        }

        return totalBytesRead;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _sourceStream.Dispose();

        base.Dispose(disposing);
    }
}