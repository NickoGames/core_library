using System;
using System.Collections.Generic;
using Core.Dependency;
using Newtonsoft.Json;
using Unity.Core.Editor.ClassRendering;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Unity.Core.Editor.Test.TypeRenderer
{
	public interface IGenericDataEditorView : IDisposable { }

	public class TestClass
	{
		public float floatValue = 4.2f;
		public string StringValue;
		public bool BoolValue;
		public bool anotherBool;
		public int someInt;
		public Vector2 vec2Value;
		public Vector3 vec3Value;
		public Vector2Int vec2IntValue;

		public AnimationCurve curve;
		public TestEnum @enum;

		public TestingBoxClass boxedClass = new TestingBoxClass();

		public float[] floatArray = { 0.1f, 0.2f, 0.3f };
		public List<float> floatList = new List<float>() { 0.1f, 0.2f, 0.3f };
		public List<TestingBoxClass> boxedList = new List<TestingBoxClass>()
		{
			new TestingBoxClass(),
			new TestingBoxClass()
		};
	}

	public enum TestEnum
	{
		TestEntry_0,
		TestEntry_1,

		TestEntry_100 = 100,

		TestEntry_Last = TestEntry_100
	}

	public class TestingBoxClass
	{
		public float boxedfloatValue;
		public string boxedStringValue;
	}

	public class GenericDataEditorView : IGenericDataEditorView
	{
		private readonly VisualElement root;
		private ObjectField textAssetField;

		private readonly ObjectRenderer objectRenderer;
		private readonly RendererProvider rendererProvider;

		public GenericDataEditorView(VisualElement rootObject)
		{
			root = rootObject;
			textAssetField = root.Q<ObjectField>("textAssetField");
			textAssetField.RegisterValueChangedCallback(AssetChanged);

			rendererProvider = new RendererProvider(new DependencyContainer());
			var obj = new TestClass();
			objectRenderer = new ObjectRenderer(obj, rendererProvider);
			root.Add(objectRenderer.container);
		}
		 
		private void AssetChanged(ChangeEvent<Object> evt)
		{
			objectRenderer.OnFieldRendererCreated.Register(
				renderer => renderer.OnFieldEdited.Register(
					() => Debug.Log(JsonConvert.SerializeObject(objectRenderer.RenderedObject, Formatting.Indented))));
			objectRenderer.RenderObject();
		}

		public void Dispose()
		{
			textAssetField.UnregisterValueChangedCallback(AssetChanged);
		}
	}
}
