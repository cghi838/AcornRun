using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

// Assignment2: Chosen Concept 7 (Use Property Drawer with UI Toolkit)
[CustomPropertyDrawer(typeof(SpeedPairAttribute))]
public class SpeedPairAttributeDrawer: PropertyDrawer
{
    public override VisualElement CreatePropertyGUI(SerializedProperty walkSpeedProperty)
    {
        SpeedPairAttribute speedPairAttribute = (SpeedPairAttribute)attribute;
        SerializedProperty runSpeedProperty = walkSpeedProperty.serializedObject.FindProperty(speedPairAttribute.runFieldName);

        VisualElement root = new VisualElement();
        root.style.marginTop = 4;
        root.style.marginBottom = 4;
        root.style.paddingLeft = 3;
        root.style.marginRight = 2;

        if (runSpeedProperty == null || runSpeedProperty.propertyType != SerializedPropertyType.Float)
        {
            root.Add(new HelpBox("SpeedPair: run field not found / not float.", HelpBoxMessageType.Error));
            return root;
        }

        // Title
        Label title = new Label(walkSpeedProperty.displayName + " (Walk / Run)");
        title.style.unityFontStyleAndWeight = FontStyle.Bold;
        root.Add(title);

        // Walk Row (Slider + FloatField)
        VisualElement walkRow = new VisualElement { style = { flexDirection = FlexDirection.Row, marginTop = 2 } };
        Slider walkSlider = new Slider(speedPairAttribute.minLimit, speedPairAttribute.maxLimit) { style = { flexGrow = 1 } };
        FloatField walkField = new FloatField() { style = { width = 50 } }; ;
        walkRow.Add(new Label("Walk") { style = { width = 45 } });
        walkRow.Add(walkSlider);
        walkRow.Add(walkField);
        root.Add(walkRow);

        // Run Row (Slider + FloatField)
        VisualElement runRow = new VisualElement { style = { flexDirection = FlexDirection.Row, marginTop = 2 } };
        Slider runSlider = new Slider(speedPairAttribute.minLimit, speedPairAttribute.maxLimit) { style = { flexGrow = 1 } };
        FloatField runField = new FloatField() { style = { width = 50 } };
        runRow.Add(new Label("Run") { style = { width = 45 } });
        runRow.Add(runSlider);
        runRow.Add(runField);
        root.Add(runRow);

        bool isUpdating = false;

        void Apply(float walk, float run)
        {
            if (isUpdating) return;
            isUpdating = true;

            walk = Mathf.Clamp(walk, speedPairAttribute.minLimit, speedPairAttribute.maxLimit);
            run = Mathf.Clamp(run, speedPairAttribute.minLimit, speedPairAttribute.maxLimit);
            if (run < walk) run = walk;

            // Undo + write serialized
            Undo.RecordObjects(walkSpeedProperty.serializedObject.targetObjects, "Edit Speed Pair");
            walkSpeedProperty.serializedObject.UpdateIfRequiredOrScript();
            walkSpeedProperty.floatValue = walk;
            runSpeedProperty.floatValue = run;
            walkSpeedProperty.serializedObject.ApplyModifiedProperties();

            // sync UI
            walkField.SetValueWithoutNotify(walk);
            runField.SetValueWithoutNotify(run);
            walkSlider.SetValueWithoutNotify(walk);
            runSlider.SetValueWithoutNotify(run);

            isUpdating = false;
        }

        // Init
        Apply(walkSpeedProperty.floatValue, runSpeedProperty.floatValue);

        // If values change from outside (e.g., multi-edit), refresh UI
        root.TrackPropertyValue(walkSpeedProperty, _ => Apply(walkSpeedProperty.floatValue, runSpeedProperty.floatValue));
        root.TrackPropertyValue(runSpeedProperty, _ => Apply(walkSpeedProperty.floatValue, runSpeedProperty.floatValue));

        // Callbacks
        walkField.RegisterValueChangedCallback(e => Apply(e.newValue, runSpeedProperty.floatValue));
        runField.RegisterValueChangedCallback(e => Apply(walkSpeedProperty.floatValue, e.newValue));
        walkSlider.RegisterValueChangedCallback(e => Apply(e.newValue, runSpeedProperty.floatValue));
        runSlider.RegisterValueChangedCallback(e => Apply(walkSpeedProperty.floatValue, e.newValue));

        return root;
    }
}