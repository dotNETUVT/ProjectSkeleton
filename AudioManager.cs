using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using NAudio.Wave;

namespace NutriQuest;

public static class AudioManager
{
    // AI-generated
    public static float BgmVolume = 0.3f; 
    public static float SfxVolume = 0.5f; 

    private static WaveOutEvent? _bgmPlayer;
    private static AudioFileReader? _bgmReader;

    private static Dictionary<string, DateTime> _lastSfxTimes = new Dictionary<string, DateTime>();

    public static void PlayBgm(string path)
    {
        try
        {
            if (_bgmPlayer != null) return; 
            
            _bgmReader = new AudioFileReader(path);
            
            _bgmReader.Volume = BgmVolume; 

            _bgmPlayer = new WaveOutEvent();
            _bgmPlayer.Init(_bgmReader);
            _bgmPlayer.PlaybackStopped += (s, e) => 
            {
                if (_bgmReader != null)
                {
                    _bgmReader.Position = 0;
                    _bgmPlayer.Play();
                }
            };
            _bgmPlayer.Play();
        }
        catch (Exception ex) { Console.WriteLine($"Audio Error: {ex.Message}"); }
    }

    public static void SetBgmVolume(float volume)
    {
        BgmVolume = volume;
        if (_bgmReader != null)
        {
            _bgmReader.Volume = BgmVolume; 
        }
    }

    public static void PlaySfx(string path)
    {
        if (_lastSfxTimes.ContainsKey(path) && (DateTime.Now - _lastSfxTimes[path]).TotalMilliseconds < 50)
        {
            return;
        }
        
        _lastSfxTimes[path] = DateTime.Now;

        Task.Run(() => 
        {
            try
            {
                var reader = new AudioFileReader(path);
                reader.Volume = SfxVolume; 
                
                var output = new WaveOutEvent();
                output.Init(reader);
                
                output.PlaybackStopped += (s, e) => 
                {
                    output.Dispose();
                    reader.Dispose();
                };
                
                output.Play();
            }
            catch 
            {}
        });
    }

    public static void StopAll()
    {
        _bgmPlayer?.Stop();
        _bgmPlayer?.Dispose();
        _bgmReader?.Dispose();
        _bgmPlayer = null;
    }
    // end AI-generated
}