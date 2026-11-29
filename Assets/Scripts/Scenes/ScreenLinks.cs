using System;
using System.Linq;
using AbyssTogether.Definitions;
using AbyssTogether.Keys;
using AbyssTogether.Progress;
using AbyssTogether.View;
using UnityEngine;

namespace AbyssTogether.Scenes
{
    public static class ScreenLinks
    {
        public static void ConnectSettings(SettingsScreen screen)
        {
            screen.Opened += () => screen.Show(ReadSavedSettings());
            screen.LanguageChanged += Settings.Instance.ChangeLanguage;
            screen.ScreenModeChanged += Settings.Instance.ChangeScreenMode;
            screen.ResolutionChanged += Settings.Instance.ChangeResolution;
            screen.MasterVolumeChanged += Settings.Instance.ChangeMasterVolume;
            screen.BgmVolumeChanged += Settings.Instance.ChangeBgmVolume;
            screen.SfxVolumeChanged += Settings.Instance.ChangeSfxVolume;
        }

        public static void ConnectStatusBar(StatusBarView bar, SettingsScreen settings, DeckPanelView deck)
        {
            bar.Initialize();
            bar.SettingsRequested += () => Toggle(settings.gameObject);
            bar.DeckRequested += () => Toggle(deck.gameObject);
            bar.BackRequested += () => CloseTopPanel(deck, settings);
        }

        public static void ShowStatusBar(StatusBarView bar, Func<MemberKey, bool> isDown)
        {
            ShowItemSlots(bar, isDown);
            ShowPotionSlots(bar);
        }

        public static void GivePotion(RewardPanelView reward, StatusBarView bar)
        {
            var potion = ContentService.Instance.PickPotion();
            var slot = Party.Instance.FindEmptyPotionSlot();

            reward.ShowPotion(potion, discarded: slot == 0);
            if (slot == 0) return;

            Party.Instance.SetPotion(slot, potion.name);
            bar.Potions.First(potionSlot => potionSlot.Slot == slot).Show(potion);
        }

        public static void GiveItem(RewardPanelView reward, StatusBarView bar)
        {
            var item = ContentService.Instance.PickEquipment();
            var alreadyOwned = Party.Instance.HasItem(item.name);
            Party.Instance.AddItem(item.name);

            reward.ShowItem(item, alreadyOwned);
            bar.Items.First(itemSlot => itemSlot.ItemName == item.name).Show(item);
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

        private static SettingsScreen.Values ReadSavedSettings()
            => new SettingsScreen.Values
            {
                Language = Settings.Instance.Language,
                ScreenMode = Settings.Instance.ScreenMode,
                Resolution = Settings.Instance.Resolution,
                MasterVolume = Settings.Instance.MasterVolume,
                BgmVolume = Settings.Instance.BgmVolume,
                SfxVolume = Settings.Instance.SfxVolume,
            };

        private static void Toggle(GameObject panel) => panel.SetActive(!panel.activeSelf);

        private static void CloseTopPanel(DeckPanelView deck, SettingsScreen settings)
        {
            if (deck.gameObject.activeSelf)
                deck.Close();
            else if (settings.gameObject.activeSelf)
                settings.Cancel();
        }

        private static PotionData FindPotion(int slot)
        {
            var name = Party.Instance.GetPotion(slot);
            return name.Length == 0
                ? null
                : ContentService.Instance.FindPotion(name);
        }
    }
}
