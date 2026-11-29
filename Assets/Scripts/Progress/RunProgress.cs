namespace AbyssTogether.Progress
{
    public class RunProgress
    {
        public static RunProgress Instance { get; private set; }

        public static void Open(SaveService save)
        {
            if (Instance != null)
                throw new System.InvalidOperationException("RunProgress is already open.");

            Instance = new RunProgress(save);
        }

        private readonly SaveService save;

        private RunProgress(SaveService save) => this.save = save;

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
}
