using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiWoC.Stackopolis.Rewards
{
    /// <summary>
    /// View for one badge card. Wire Image / Title / Text / overlays on the Badge prefab.
    /// </summary>
    public class BadgeView : MonoBehaviour
    {
        [SerializeField] Image iconImage;
        [SerializeField] GameObject imageLockedOverlay;
        [SerializeField] GameObject newDecoration;
        [SerializeField] TMP_Text titleText;
        [SerializeField] GameObject textLockedOverlay;
        [SerializeField] TMP_Text descriptionText;

        bool hideDescription = true;
        bool earned = false;

        public void Bind(BadgeDefinition definition, bool earned, bool isNew)
        {
            iconImage.sprite = definition.icon;
            titleText.text = definition.title;
            descriptionText.text = definition.description;

            imageLockedOverlay.SetActive(!earned);
            titleText.gameObject.SetActive(true);
            textLockedOverlay.SetActive(false);
            descriptionText.gameObject.SetActive(false);
            newDecoration.SetActive(earned && isNew);
            this.earned = earned;
            this.hideDescription = definition.hideDescription;
        }

        public void OnTextSwap()
        {
            if (titleText.gameObject.activeSelf)
            {
                titleText.gameObject.SetActive(false);
                if (earned || !hideDescription)
                {
                    descriptionText.gameObject.SetActive(true);
                }
                else
                {
                    textLockedOverlay.SetActive(true);
                }
            }
            else
            {
                titleText.gameObject.SetActive(true);
                textLockedOverlay.SetActive(false);
                descriptionText.gameObject.SetActive(false);
            }
        }
        
    }
}
