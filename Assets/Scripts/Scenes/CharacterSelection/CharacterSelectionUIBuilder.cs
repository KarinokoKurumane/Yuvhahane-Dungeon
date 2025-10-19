using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static RegisterData;
using static RegisterData.KeysDepartment;

public static class CharacterSelectionUIBuilder
{
    public const string SELECTED_CLASS = "selected";

    public static event Action<VisualElement, Character> OnCharacterCardClicked;

    private static VisualTreeAsset characterCardUIPrefab = PrefabDepartment.UIElements["CSBasic"];
    private static GameObject weaponSelectionWindowPrefab = PrefabDepartment.Prefabs["WSWindow"];

    private static VisualElement activeCharacterCard;

    public static void CreateCharacterCard(VisualElement parent, Character card)
    {
        var characterCard = characterCardUIPrefab.CloneTree();
        activeCharacterCard = characterCard;

        characterCard.Q<Image>("image_CharacterImage").style.backgroundImage = card.UIImage;
        characterCard.Q<Label>("label_CharacterName").text = CharacterDepartment.ToDisplayInfos[card.Key].Name;

        foreach (Potential potential in card.Potentials.GetAllPotentials())
        {
            var key = potential.Key;
            characterCard.Q<Label>($"p-{key}-tv").text = PotentialsDepartment.ToDisplayFactorInfos[key].Name;
            characterCard.Q<Label>($"p-{key}-iv").text = potential.Intensity.ToString();
            characterCard.Q<Label>($"p-{key}-fv").text = potential.Factor.ToString();
        }

        foreach (Attribute attributeData in card.Attributes.GetAllAttributes())
        {
            var key = attributeData.Key - 100000;
            characterCard.Q<Label>($"a-{key}-tv").text = AttributeDepartment.ToDisplayInfos[attributeData.Key].Name;
            characterCard.Q<Label>($"a-{key}-iv").text = attributeData.GetValues().ToString();
        }

        Weapon defaultWeapon = WeaponDepartment.Weapons[CharacterDepartment.GetUnlockedCharacterWeapons(card.Key).First()];
        SetWeaponData(defaultWeapon);

        // Reakcja na klikniêcie karty pistaci (karty g³ównej z obrazkiem postaci)
        characterCard.RegisterCallback<ClickEvent>(_event =>
        {
            GameEventsManager.TriggerOnButtonClicked();

            SelectedCharacterUpdate(parent, characterCard);
            OnCharacterCardClicked?.Invoke(characterCard, card);
        });

        // Reakcja na nacisniêcie broni
        activeCharacterCard.Q<Image>("image_WeaponImageBig").RegisterCallback<ClickEvent>(_event =>
        {
            GameEventsManager.TriggerOnButtonClicked();

            var weaponWindowInstance = GameObject.Instantiate(weaponSelectionWindowPrefab);
            var weaponWindowScript = weaponWindowInstance.GetComponent<WSWindowUI>();
            weaponWindowScript.LoadWeaponsList(card.Key, ((Weapon)activeCharacterCard.userData).Key);
        });

        parent.Add(characterCard);
    }

    public static void SetWeaponData(Weapon weapon)
    {
        activeCharacterCard.userData = weapon;
        var weaponArt = ArtDepartment.RegistredTextures[(WeaponKeys)weapon.Key];
        activeCharacterCard.Q<Image>("image_WeaponImageSmall").style.backgroundImage = weaponArt;
        activeCharacterCard.Q<Image>("image_WeaponImageBig").style.backgroundImage = weaponArt;
        activeCharacterCard.Q<Label>("label_WeaponName").text = WeaponDepartment.ToDisplayInfos[weapon.Key].Name;

        foreach (Attribute attribute in weapon.Attributes.GetAllAttributes())
        {
            var key = attribute.Key - 100000;
            activeCharacterCard.Q<Label>($"wa-{key}-tv").text = AttributeDepartment.ToDisplayInfos[attribute.Key].Name;
            activeCharacterCard.Q<Label>($"wa-{key}-iv").text = attribute.GetValues().ToString();
        }
        // reakcja na wybranie bronie (pozwala to traktowaæ domyœl¹ broñ jako wybran¹, gracz nie musi dodatkowo klikaæ
        // w broñ, aby wyœwietliæ okno wyboru broni, by w nim wybraæ broñ domyœln¹)
        GameEventsManager.TriggerOnWeaponSelected(weapon);
    }

    public static void SelectedCharacterUpdate(VisualElement characterContainer, VisualElement activeCharacter)
    {
        Debug.Assert(characterContainer != null);
        foreach (var character in characterContainer.Children())
        {
            character.RemoveFromClassList(SELECTED_CLASS);
            SetDisplayStyle(character.Q<VisualElement>(className: "cd-sup"), DisplayStyle.None);
            SetDisplayStyle(character.Q<VisualElement>(className: "cd-weap"), DisplayStyle.None);
            SetDisplayStyle(character.Q<VisualElement>("image_WeaponImageSmall"), DisplayStyle.Flex);
        }
        activeCharacter.AddToClassList(SELECTED_CLASS);
        activeCharacterCard = activeCharacter;
        SetDisplayStyle(activeCharacter.Q<VisualElement>(className: "cd-sup"), DisplayStyle.Flex);
        SetDisplayStyle(activeCharacter.Q<VisualElement>(className: "cd-weap"), DisplayStyle.Flex);
        SetDisplayStyle(activeCharacter.Q<VisualElement>("image_WeaponImageSmall"), DisplayStyle.None);
    }

    public static void DisplayCharactersCards(VisualElement characterContainer)
    {
        characterContainer.Clear();

        foreach (var character in CharacterDepartment.GetUnlockedCharacters())
        {
            CreateCharacterCard(characterContainer, character);
        }
    }

    public static void SetDisplayStyle(VisualElement element, DisplayStyle style)
    {
        if (style == DisplayStyle.Flex)
        {
            element.AddToClassList("visible");
            element.style.display = DisplayStyle.Flex;
        }
        else
        {
            element.RemoveFromClassList("visible");
            element.style.display = DisplayStyle.None;
        }

    }
}
