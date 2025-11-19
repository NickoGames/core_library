using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Blueprints
{
	/// <inheritdoc cref="IBlueprint"/>
	public class Blueprint : IBlueprint
	{
		public string Name => definition.name;

		/// <inheritdoc />
		public BlueprintId Id => definition.id;

		/// <inheritdoc />
		public VariantId VariantId => definition.variantId;

		/// <inheritdoc />
		public IBlueprint Parent
		{
			get
			{
				return !catalog.TryGetBlueprint(definition.parentId, out IBlueprint parentBlueprint)
					       ? null
					       : parentBlueprint;
			}
		}

		/// <inheritdoc />
		public IEnumerable<IComponentDefinition> Components => componentsByReadOnlyType.Values;
		private readonly Dictionary<Type, IComponentDefinition> componentsByReadOnlyType;

		/// <inheritdoc />
		public IEnumerable<IBlueprint> Variants => catalog.GetVariants(definition.id);

		private readonly BlueprintDefinition definition;
		private readonly IBlueprintCatalog catalog;

		public Blueprint(BlueprintDefinition blueprintDefinition, IBlueprintCatalog blueprintCatalog)
		{
			definition = blueprintDefinition;
			catalog = blueprintCatalog;

			componentsByReadOnlyType =
				blueprintDefinition.components.ToDictionary(comp => comp.ReadOnlyType, comp => comp);
		}

		/// <inheritdoc />
		public bool HasComponent<TComponent>() where TComponent : class, IComponentDefinition
		{
			return componentsByReadOnlyType.ContainsKey(typeof(TComponent));
		}

		/// <inheritdoc />
		public TComponent GetComponent<TComponent>()
			where TComponent : class, IComponentDefinition
		{
			if (!TryGetComponent(out TComponent component))
			{
				throw new InvalidOperationException($"Cannot get {typeof(TComponent).Name} from blueprint {Id}.");
			}

			return component;
		}

		/// <inheritdoc />
		public bool TryGetComponent<TComponent>(out TComponent typedComponent)
			where TComponent : class, IComponentDefinition
		{
			if (!TryGetComponent(typeof(TComponent), out IComponentDefinition component))
			{
				typedComponent = default;
				return false;
			}

			typedComponent = (TComponent) component;
			return true;
		}

		/// <inheritdoc />
		public IComponentDefinition GetComponent(Type componentType)
		{
			if (!TryGetComponent(componentType, out IComponentDefinition component))
			{
				throw new ArgumentException(
					$"Cannot get {componentType.Name} from blueprint {Id}.",
					nameof(componentType));
			}

			return component;
		}

		/// <inheritdoc />
		public bool TryGetComponent(Type componentType, out IComponentDefinition component)
		{
			return componentsByReadOnlyType.TryGetValue(componentType, out component);
		}

		/// <inheritdoc />
		public bool HasVariant(VariantId variantId)
		{
			return catalog.HasVariant(definition.id, variantId);
		}

		/// <inheritdoc />
		public IBlueprint GetVariant(VariantId variantId)
		{
			return catalog.GetVariant(definition.id, definition.variantId);
		}

		/// <inheritdoc />
		public bool TryGetVariant(VariantId variantId, out IBlueprint blueprint)
		{
			return catalog.TryGetVariant(definition.id, variantId, out blueprint);
		}

		/// <inheritdoc />
		public override string ToString()
		{
			return $"{nameof(Name)}: {Name}, {nameof(Id)}: {Id}, {nameof(VariantId)}: {VariantId}";
		}
	}
}
