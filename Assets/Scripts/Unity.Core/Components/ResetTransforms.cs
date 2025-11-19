using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

namespace Unity.Core.Components
{
	public class ResetTransforms : MonoBehaviour
	{
		[Serializable]
		class DisableObjects
		{
			public bool staticAfterPacking = true;
			public bool enabledWhenPacking = false;
			public Transform transform;
		}

		[Serializable]
		class ReplaceShaderObjects
		{
			public Shader replacementShader;
			public GameObject gameObject;
		}
		
		[SerializeField]
		private DisableObjects[] modifyingObjects;

		[SerializeField]
		private List<ReplaceShaderObjects> replacementShaderObjects;

		private Vector3[] positions;

		public void SetObjectsToZero()
		{

			positions = new Vector3[modifyingObjects.Length] ;
			for (int i = 0; i < modifyingObjects.Length;i++)
			{
				if (modifyingObjects[i].transform == null)
				{
					Debug.LogWarning($"Skipped Entry {i} due to missing ");
					continue;
				}
				positions[i] = modifyingObjects[i].transform.localPosition;
				modifyingObjects[i].transform.localPosition = Vector3.zero;
				modifyingObjects[i].transform.gameObject.SetActive(modifyingObjects[i].enabledWhenPacking);

				//set static or not when packing
				modifyingObjects[i].transform.gameObject.isStatic = modifyingObjects[i].staticAfterPacking;
				var children = modifyingObjects[i].transform.GetComponentsInChildren<Transform>();
				foreach (Transform child in children)
				{
					child.gameObject.isStatic = modifyingObjects[i].staticAfterPacking;
				}
			}
		}

		public void SetObjectsToOrigin()
		{
			if (positions != null)
			{
				for (int i = 0; i < modifyingObjects.Length; i++)
				{
					if (modifyingObjects[i].transform == null)
					{
						Debug.LogWarning($"Skipped Entry {i} due to missing ");
						continue;
					}
					modifyingObjects[i].transform.localPosition = positions[i];
					modifyingObjects[i].transform.gameObject.SetActive(true);

					modifyingObjects[i].transform.gameObject.isStatic = true;
					var children = modifyingObjects[i].transform.GetComponentsInChildren<Transform>();
					foreach (Transform child in children)
					{
						child.gameObject.isStatic = true;
					}

				}
			}
			else
			{
				Debug.LogError($"Positions of Objects not set in {nameof(ResetTransforms)} Component");
			}

		}

		public Shader GetShaderForObject(GameObject gameObject)
		{
			var replacement = replacementShaderObjects.Find( x => x.gameObject == gameObject);

			Shader result = null;
			if (replacement != null)
			{
				result = replacement.replacementShader;
			}

			return result;
		}
	}
}
