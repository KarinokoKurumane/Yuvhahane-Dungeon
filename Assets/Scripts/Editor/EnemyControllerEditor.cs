#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EnemyController))]
public class EnemyControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        EnemyController controller = (EnemyController)target;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("=== Enemy Debug Info ===", EditorStyles.boldLabel);
        Enemy enemy;

        if (controller.EnemyData == null)
        {
            EditorGUILayout.HelpBox("EnemyData is null. Enemy not initialized.", MessageType.Warning);
            return;
        }
        else
        {
            enemy = controller.EnemyData;
            EditorGUILayout.LabelField("PotentialKey", enemy.Key.ToString());
        }

        EditorGUILayout.LabelField("=== Enemy Info ===", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Name", RegisterData.EnemyDepartment.ToDisplayInfos[enemy.Key].Name);
        EditorGUILayout.LabelField("Character Type", enemy.CharacterType.ToString());
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("=== Basic Info ===", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Health", controller.Health.ToString("F2"));
        EditorGUILayout.LabelField("Speed", controller.Speed.ToString("F2"));
        EditorGUILayout.LabelField("Attack Speed", controller.AttackSpeed.ToString("F2"));
        EditorGUILayout.LabelField("Battle Rank", controller.BattleRank.ToString("F2"));

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("=== Potentials ===", EditorStyles.boldLabel);

        foreach (Potential potential in enemy.Potentials.GetAllPotentials())
        {
            string factorName = ((RegisterData.KeysDepartment.FactorKeys)potential.Key).ToString();
            int factorValue = potential.Factor;
            int coeffValue = potential.Intensity;
            EditorGUILayout.LabelField($"{factorName}: Factor = {factorValue}, Intensity = {coeffValue}");
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("=== Attributes ===", EditorStyles.boldLabel);

        foreach (Attribute kvp in enemy.Attributes.GetAllAttributes())
        {
            string attrName = ((RegisterData.KeysDepartment.AttributeKeys)kvp.Key).ToString();
            float value = kvp.GetValues();
            EditorGUILayout.LabelField($"{attrName}: {value:F2}");
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("=== Collider Info ===", EditorStyles.boldLabel);

        if (controller.EnemyCollider != null)
        {
            EditorGUILayout.Vector2Field("Offset", controller.EnemyCollider.offset);
            EditorGUILayout.Vector2Field("Size", controller.EnemyCollider.size);
        }
        else
        {
            EditorGUILayout.HelpBox("Collider not assigned.", MessageType.Info);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("=== Attack Status ===", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Attack Timer", controller.AttackTimer.ToString("F2"));
    }
}
#endif