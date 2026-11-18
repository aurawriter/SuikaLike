using UnityEditor;
using UnityEngine;
using MergeMage;

[CustomEditor(typeof(Card), true)]
public class CardEditor : Editor
{
    private SerializedProperty effectsProperty;

    private void OnEnable()
    {
        effectsProperty = serializedObject.FindProperty("effects");

        if (effectsProperty == null)
        {
            Debug.LogError("Could not find 'effects' property in Card class.");
        }
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        if(effectsProperty == null)
        {
            EditorGUILayout.HelpBox(
                "Card is missing an 'effects' field.",
                MessageType.Error
            );
            serializedObject.ApplyModifiedProperties();
            return;
        }

        // Draw every normal Card field.
        DrawPropertiesExcluding(
            serializedObject,
            "effects"
        );

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField(
            "Card Effects",
            EditorStyles.boldLabel
        );

        for (int i = 0; i < effectsProperty.arraySize; i++)
        {
            SerializedProperty effectProperty =
                effectsProperty.GetArrayElementAtIndex(i);

            EditorGUILayout.BeginVertical(GUI.skin.box);

            EditorGUILayout.BeginHorizontal();

            string effectName =
                effectProperty.managedReferenceValue == null
                    ? "Empty Effect"
                    : effectProperty.managedReferenceValue
                        .GetType()
                        .Name;

            EditorGUILayout.LabelField(
                effectName,
                EditorStyles.boldLabel
            );

            if (GUILayout.Button("Remove", GUILayout.Width(70)))
            {
                effectsProperty.DeleteArrayElementAtIndex(i);
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                break;
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.PropertyField(
                effectProperty,
                GUIContent.none,
                true
            );

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(4);
        }

       if (GUILayout.Button("Add Effect"))
{
    GenericMenu menu = new GenericMenu();

    menu.AddItem(new GUIContent("Deal Damage"),false,() => AddEffect(new DealDamageEffect()));
    menu.AddItem(new GUIContent("Gain Armor"),false,() => AddEffect(new GainArmorEffect()));
    menu.AddItem(new GUIContent("Heal"),false,() => AddEffect(new HealEffect()));
    menu.AddItem(new GUIContent("Apply Condition"),false,() => AddEffect(new ApplyConditionEffect()));
    menu.AddItem(new GUIContent("Draw Cards"),false,() => AddEffect(new DrawCardsEffect()));
    menu.AddItem(new GUIContent("Damage Self"),false,() => AddEffect(new DamageSelfEffect()));
    menu.ShowAsContext();
   }

        serializedObject.ApplyModifiedProperties();
    }
    private void AddEffect(CardEffect effect)
{
    serializedObject.Update();

    int newIndex = effectsProperty.arraySize;
    effectsProperty.InsertArrayElementAtIndex(newIndex);

    SerializedProperty newEffect =
        effectsProperty.GetArrayElementAtIndex(newIndex);

    newEffect.managedReferenceValue = effect;

    serializedObject.ApplyModifiedProperties();
}
}