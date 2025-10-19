#if UNITY_EDITOR
using UnityEditor;

[CustomEditor(typeof(PlayerController))]
public class PlayerControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        PlayerController controller = (PlayerController)target;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("=== Player Debug Info ===", EditorStyles.boldLabel);

        EditorGUILayout.LabelField("Level", controller.Level.ToString());
        EditorGUILayout.LabelField("Battle Rank", controller.BattleRank.ToString("F2"));

        DrawXP(controller);
        DrawHP(controller);

        EditorGUILayout.LabelField("Move Speed", controller.GetType().GetField("moveSpeed", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(controller)?.ToString());
        EditorGUILayout.LabelField("Attack Speed", controller.GetType().GetField("attackSpeed", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(controller)?.ToString());
        EditorGUILayout.LabelField("Attack Progress", controller.GetType().GetField("attackProgress", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(controller)?.ToString());

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("=== Potentials ===", EditorStyles.boldLabel);
        var characterField = controller.GetType().GetField("_characterData", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var characterData = characterField?.GetValue(controller) as Character;

        if (characterData != null)
        {
            foreach (Potential potential in characterData.Potentials.GetAllPotentials())
            {
                string factorName = ((RegisterData.KeysDepartment.FactorKeys)potential.Key).ToString();
                int factorValue = potential.Factor;
                int coeffValue = potential.Intensity;
                EditorGUILayout.LabelField($"{factorName}: Factor = {factorValue}, Intensity = {coeffValue}");
            }
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("=== Attributes ===", EditorStyles.boldLabel);
        var attributesField = controller.GetType().GetField("_attributes", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var attributes = attributesField?.GetValue(controller) as Attributes;

        if (attributes != null)
        {
            foreach (Attribute kvp in attributes.GetAllAttributes())
            {
                string attrName = ((RegisterData.KeysDepartment.AttributeKeys)kvp.Key).ToString();
                float value = kvp.GetValues();
                EditorGUILayout.LabelField($"{attrName}: {value:F2}");
            }
        }
        else
        {
            EditorGUILayout.HelpBox("Attributes not initialized.", MessageType.Warning);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("=== Weapon Info ===", EditorStyles.boldLabel);
        var weaponField = controller.GetType().GetField("_weaponData", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var weapon = weaponField?.GetValue(controller) as Weapon;

        if (weapon != null)
        {
            EditorGUILayout.LabelField("Weapon PotentialKey", weapon.Key.ToString());
            EditorGUILayout.LabelField("Attack Type", weapon.AttackTypes.ToString());

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Weapon Attributes", EditorStyles.boldLabel);
            foreach (Attribute kvp in weapon.Attributes.GetAllAttributes())
            {
                string attrName = ((RegisterData.KeysDepartment.AttributeKeys)kvp.Key).ToString();
                float value = kvp.GetValues();
                EditorGUILayout.LabelField($"{attrName}: {value:F2}");
            }
        }
        else
        {
            EditorGUILayout.HelpBox("Weapon not initialized.", MessageType.Warning);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("=== Flags ===", EditorStyles.boldLabel);

        // God Mode toggle
        EditorGUI.BeginChangeCheck();
        bool godMode = EditorGUILayout.Toggle("God Mode", controller.isGod);
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(controller, "Toggle God Mode");
            controller.isGod = godMode;
            EditorUtility.SetDirty(controller);
        }

        // Attack Enabled toggle
        EditorGUI.BeginChangeCheck();
        bool attackEnabled = EditorGUILayout.Toggle("Attack Enabled", controller.isAttackEnabled);
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(controller, "Toggle Attack Enabled");
            controller.isAttackEnabled = attackEnabled;
            EditorUtility.SetDirty(controller);
        }
    }

    private void DrawXP(PlayerController controller)
    {
        var xpField = controller.GetType().GetField("_xp", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var xp = xpField?.GetValue(controller);
        if (xp != null)
        {
            var currentProp = xp.GetType().GetProperty("Current");
            var maxProp = xp.GetType().GetProperty("Max");

            float current = (float)(currentProp?.GetValue(xp) ?? 0f);
            float max = (float)(maxProp?.GetValue(xp) ?? 0f);

            EditorGUILayout.LabelField("XP", $"{current:F2} / {max:F2}");
        }
    }

    private void DrawHP(PlayerController controller)
    {
        var hpField = controller.GetType().GetField("_health", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var hp = hpField?.GetValue(controller);
        if (hp != null)
        {
            var currentProp = hp.GetType().GetProperty("Current");
            var maxProp = hp.GetType().GetProperty("Max");

            float current = (float)(currentProp?.GetValue(hp) ?? 0f);
            float max = (float)(maxProp?.GetValue(hp) ?? 0f);

            EditorGUILayout.LabelField("HP", $"{current:F2} / {max:F2}");
        }
    }
}
#endif