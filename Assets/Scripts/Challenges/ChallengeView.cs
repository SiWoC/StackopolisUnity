using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiWoC.Stackopolis.Challenges
{
    /// <summary>
    /// One challenge card / button. Wire Image, Title, and Button on the Challenge prefab.
    /// </summary>
    public class ChallengeView : MonoBehaviour
    {
        [SerializeField] Image iconImage;
        [SerializeField] TMP_Text titleText;
        [SerializeField] Button button;

        ChallengeDefinition definition;
        Action<ChallengeDefinition> onSelected;

        public void Bind(ChallengeDefinition definition, Action<ChallengeDefinition> onSelected)
        {
            this.definition = definition;
            this.onSelected = onSelected;

            if (iconImage)
                iconImage.sprite = definition.icon;
            if (titleText)
                titleText.text = definition.title;

            if (!button)
                return;

            button.onClick.RemoveListener(OnClicked);
            button.onClick.AddListener(OnClicked);
        }

        void OnDestroy()
        {
            if (button)
                button.onClick.RemoveListener(OnClicked);
        }

        void OnClicked()
        {
            if (definition)
                onSelected?.Invoke(definition);
        }
    }
}
