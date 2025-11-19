using System;
using System.Collections.Generic;
using Core.Events;

namespace Core.Modification
{
	/// <summary>
	/// Lazy implementation of the <see cref="IModifiable{TValue,TModification}"/> that provides caching.<br/>
	/// This class is completely event-based so that the modified value will only be calculated when modifications or the base value have changed.<br/>
	/// The last calculated value will be cached until such changes were made.
	/// </summary>
	/// <typeparam name="TValue">The type of the value that can be modified.</typeparam>
	/// <typeparam name="TModification">The type of the modifications that can be applied to the value.</typeparam>
	public abstract class CachedModifiable<TValue, TModification> : IModifiable<TValue, TModification>
	{
		/// <inheritdoc />
		public IEvent OnModified => onModified;
		private readonly MultiRegisterEvent onModified = new();

		/// <inheritdoc />
		public TValue Value
		{
			get
			{
				if (isModified)
				{
					value = CalculateModifiedValue(BaseValue, modifications);
					isModified = false;
				}

				return value;
			}
		}
		private TValue value;

		/// <inheritdoc />
		public TValue BaseValue { get; private set; }

		/// <summary>
		/// Sets the <see cref="CachedModifiable{TValue,TModification}"/> modified.<br/>
		/// This will result in a lazy recalculation of the <see cref="Value"/>.
		/// </summary>
		protected bool IsModified
		{
			get => isModified;
			set
			{
				if (value)
				{
					onModified.Invoke();
				}

				isModified = value;
			}
		}
		private bool isModified;

		private readonly HashSet<TModification> modifications = new();

		protected CachedModifiable(TValue baseValue)
		{
			BaseValue = baseValue;
			value = BaseValue;
		}

		/// <inheritdoc />
		public IEnumerable<TModification> Modifications => modifications;

		/// <inheritdoc />
		public void SetBaseValue(TValue baseValue)
		{
			BaseValue = baseValue;
			IsModified = true;
		}

		/// <inheritdoc />
		public void AddModification(TModification modification)
		{
			AddModificationInternal(modification);
			IsModified = true;
		}

		/// <inheritdoc />
		public void AddModifications(IEnumerable<TModification> modifications)
		{
			foreach (TModification modification in modifications)
			{
				AddModificationInternal(modification);
			}

			IsModified = true;
		}

		/// <inheritdoc />
		public void RemoveModification(TModification modification)
		{
			RemoveModificationInternal(modification);
			IsModified = true;
		}

		/// <inheritdoc />
		public void RemoveModifications(IEnumerable<TModification> modifications)
		{
			foreach (TModification modification in modifications)
			{
				RemoveModificationInternal(modification);
			}

			IsModified = true;
		}

		private void AddModificationInternal(TModification modification)
		{
			if (!modifications.Add(modification))
			{
				throw new ArgumentException("The modification was already added.");
			}

			OnModificationAdded(modification);
		}

		private void RemoveModificationInternal(TModification modification)
		{
			if (!modifications.Remove(modification))
			{
				throw new ArgumentException("The modification was not added.");
			}

			OnModificationRemoved(modification);
		}

		/// <summary>
		/// Will be called whenever a new <see cref="TModification"/> has been added.
		/// </summary>
		protected abstract void OnModificationAdded(TModification modification);

		/// <summary>
		/// Will be called whenever a <see cref="TModification"/> has been removed.
		/// </summary>
		protected abstract void OnModificationRemoved(TModification modification);

		/// <summary>
		/// Calculates the new <see cref="Value"/> based on the given <see cref="baseValue"/> and the <see cref="modifications"/>.
		/// </summary>
		/// <returns>The modified value.</returns>
		protected abstract TValue CalculateModifiedValue(TValue baseValue, IEnumerable<TModification> modifications);
	}
}
