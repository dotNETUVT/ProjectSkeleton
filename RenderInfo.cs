namespace TheAdventure;

public class RenderInfo
{
    public int TextureId { get; set; } = -1;
    public int SrcX, SrcY, SrcW, SrcH;
    public int DstX, DstY, DstW, DstH;
    public float Rotation { get; set; }
     public bool FlipHorizontal { get; set; } = false;
    
    public byte ColorModR { get; set; } = 255;
    public byte ColorModG { get; set; } = 255;
    public byte ColorModB { get; set; } = 255;
    public byte ColorModA { get; set; } = 255;
    
}