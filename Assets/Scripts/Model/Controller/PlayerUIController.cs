using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerUIController : MonoBehaviour
{
    [SerializeField] private VisualElement hpBar;
    [SerializeField] private VisualElement xpBar;
    [SerializeField] private Label lvlLabel;
    [SerializeField] private Label hpLabel;
    [SerializeField] private Label xpLabel;

    private void Awake()
    {
        var uiDocument = GetComponentInChildren<UIDocument>();
        uiDocument.transform.localPosition = new Vector3(0, 3.0f, 0);

        var root = uiDocument.rootVisualElement.Q<VisualElement>(className: "m-c");
        lvlLabel = root.Q<VisualElement>(className: "lvl-c").Q<Label>(name: "lvl-value");

        var broot = root.Q<VisualElement>(className: "b-c");
        hpBar = broot.Q<VisualElement>(name: "HP Bar Container").Q<VisualElement>(name: "HP Bar Element");
        hpBar.style.width = Length.Percent(100f);
        hpLabel = broot.Q<VisualElement>(name: "HP Bar Container").Q<Label>(name: "hp-value");

        xpBar = broot.Q<VisualElement>(name: "XP Bar Container").Q<VisualElement>(name: "XP Bar Element");
        xpBar.style.width = Length.Percent(0f);
        xpLabel = broot.Q<VisualElement>(name: "XP Bar Container").Q<Label>(name: "xp-value");
    }

    public async Task WaitUntilReady()
    {
        while (hpBar == null || xpBar == null || lvlLabel == null || hpLabel == null || xpLabel == null)
        {
            await Task.Yield();
        }
    }

    private void HandleOnHPUIUpdate(HPData health)
    {
        if (hpBar != null)
        {
            float percent = health.Current / health.Max;
            hpBar.style.width = Length.Percent(percent * 100f);
            if (hpLabel != null)
            {
                hpLabel.text = $"{health.Current}/{health.Max}";
            }
            else
            {
                Debug.LogWarning($"PlayerUIController: HandleOnHPUIUpdate: hpLabel is NULL!");
            }
        }
        else
        {
            Debug.LogWarning($"PlayerUIController: HandleOnHPUIUpdate: hpBar is NULL!");
        }
    }

    private void HandleOnXPUIUpdate(XPData xp)
    {
        if (xpBar != null)
        {
            float percent = xp.Current / xp.Max;
            xpBar.style.width = Length.Percent(percent * 100f);
            if (xpLabel != null)
            {
                xpLabel.text = $"{xp.Current:N0}/{xp.Max:N0}";
            }
            else
            {
                Debug.LogWarning($"PlayerUIController: HandleOnXPUIUpdate: xpLabel is NULL!");
            }
        }
        else
        {
            Debug.LogWarning($"PlayerUIController: HandleOnXPUIUpdate: xpBar is NULL!");
        }
    }

    private void HandleOnLevelUIUpdate(int level)
    {
        if (lvlLabel != null)
        {
            lvlLabel.text = $"{level}";
        }
        else
        {
            Debug.LogWarning($"PlayerUIController: HandleOnLevelUIUpdate: lvlLabel is NULL!");
        }
    }

    private void OnEnable()
    {
        GameEventsManager.OnLevelUIUpdate += HandleOnLevelUIUpdate;
        GameEventsManager.OnHPUIUpdate += HandleOnHPUIUpdate;
        GameEventsManager.OnXPUIUpdate += HandleOnXPUIUpdate;
    }

    private void OnDestroy()
    {
        GameEventsManager.OnLevelUIUpdate -= HandleOnLevelUIUpdate;
        GameEventsManager.OnHPUIUpdate -= HandleOnHPUIUpdate;
        GameEventsManager.OnXPUIUpdate -= HandleOnXPUIUpdate;
    }
}
