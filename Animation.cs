using System;
using System.Collections.Generic;

namespace TheAdventure;

public class Animation
{
    public List<int> FrameTextureIds { get; set; } = new List<int>();
    public float FrameDuration { get; set; } = 0.2f;
    public bool Looping { get; set; } = true;
    
    private int _currentFrame = 0;
    private float _timeAccumulator = 0f;
    
    public int GetCurrentFrame()
    {
        if (FrameTextureIds.Count == 0)
            return -1;  
        
        return FrameTextureIds[_currentFrame];
    }
    
    public void Update(float dt)
    {
        if (FrameTextureIds.Count == 0) return;
        
        _timeAccumulator += dt;
        if (_timeAccumulator >= FrameDuration)
        {
            _timeAccumulator -= FrameDuration;
            _currentFrame++;
            
            if (_currentFrame >= FrameTextureIds.Count)
            {
                if (Looping)
                    _currentFrame = 0;
                else
                    _currentFrame = FrameTextureIds.Count - 1;
            }
        }
    }
    
    public void Reset()
    {
        _currentFrame = 0;
        _timeAccumulator = 0f;
    }
}

public enum ZombieDirection
{
    Down, 
    Right,  
    Up,     
    Left    
}