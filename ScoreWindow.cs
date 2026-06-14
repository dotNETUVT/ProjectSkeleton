using System;
using Silk.NET.SDL;
using Silk.NET.Core.Native;

namespace TheAdventure;

// AI-generated:
public class ScoreWindow : IDisposable
{
    private readonly Sdl _sdl;
    private readonly int _currentScore;
    private readonly int _bestScore;
    private readonly bool _isVictory;

    private unsafe byte* _nativeTitle;
    private unsafe byte* _nativeMessage;
    private unsafe byte* _nativeButtonText;
    private bool _disposed = false;

    public unsafe ScoreWindow(Sdl sdl, int currentScore, int bestScore, bool isVictory)
    {
        _sdl = sdl;
        _currentScore = currentScore;
        _bestScore = bestScore;
        _isVictory = isVictory;

        string title = _isVictory ? "Congratulations!" : "Game Over!";
        string message = _isVictory 
            ? $"YOU WIN! Perfect Game!\n\nFinal Score: {currentScore}\nPersonal Best: {bestScore}"
            : $"You crashed!\n\nYour Score: {currentScore}\nPersonal Best: {bestScore}";
        string buttonText = "Press ENTER";

        _nativeTitle = (byte*)SilkMarshal.StringToPtr(title, NativeStringEncoding.UTF8);
        _nativeMessage = (byte*)SilkMarshal.StringToPtr(message, NativeStringEncoding.UTF8);
        _nativeButtonText = (byte*)SilkMarshal.StringToPtr(buttonText, NativeStringEncoding.UTF8);
    }

    public unsafe void Show()
    {
        var button = new MessageBoxButtonData
        {
            Flags = (uint)MessageBoxButtonFlags.ReturnkeyDefault,
            Buttonid = 1,
            Text = _nativeButtonText
        };

        var buttonsArray = stackalloc MessageBoxButtonData[1];
        buttonsArray[0] = button;

        var messageBoxData = new MessageBoxData
        {
            Flags = (uint)MessageBoxFlags.Information,
            Window = null,
            Title = _nativeTitle,
            Message = _nativeMessage,
            Numbuttons = 1,
            Buttons = buttonsArray,
            ColorScheme = null
        };

        int clickedButtonId = 0;
        _sdl.ShowMessageBox(ref messageBoxData, ref clickedButtonId);
    }
    public unsafe void Dispose()
    {
        if (!_disposed)
        {
            if (_nativeTitle != null) SilkMarshal.Free((IntPtr)_nativeTitle);
            if (_nativeMessage != null) SilkMarshal.Free((IntPtr)_nativeMessage);
            if (_nativeButtonText != null) SilkMarshal.Free((IntPtr)_nativeButtonText);
            _disposed = true;
        }
    }
}
// end AI-generated