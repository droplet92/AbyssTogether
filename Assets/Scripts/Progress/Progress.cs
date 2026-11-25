public class Progress
{
    public static Progress Instance { get; private set; }

    public static void Open(SaveService save)
    {
        if (Instance != null) throw new System.InvalidOperationException("Progress is already open.");
        Instance = new Progress(save);
    }

    private readonly SaveService save;

    private Progress(SaveService save)
    {
        this.save = save;
    }

    public int Level
    {
        get => save.GetInt("level");
        set => save.SetInt("level", value);
    }

    public string StartTime
    {
        get => save.GetString("StartTime");
        set => save.SetString("StartTime", value);
    }

    public void StartNew()
    {
        Level = 1;
        StartTime = null;
    }
}
