using System;
using Core.Events;

namespace Core.Blueprints.Editor.ResolveMenu.Components
{
	/// <summary>
	/// A panel that provides a selectable <see cref="TMethod"/> and a selectable <see cref="TResolveValue"/> to use for resolving.
	/// </summary>
	/// <typeparam name="TMethod">The enum representing the available methods to use for resolving.</typeparam>
	/// <typeparam name="TResolveValue">The type of the values that can be used for resolving.</typeparam>
	public interface IResolveOptionsView<TMethod, TResolveValue>
		where TMethod : Enum
	{
		/// <summary>
		/// Will be called when the <see cref="SelectedResolveMethod"/> changed.
		/// </summary>
		IEvent<TMethod> OnResolveMethodChanged { get; }

		/// <summary>
		/// Will be called when the <see cref="SelectedResolveValue"/> changed.
		/// </summary>
		IEvent<TResolveValue> OnSelectedResolveValueChanged { get; }

		/// <summary>
		/// The currently selected method.
		/// </summary>
		TMethod SelectedResolveMethod { get; }

		/// <summary>
		/// The currently selected <see cref="TResolveValue"/>.
		/// </summary>
		TResolveValue SelectedResolveValue { get; }

		/// <summary>
		/// All available <see cref="TResolveValue"/>s that can be selected.
		/// </summary>
		TResolveValue[] ResolveValues { set; }

		/// <summary>
		/// Can value be selected.
		/// </summary>
		bool CanSelectValue { set; }

		/// <summary>
		/// Overrides the <see cref="SelectedResolveMethod"/> without calling <see cref="OnResolveMethodChanged"/>.
		/// </summary>
		void OverrideSelectedResolveMethod(TMethod method);

		/// <summary>
		/// Overrides the <see cref="SelectedResolveValue"/> without calling <see cref="OnSelectedResolveValueChanged"/>.
		/// </summary>
		void OverrideSelectedResolveValue(TResolveValue resolveValue);
	}
}
