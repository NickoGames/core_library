using System;

namespace Core.Commands
{
	public abstract class CommandInvoker<TCommand, TCommandData> : ICommandInvoker<TCommandData>
		where TCommand : ICommand<TCommandData>
	{
		/// <inheritdoc />
		public bool CanExecuteCommand(TCommandData data)
		{
			if (data == null)
			{
				throw new ArgumentNullException(nameof(data));
			}

			TCommand command = Command(data);
			return command.CanExecute(data);
		}

		/// <inheritdoc />
		public void ExecuteCommand(TCommandData data)
		{
			if (!TryExecuteCommand(data))
			{
				throw new InvalidOperationException($"Cannot execute {data.GetType().Name} {data}.");
			}
		}

		/// <inheritdoc />
		public bool TryExecuteCommand(TCommandData data)
		{
			if (data == null)
			{
				throw new ArgumentNullException(nameof(data));
			}

			if (!CanExecuteCommand(data))
			{
				return false;
			}

			TCommand command = Command(data);
			try
			{
				command.Execute(data);
			}
			catch (InvalidCastException)
			{
				throw;
			}
			catch (Exception e)
			{
				throw new InvalidProgramException(
					$"Something went wrong during execution of {data.GetType().Name} {data}. Logic state probably became invalid!",
					e);
			}

			OnCommandExecuted();

			return true;
		}

		protected abstract void OnCommandExecuted();

		protected abstract TCommand Command(TCommandData data);
	}
}
