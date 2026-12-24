public class LoadGameDataCommand
{
    private readonly GameSaves _saves;

    public LoadGameDataCommand(GameSaves saves) => _saves = saves;

    public T OnLoadGameData<T>(SaveDataEnums key) => _saves.Load<T>(key);

    public bool CheckIfKeyInitialized(SaveDataEnums key) => _saves.Contains(key);
}
