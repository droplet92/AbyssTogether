using System;
using System.Collections.Generic;
using AbyssTogether.Keys;
using AbyssTogether.Progress;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssTogether.Scenes
{
    public class CharacterSelectScene : MonoBehaviour
    {
        [SerializeField] private List<Button> buttons;

        void Awake() => ConnectButtons();

        private void ConnectButtons()
        {
            Debug.Assert(buttons.Count == 4, "SerializeField size changed: Buttons");

            for (var i = 0; i < buttons.Count; ++i)
            {
                var playerCharacter = i + 1;
                buttons[i].onClick.AddListener(() => ChooseCharacter(playerCharacter));
            }
        }

        private void ChooseCharacter(int playerCharacter)
        {
            Party.Instance.PlayerCharacter = playerCharacter;
            RunProgress.Instance.StartTime = DateTime.UtcNow.Ticks.ToString();
            SceneService.Instance.Load(SceneKey.Level);
        }
    }
}
