//using System;

//namespace Core.Logging
//{
//    public interface IModifiable<TValue>
//        where TValue : IConvertible
//    {
//	    TValue Value { get; }

//        TValue BaseValue { get; }

//        Modification<TValue>[] Modifications { get; }
//    }

//    public class Modifiable<TValue> : IModifiable<TValue>
//        where TValue : IConvertible
//    {
//        /// <inheritdoc />
//        public TValue Value { get; }

//        /// <inheritdoc />
//        public TValue BaseValue { get; }

//        /// <inheritdoc />
//        public Modification<TValue>[] Modifications { get; }
//    }

//    public readonly struct Modification<TValue>
//        where TValue : IConvertible
//    {
//        public ModificationType Type { get; }

//        public TValue Value { get; }
//    }

//    public enum ModificationType
//    {
//        Total = 0,
//        Relative = 1,
//    }

//    public class Test
//    {
//        public Modifiable<int> Wallah;
//    }
//}
