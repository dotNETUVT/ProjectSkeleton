namespace TheAdventure;

public interface IGameEntity
{
    float X{get;}
    float Y{get; }
    float Width {get;}
    float Height{get;}
    bool IsActive{get;}
    void Update(float deltaSeconds);
    void Deactivate();
}