using System;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public class TimeSpanRenderer : TimeSpanRendererBase<TimeSpan>
	{
        /// <inheritdoc />
		public override string ValueAsString => RenderedObject.ToString();

		/// <inheritdoc />
		public TimeSpanRenderer(string label, TimeSpan value) : base(label, value) { }

		/// <inheritdoc />
		protected override TimeSpan CreateTimeSpan(int days, int hours, int minutes, int seconds, int milliseconds)
		{
			return new TimeSpan(days, hours, minutes, seconds, milliseconds);
		}

		/// <inheritdoc />
		protected override int GetDays(TimeSpan timeSpan) => timeSpan.Days;

		/// <inheritdoc />
		protected override int GetHours(TimeSpan timeSpan) => timeSpan.Hours;

		/// <inheritdoc />
		protected override int GetMinutes(TimeSpan timeSpan) => timeSpan.Minutes;

		/// <inheritdoc />
		protected override int GetSeconds(TimeSpan timeSpan) => timeSpan.Seconds;

		/// <inheritdoc />
		protected override int GetMilliseconds(TimeSpan timeSpan) => timeSpan.Milliseconds;
    }
}
