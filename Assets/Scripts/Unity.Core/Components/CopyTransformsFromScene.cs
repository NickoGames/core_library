using System;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Unity.Core.Editor.Components
{
	/// <summary>
	/// This component allows to copy the <see cref="Transform"/> values from one scene to the <see cref="GameObject"/>s of another scene.
	/// </summary>
	/// <remarks>
	/// This component is only a tool for the editor and cannot be used at runtime!
	/// </remarks>
	public class CopyTransformsFromScene : MonoBehaviour
	{
#if UNITY_EDITOR
		[SerializeField]
		private SceneAsset sourceScene;
		[SerializeField]
		private bool copyPosition;
		[SerializeField]
		private bool copyRotation;
		[SerializeField]
		private bool copyScale;
		[SerializeField]
		private List<CopyItem> copyItems;

		public bool CanCopy => sourceScene != null;

		public void Copy()
		{
			if (Application.isPlaying)
			{
				throw new InvalidOperationException(
					$"The {nameof(Copy)} method of the {nameof(CopyTransformsFromScene)} component only works in the editor.");
			}

			Scene openedSourceScene = EditorSceneManager.OpenScene(
				AssetDatabase.GetAssetPath(sourceScene),
				OpenSceneMode.Additive);
			Dictionary<string, List<Transform>> transformsBySourceName = LoadTransformsBySourceName();

			GameObject[] roots = openedSourceScene.GetRootGameObjects();
			foreach (GameObject root in roots)
			{
				SearchSourcesRecursively(root, transformsBySourceName);
			}

			EditorSceneManager.CloseScene(openedSourceScene, true);

			foreach (KeyValuePair<string, List<Transform>> entry in transformsBySourceName)
			{
				Debug.LogError(
					$"Unable to copy transform for  {entry.Value.Count} GameObjects. The source GameObject {entry.Key} could not be found in scene {sourceScene.name}.");
			}
		}

		private Dictionary<string, List<Transform>> LoadTransformsBySourceName()
		{
			var result = new Dictionary<string, List<Transform>>();
			foreach (CopyItem copyItem in copyItems)
			{
				if (copyItem.targets != null && !string.IsNullOrEmpty(copyItem.sourceGameObjectName))
				{
					if (!result.ContainsKey(copyItem.sourceGameObjectName))
					{
						result.Add(copyItem.sourceGameObjectName, new List<Transform>());
					}

					foreach (GameObject target in copyItem.targets)
					{
						if (target == null)
						{
							continue;
						}

						result[copyItem.sourceGameObjectName].Add(target.transform);
					}
				}
			}

			return result;
		}

		public void SearchSourcesRecursively(
			GameObject parent,
			Dictionary<string, List<Transform>> transformsBySourceName)
		{
			if (transformsBySourceName.TryGetValue(parent.name, out List<Transform> transformsToUpdate))
			{
				foreach (Transform transformToUpdate in transformsToUpdate)
				{
					if (copyPosition)
					{
						transformToUpdate.position = parent.transform.position;
					}
					if (copyRotation)
					{
						transformToUpdate.rotation = parent.transform.rotation;
					}
					if (copyScale)
					{
						transformToUpdate.localScale = parent.transform.localScale;
					}
				}

				transformsBySourceName.Remove(parent.name);
			}

			if (transformsBySourceName.Count == 0)
			{
				return;
			}

			for (int i = 0; i < parent.transform.childCount; i++)
			{
				SearchSourcesRecursively(parent.transform.GetChild(i).gameObject, transformsBySourceName);
			}
		}

		[Serializable]
		private struct CopyItem
		{
			public string sourceGameObjectName;
			public List<GameObject> targets;
		}
#endif
	}
}
