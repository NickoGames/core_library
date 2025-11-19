using System;

namespace Core.Commands
{
	/// <summary>
	/// Capable of executing commands based on given command data.
	/// </summary>
	public interface ICommandInvoker<in TCommandData>
	{
		/// <summary>
		/// Checks if execution of an <see cref="NullReferenceException"/> with the given data is allowed.
		/// </summary>
		/// <exception cref="NullReferenceException">Thrown <see cref="ICommand{TCommandData}"/> null./></exception>
		bool CanExecuteCommand(TCommandData data);

		/// <summary>
		/// Executes an <see cref="ICommand{TCommandData}"/>.
		/// </summary>
		/// <param name="data">The data used to execute the command.</param>
		/// <exception cref="ArgumentNullException">Thrown when a parameter is null./></exception>
		/// <exception cref="NotSupportedException">Thrown when no <see cref="ICommand{TCommandData}"/> is found for the given <see cref="data"/>.</exception>
		/// <exception cref="InvalidOperationException">Thrown when execution is not allowed.</exception>
		/// <exception cref="InvalidProgramException">Thrown when something goes wrong during execution. The logic state probably became invalid!.</exception>
		void ExecuteCommand(TCommandData data);

		/// <summary>
		/// Executes an <see cref="ICommand{TCommandData}"/>, iff the execution is allowed.
		/// </summary>
		/// <param name="data">The data used to execute the command.</param>
		/// <returns>True, iff the command could be executed.</returns>
		/// <exception cref="NullReferenceException">Thrown when a parameter is null./></exception>
		/// <exception cref="NotSupportedException">Thrown when no <see cref="ICommand{TCommandData}"/> is found for the given <see cref="data"/>.</exception>
		/// <exception cref="InvalidProgramException">Thrown when something goes wrong during execution. The logic state probably became invalid!.</exception>
		bool TryExecuteCommand(TCommandData data);
	}
}
