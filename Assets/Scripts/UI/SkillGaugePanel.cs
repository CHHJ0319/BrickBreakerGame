using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class SkillGaugePanel : MonoBehaviour
    {
        [SerializeField] private Slider skillGaugeSlider;

        public void UpdateGauge(float value)
        {
            skillGaugeSlider.value = value;
        }
    }
}