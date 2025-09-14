using EstrutEdu;
using EstrutEdu.Enums;
using UnityEditor;
using UnityEngine;

namespace EstrutEdu
{
    [CustomPropertyDrawer(typeof(Vinculos))]
    public class VinculoParametrosDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            var tipoVinculoProp = property.FindPropertyRelative("_tipoVinculo");

            // Verifica se é o campo "inferior"
            if (property.propertyPath.Contains("inferior"))
            {
                // Remove opção LIVRE
                var values = System.Enum.GetValues(typeof(TipoVinculo));
                string[] displayed = System.Enum.GetNames(typeof(TipoVinculo));

                // cria lista filtrada sem LIVRE
                var filteredValues = new System.Collections.Generic.List<TipoVinculo>();
                var filteredNames = new System.Collections.Generic.List<string>();

                for (int i = 0; i < values.Length; i++)
                {
                    TipoVinculo val = (TipoVinculo)values.GetValue(i);
                    if (val != TipoVinculo.LIVRE)
                    {
                        filteredValues.Add(val);
                        filteredNames.Add(displayed[i]);
                    }
                }

                int index = Mathf.Max(0, filteredValues.IndexOf((TipoVinculo)tipoVinculoProp.enumValueIndex));
                index = EditorGUI.Popup(position, label.text, index, filteredNames.ToArray());

                tipoVinculoProp.enumValueIndex = (int)filteredValues[index];
            }
            else
            {
                // Normal para superior
                EditorGUI.PropertyField(position, tipoVinculoProp, label);
            }

            EditorGUI.EndProperty();
        }
    }
}