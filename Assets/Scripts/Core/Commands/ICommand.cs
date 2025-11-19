using System;

namespace Core.Commands
{
	/// <summary>
	/// Can be executed by a <see cref="ICommandInvoker{TCommandData}"/>.
	/// </summary>
	/// <typeparam name="TCommandData">Type of data associated with this command.</typeparam>
	/// <see href="https://en.wikipedia.org/wiki/Command_pattern"/>
	public interface ICommand<in TCommandData>
	{
		/// <summary>
		/// Type of <see cref="TCommandData"/>.
		/// </summary>
		public Type DataType { get; }

		/// <summary>
		/// Checks if execution is allowed and possible.
		/// </summary>
		/// <param name="data">The data that would be used to execute this command.</param>
		/// <exception cref="NullReferenceException">Thrown when a parameter is null./></exception>
		public bool CanExecute(TCommandData data);

		/// <summary>
		/// Executes this command.
		/// </summary>
		/// <param name="data">The data used to execute this command.</param>
		/// <exception cref="NullReferenceException">Thrown when a parameter is null./></exception>
		/// <exception cref="InvalidCastException">Thrown when <see cref="data"/> has the wrong type./></exception>
		public void Execute(TCommandData data);
	}
}
