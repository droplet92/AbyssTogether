using AbyssTogether.Keys;

namespace AbyssTogether.Progress
{
    public class Settings
    {
        public static Settings Instance { get; private set; }

        public static void Open(SaveService save, SettingsService service)
        {
            if (Instance != null)
                throw new System.InvalidOperationException("Settings is already open.");

            Instance = new Settings(save, service);
        }

        private readonly SaveService save;
        private readonly SettingsService service;

        private Settings(SaveService save, SettingsService service)
        {
            this.save = save;
            this.service = service;
        }

        public LanguageKey Language => (LanguageKey)save.GetInt("Language", (int)LanguageKey.English);
        public ScreenModeKey ScreenMode => (ScreenModeKey)save.GetInt("ScreenMode", (int)ScreenModeKey.FullScreenWindow);
        public ResolutionKey Resolution => (ResolutionKey)save.GetInt("ScreenResolution", (int)ResolutionKey.FullHD);
        public float MasterVolume => save.GetFloat("MasterVolume", 1f);
        public float BgmVolume => save.GetFloat("BGMVolume", 1f);
        public float SfxVolume => save.GetFloat("SFXVolume", 1f);

        // Each change saves the value and applies it to the game right away.
        public void ChangeLanguage(LanguageKey value)
        {
            save.SetInt("Language", (int)value);
            service.ApplyLanguage(value);
        }

        public void ChangeScreenMode(ScreenModeKey value)
        {
            save.SetInt("ScreenMode", (int)value);
            service.ApplyScreenMode(value);
        }

        public void ChangeResolution(ResolutionKey value)
        {
            save.SetInt("ScreenResolution", (int)value);
            service.ApplyResolution(value);
        }

        public void ChangeMasterVolume(float value)
        {
            save.SetFloat("MasterVolume", value);
            service.ApplyMasterVolume(value);
        }

        public void ChangeBgmVolume(float value)
        {
            save.SetFloat("BGMVolume", value);
            service.ApplyBgmVolume(value);
        }

        public void ChangeSfxVolume(float value)
        {
            save.SetFloat("SFXVolume", value);
            service.ApplySfxVolume(value);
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
