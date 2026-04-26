using UnityEngine;
using UnityEngine.UIElements;


public class GameUIHandler : MonoBehaviour
{
    public GameObject Player;
    public UIDocument UIDoc;

    // private Label m_HealthLabel;

    private VisualElement m_HealthBarMask;
    private void Start()
    {
        // m_HealthLabel = UIDoc.rootVisualElement.Q<Label>("HealthLabel");
        m_HealthBarMask = UIDoc.rootVisualElement.Q<VisualElement>("HealthBarMask");

        HealthChanged();
    }


    public void HealthChanged()
    {
        float healthRatio = (float)Player.GetComponent<FPController>().CurrentHealth / Player.GetComponent<FPController>().MaxHealth;
        
        m_HealthBarMask.style.width = Length.Percent(healthRatio * 100f);
        // m_HealthLabel.text = $"{Player.GetComponent<FPController>().CurrentHealth}/{Player.GetComponent<FPController>().MaxHealth}";
    }
}
