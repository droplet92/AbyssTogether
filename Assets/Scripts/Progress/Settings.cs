using AbyssTogether.Keys;

namespace AbyssTogether.Progress
{
    public class Settings
    {
        public static Settings Instance { get; private set; }

        public static void Open(SaveService save, SettingsService service)
        {
            if (Instance != null) throw new System.InvalidOperationException("Settings is already open.");
            Instance = new Settings(save, service);
        }

        private readonly SaveService save;
        private readonly SettingsService service;

        private Settings(SaveService save, SettingsService service)
        {
            this.save = save;
            this.service = service;
        }

        public LanguageKey Language
        {
            get => (LanguageKey)save.GetInt("Language", (int)LanguageKey.English);
            set { save.SetInt("Language", (int)value); service.ApplyLanguage(value); }
        }
        public ScreenModeKey ScreenMode
        {
            get => (ScreenModeKey)save.GetInt("ScreenMode", (int)ScreenModeKey.FullScreenWindow);
            set { save.SetInt("ScreenMode", (int)value); service.ApplyScreenMode(value); }
        }
        public ResolutionKey Resolution
        {
            get => (ResolutionKey)save.GetInt("ScreenResolution", (int)ResolutionKey.FullHD);
            set { save.SetInt("ScreenResolution", (int)value); service.ApplyResolution(value); }
        }
        public float MasterVolume
        {
            get => save.GetFloat("MasterVolume", 1f);
            set { save.SetFloat("MasterVolume", value); service.ApplyMasterVolume(value); }
        }
        public float BgmVolume
        {
            get => save.GetFloat("BGMVolume", 1f);
            set { save.SetFloat("BGMVolume", value); service.ApplyBgmVolume(value); }
        }
        public float SfxVolume
        {
            get => save.GetFloat("SFXVolume", 1f);
            set { save.SetFloat("SFXVolume", value); service.ApplySfxVolume(value); }
        }

        public void ApplyAll()
        {
            service.ApplyLanguage(Language);
            service.ApplyScreenMode(ScreenMode);
            service.ApplyResolution(Resolution);
            service.ApplyMasterVolume(MasterVolume);
            service.ApplyBgmVolume(BgmVolume);
            service.ApplySfxVolume(SfxVolume);
        }
    }
}
