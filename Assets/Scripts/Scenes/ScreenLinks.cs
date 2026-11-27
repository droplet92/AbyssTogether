using System;
using System.Linq;
using AbyssTogether.Definitions;
using AbyssTogether.Keys;
using AbyssTogether.Progress;
using AbyssTogether.View;

namespace AbyssTogether.Scenes
{
    public static class ScreenLinks
    {
        public static void ConnectSettings(SettingsScreen screen)
        {
            screen.Opened += () => screen.Show(new SettingsScreen.Values
            {
                Language = Settings.Instance.Language,
                ScreenMode = Settings.Instance.ScreenMode,
                Resolution = Settings.Instance.Resolution,
                MasterVolume = Settings.Instance.MasterVolume,
                BgmVolume = Settings.Instance.BgmVolume,
                SfxVolume = Settings.Instance.SfxVolume,
            });
            screen.LanguageChanged += value => Settings.Instance.Language = value;
            screen.ScreenModeChanged += value => Settings.Instance.ScreenMode = value;
            screen.ResolutionChanged += value => Settings.Instance.Resolution = value;
            screen.MasterVolumeChanged += value => Settings.Instance.MasterVolume = value;
            screen.BgmVolumeChanged += value => Settings.Instance.BgmVolume = value;
            screen.SfxVolumeChanged += value => Settings.Instance.SfxVolume = value;
        }

        public static void ConnectStatusBar(StatusBarView bar, SettingsScreen settings, DeckPanelView deck)
        {
            bar.Initialize();
            bar.SettingsRequested += () => settings.gameObject.SetActive(!settings.gameObject.activeSelf);
            bar.DeckRequested += () => deck.gameObject.SetActive(!deck.gameObject.activeSelf);
            bar.BackRequested += () =>
            {
                if (deck.gameObject.activeSelf)
                    deck.Close();
                else if (settings.gameObject.activeSelf)
                    settings.Cancel();
            };
        }

        public static void ShowStatusBar(StatusBarView bar, Func<MemberKey, bool> isDown)
        {
            ShowItemSlots(bar, isDown);
            ShowPotionSlots(bar);
        }

        private static void ShowItemSlots(StatusBarView bar, Func<MemberKey, bool> isDown)
        {
            var playerCharacter = Party.Instance.PlayerCharacter;
            foreach (var slot in bar.Items)
            {
                var item = ContentService.Instance.FindEquipment(slot.ItemName);
                var owner = item.owner;
                var wasOwnerDown = Party.Instance.GetHealth(owner) <= 0;
                Func<bool> isOwnerDown = isDown != null ? () => isDown(owner) : () => wasOwnerDown;

                slot.Initialize(slot.name == $"ItemSlot{playerCharacter}", isOwnerDown);
                if (Party.Instance.HasItem(slot.ItemName))
                    slot.Show(item);
            }
        }

        private static void ShowPotionSlots(StatusBarView bar)
        {
            foreach (var slot in bar.Potions)
            {
                slot.Initialize();
                slot.Show(FindPotion(slot.Slot));
                slot.Used += used => Party.Instance.SetPotion(used, null);
            }
        }

        public static void GivePotion(RewardPanelView reward, StatusBarView bar)
        {
            var potion = ContentService.Instance.PickPotion();
            var slot = Party.Instance.AddPotion(potion.name);

            reward.ShowPotion(potion, discarded: slot == 0);
            if (slot != 0)
                bar.Potions.First(p => p.Slot == slot).Show(potion);
        }

        public static void GiveItem(RewardPanelView reward, StatusBarView bar)
        {
            var item = ContentService.Instance.PickEquipment();
            var alreadyOwned = Party.Instance.AddItem(item.name);

            reward.ShowItem(item, alreadyOwned);
            bar.Items.First(slot => slot.ItemName == item.name).Show(item);
        }

        private static PotionData FindPotion(int slot)
        {
            var name = Party.Instance.GetPotion(slot);
            return name.Length == 0 ? null : ContentService.Instance.FindPotion(name);
        }
    }
}
