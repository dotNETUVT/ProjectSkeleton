using System.Drawing;
using System.Collections.Generic;

namespace TheAdventure;

public class UIPlayerStats
{
    private UIText _hpText;
    private UIText _speedText;
    private UIText _attackSpeedText;
    private UIText _pickupRangeText;
    private UIText _damageBonusText;
    private UIText _multiShotText;
    private UIText _spreadAngleText;
    private UIText _regenText;
    private UIText _autoAimText;
    private UIText _piercingText;
    private UIText _chainLightningText;
    
    public UIPlayerStats()
    {
        int startX = 20;
        int startY = 800;
        int lineHeight = 24;
        int fontSize = 16;
        Color textColor = Color.Yellow;  
        
        _hpText = new UIText("", startX, startY, fontSize, textColor);
        _speedText = new UIText("", startX, startY + lineHeight, fontSize, textColor);
        _attackSpeedText = new UIText("", startX, startY + lineHeight * 2, fontSize, textColor);
        _pickupRangeText = new UIText("", startX, startY + lineHeight * 3, fontSize, textColor);
        _damageBonusText = new UIText("", startX, startY + lineHeight * 4, fontSize, textColor);
        _multiShotText = new UIText("", startX, startY + lineHeight * 5, fontSize, textColor);
        _spreadAngleText = new UIText("", startX, startY + lineHeight * 6, fontSize, textColor);
        _regenText = new UIText("", startX, startY + lineHeight * 7, fontSize, textColor);
        _autoAimText = new UIText("", startX, startY + lineHeight * 8, fontSize, textColor);
        _piercingText = new UIText("", startX, startY + lineHeight * 9, fontSize, textColor);
        _chainLightningText = new UIText("", startX, startY + lineHeight * 10, fontSize, textColor);
    }
    
    public void Update(Player player)
    {
        _hpText.UpdateText($"HP: {player.Health}/{player.MaxHealth}");
        _speedText.UpdateText($"Speed: {player.SpeedBonus:F2}x ({player.CurrentSpeed:F0})");
        _attackSpeedText.UpdateText($"Attack Speed: {player.AttackSpeedBonus:F2}x ({1f/player.CurrentAttackDelay:F1}/s)");
        _pickupRangeText.UpdateText($"Pickup Range: {player.PickupRangeBonus:F2}x ({player.CurrentPickupRange}px)");
        _damageBonusText.UpdateText($"Damage: {player.DamageBonus:F2}x");
        _multiShotText.UpdateText($"Multi-shot: +{player.MultiShotCount - 1}");
        _spreadAngleText.UpdateText($"Spread: {player.SpreadAngle * 180f / (float)System.Math.PI:F0}°");
        _regenText.UpdateText($"Regen: {player.RegenPerSecond:F1}/s");
        _autoAimText.UpdateText($"Auto-Aim: {(player.AutoAimEnabled ? "ON" : "OFF")}");
        _piercingText.UpdateText($"Piercing: {(player.PiercingEnabled ? "ON" : "OFF")}");
        _chainLightningText.UpdateText($"Chain Lightning: {(player.ChainLightningEnabled ? "ON" : "OFF")}");
    }
    
    public IEnumerable<UIText> GetUITexts()
    {
        yield return _hpText;
        yield return _speedText;
        yield return _attackSpeedText;
        yield return _pickupRangeText;
        yield return _damageBonusText;
        yield return _multiShotText;
        yield return _spreadAngleText;
        yield return _regenText;
        yield return _autoAimText;
        yield return _piercingText;
        yield return _chainLightningText;
    }
}