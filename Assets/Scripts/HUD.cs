using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public Health health;
    public Weapon weapon;
    public SafeZone zone;
    public Text text;
    public BattleManager battle;
    public GameObject restartButton;

    void Update()
    {
        if (!health || !weapon || !zone || !text) return;
        if (battle && battle.IsOver)
        {
            text.text = $"{battle.Result}\nENEMIES LEFT {battle.enemiesRemaining}";
            if (restartButton) restartButton.SetActive(true);
            return;
        }
        int en = battle ? battle.enemiesRemaining : 0;
        text.text = $"HP {Mathf.CeilToInt(health.current)}\nAMMO {weapon.ammo}/{weapon.reserve}\nZONE {Mathf.CeilToInt(zone.Radius)}\nENEMIES {en}";
    }
}
