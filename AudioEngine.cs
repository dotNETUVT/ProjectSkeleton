using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using NAudio.Wave;

namespace NeonRider;

// This file is AI generated
public class AudioEngine : IDisposable
{
    private WaveOutEvent? _musicOutput;
    private AudioFileReader? _musicReader;

    private bool _isMusicPlaying = false;
    private List<WaveOutEvent> _activeSounds = new List<WaveOutEvent>();

    // Without the lock the game would sometimes crash if ESC was pressed while hitting a tree
    private readonly object _soundLock = new object();

    public void PlayMusic(string filePath)
    {
        if (!OperatingSystem.IsWindows()) return;

        if (!File.Exists(filePath)) return;

        StopMusic();

        _musicReader = new AudioFileReader(filePath);
        _musicOutput = new WaveOutEvent();
        _musicOutput.Init(_musicReader);

        _isMusicPlaying = true;
        _musicOutput.Play();

        _musicOutput.PlaybackStopped += (sender, args) =>
        {
            if (_isMusicPlaying && _musicReader != null && _musicOutput != null)
            {
                _musicReader.Position = 0;
                _musicOutput?.Play();
            }
        };
    }

    public void PlaySound(string filePath)
    {
        if (!OperatingSystem.IsWindows()) return;

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"WARNING: Could not find audio file {filePath}");
            return;
        }

        var reader = new AudioFileReader(filePath);
        var output = new WaveOutEvent();

        output.Init(reader);
        output.Play();

        lock (_soundLock)
        {
            _activeSounds.Add(output);
        }

        output.PlaybackStopped += (sender, args) =>
        {
            output.Dispose();
            reader.Dispose();

            lock (_soundLock)
            {
                _activeSounds.Remove(output);
            }
        };
    }

    public void StopMusic()
    {
        _isMusicPlaying = false;

        _musicOutput?.Stop();
        _musicOutput?.Dispose();
        _musicReader?.Dispose();

        _musicOutput = null;
        _musicReader = null;
    }

    public void Dispose()
    {
        StopMusic();

        WaveOutEvent[] soundsToStop;
        lock (_soundLock)
        {
            soundsToStop = _activeSounds.ToArray();
            _activeSounds.Clear();
        }

        foreach (var sound in soundsToStop)
        {
            sound.Stop();
        }
    }
}