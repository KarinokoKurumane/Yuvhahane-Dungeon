using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;
using static RegisterData;
using static RegisterData.KeysDepartment;

public class WSWindowUI: MonoBehaviour
{
    private VisualTreeAsset wsItem;
    private VisualElement window_root;
    private VisualElement lastSelected;
    private ScrollView weaponListContainer;
    private Button button_Confirm;

    private Weapon selectedWeapon = default;

    private void Awake()
    {
        window_root = GetComponent<UIDocument>().rootVisualElement;
        wsItem = PrefabDepartment.UIElements["WSItem"];

        weaponListContainer = window_root.Q<ScrollView>("weaponScrollView");
        button_Confirm = window_root.Q<Button>("button_Confirm");

        SubscribeEvents();
    }

    public VisualElement GetRoot() => window_root;

    public async Task WaitUntilReady()
    {
        while (window_root == null || wsItem == null || weaponListContainer == null || button_Confirm == null)
        {
            await Task.Yield();
        }
    }

    public void LoadWeaponsList(int characterKey, int weapon = 0)
    {
        int _weaponKey = 0;
        foreach (var weaponKey in CharacterDepartment.GetUnlockedCharacterWeapons(characterKey))
        {
            var wsItem_root = wsItem.CloneTree();

            wsItem_root.Q<Label>("WeaponName").text = WeaponDepartment.ToDisplayInfos[weaponKey].Name;

            Image wsItem_Image = wsItem_root.Q<Image>("WeaponImage");
            wsItem_Image.style.backgroundImage = ArtDepartment.RegistredTextures[(WeaponKeys)weaponKey];

            wsItem_Image.RegisterCallback<ClickEvent>(evt =>
            {
                GameEventsManager.TriggerOnButtonClicked();
                SelectionSet(wsItem_Image);
                LoadWeaponData(WeaponDepartment.GetWeapon(weaponKey));
            });

            weaponListContainer.Add(wsItem_root);

            if (_weaponKey == 0)
            {
                _weaponKey = weapon;
            }

            if (weapon == weaponKey)
            {
                SelectionSet(wsItem_Image);
            }
        }
        LoadWeaponData(WeaponDepartment.GetWeapon((weapon != 0) ? weapon : _weaponKey));
    }

    private void SelectionSet(VisualElement element)
    {
        if (lastSelected == null)
        {
            lastSelected = element;
            element.AddToClassList("selected");
        }
        else
        {
            lastSelected.RemoveFromClassList("selected");
            element.AddToClassList("selected");
            lastSelected = element;
        }
    }

    private void LoadWeaponData(Weapon weapon)
    {
        window_root.Q<Image>("image_Weapon").style.backgroundImage = ArtDepartment.RegistredTextures[(WeaponKeys)weapon.Key];
        window_root.Q<Label>("label_WeaponName").text = WeaponDepartment.ToDisplayInfos[weapon.Key].Name;
        window_root.Q<Label>("label_WeaponDesc").text = WeaponDepartment.ToDisplayInfos[weapon.Key].Description;

        foreach (Attribute attribute in weapon.Attributes.GetAllAttributes())
        {
            var key = attribute.Key - 100000;
            if (window_root.Q<VisualElement>(name: $"wa-{key}") != null)
            {
                window_root.Q<Label>($"wa-{key}-tv").text = AttributeDepartment.ToDisplayInfos[attribute.Key].Name;
                window_root.Q<Label>($"wa-{key}-iv").text = attribute.GetValues().ToString();
            }
            else
            {
                DebugManager.LogAttributeCheck(this, attribute, weapon);
            }
        }
        selectedWeapon = weapon;
    }

    private void HandleOnConfirmClicked()
    {
        if (selectedWeapon != null)
        {
            GameEventsManager.TriggerOnButtonClicked();
            GameEventsManager.TriggerOnWeaponConfirmed(selectedWeapon);// reakcja na wybranie broni i jej zatwierdzenie, przycisk Confirm
            window_root.RemoveFromHierarchy();
            Destroy(gameObject);
        }
        else
        {
            Debug.LogWarning($"No weapon selected");
        }
    }

    private void SubscribeEvents()
    {
        button_Confirm.clicked += HandleOnConfirmClicked;
    }

    private void UnsubscribeEvents()
    {
        button_Confirm.clicked -= HandleOnConfirmClicked;
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }
}