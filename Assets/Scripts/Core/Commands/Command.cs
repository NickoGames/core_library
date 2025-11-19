using System;

namespace Core.Commands
{
	/// <inheritdoc/>
	public abstract class Command<TCommandData> : ICommand<TCommandData>
	{
		/// <inheritdoc />
		public Type DataType => typeof(TCommandData);

		/// <inheritdoc/>
		public bool CanExecute(TCommandData data)
		{
			if (data == null)
			{
				throw new ArgumentNullException(nameof(data));
			}

			return CanExecuteInternal(data);
		}

		/// <inheritdoc/>
		public void Execute(TCommandData data)
		{
			if (!CanExecute(data))
			{
				throw new InvalidOperationException(
					$"Cannot execute {GetType().Name} for {data.GetType().Name}: {data}");
			}

			ExecuteInternal(data);
		}

		/// <summary>
		/// Checks if execution is allowed and possible.
		/// </summary>
		/// <remarks>
		/// Parameters are guaranteed to be not null.<br/>
		/// Should not throw any exception.
		/// </remarks>
		/// <param name="data">The data that would be used to execute this command.</param>
		protected abstract bool CanExecuteInternal(TCommandData data);

		/// <summary>
		/// Executes this command.
		/// </summary>
		/// <remarks>
		/// Parameters are guaranteed to be not null.<br/>
		/// Will only be called if <see cref="CanExecuteInternal"/> returns true.<br/>
		/// Should not throw any exception.
		/// </remarks>
		/// <param name="data">The data used to execute this command.</param>
		protected abstract void ExecuteInternal(TCommandData data);
	}
}
