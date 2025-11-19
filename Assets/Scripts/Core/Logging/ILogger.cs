namespace Core.Logging
{
    /// <summary>
    /// Provides <see cref="ILogChannel"/>s for different log severities<br/>
    /// </summary>
    /// <remarks>
    /// Returns a <c>null</c> <see cref="ILogChannel"/>, iff the channel is not active.<br/>
    /// Use null-conditional operators to keep the code short.
    /// <code>
    /// logger.Warning?.Log("This is only logged if the Warning channel is enabled.");
    /// </code>
    /// </remarks>
    public interface ILogger
    {
        /// <remarks>
        /// Returns <c>null</c> if the channel is disabled.
        /// </remarks>
        ILogChannel Debug { get; }

        /// <inheritdoc cref="Debug"/>
        ILogChannel Info { get; }

        /// <inheritdoc cref="Debug"/>
        ILogChannel Warning { get; }

        /// <inheritdoc cref="Debug"/>
        ILogChannel Error { get; }

        /// <inheritdoc cref="Debug"/>
        ILogChannel Exception { get; }
    }
}