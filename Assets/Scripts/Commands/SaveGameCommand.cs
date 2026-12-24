public class SaveGameCommand
{
    private readonly GameSaves _saves;

    public SaveGameCommand(GameSaves saves) => _saves = saves;

    public void OnSaveData<T>(SaveDataEnums key, T value) => _saves.Save(key, value);
}
