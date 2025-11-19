using Core.Extensions;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
    /// <summary>
    /// This renderer takes care of rendering all kinds of implementations of the <see cref="AssetReference"/>.
    /// </summary>
    public class AssetReferenceRenderer : BaseTypeRenderer<AssetReference>
    {
        /// <inheritdoc />
        public override VisualElement VisualElement => propertyField;

        public override string ValueAsString => referenceContainer.assetReference == null
            ? string.Empty
            : referenceContainer.assetReference.Asset.name;


        private readonly PropertyField propertyField;

        private readonly ReferenceContainer referenceContainer;

        /// <inheritdoc />
        public AssetReferenceRenderer(string label, AssetReference value) : base(label, value)
        {
            referenceContainer = ScriptableObject.CreateInstance<ReferenceContainer>();

            // we do need to create a deep copy here because the PropertyField will set the value of the field automatically 
            // this can cause issues because setting the value of the field is the responsibility of the FieldRenderer! 
            // e.g the SourceObject and TargetObject could be different but the PropertyField will update the SourceObject too.
            referenceContainer.assetReference = (AssetReference)value.CreateDeepCopy();

            var serializableObject = new SerializedObject(referenceContainer);
            SerializedProperty serializedProperty =
                serializableObject.FindProperty(nameof(ReferenceContainer.assetReference));

            propertyField = new PropertyField(serializedProperty)
            {
                label = label
            };
            propertyField.Bind(serializableObject);

            propertyField.RegisterValueChangeCallback(ValueChanged);
        }

        /// <inheritdoc />
        public override void Dispose()
        {
            // TODO: why is there no propertyField.UnregisterValueChangeCallback() ???
        }

        /// <inheritdoc />
        public override void OverrideValue(object value)
        {
            referenceContainer.assetReference = (AssetReference)value;
        }

        private void ValueChanged(SerializedPropertyChangeEvent evt)
        {
            // we also create a deep copy here so that the displayed AssetReference in the PropertyField is independent of the 
            // actual value in the field
            onValueEdited.Invoke(referenceContainer.assetReference.CreateDeepCopy());
        }

        /// <summary>
        /// This is just a container to hold the <see cref="AssetReference"/>.<br/>
        /// It is required in order to create the <see cref="SerializedObject"/> for the <see cref="PropertyField"/>.
        /// </summary>
        public class ReferenceContainer : ScriptableObject
        {
            public AssetReference assetReference;
        }
    }
}