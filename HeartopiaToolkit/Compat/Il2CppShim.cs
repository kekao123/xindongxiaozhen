// Compile-time shim used ONLY with <UseDummyReferences>true</UseDummyReferences> (Cpp2IL dummy DLLs have no
// Il2CppInterop types). It lets Il2CppInterop-style code compile for a syntax/semantic check without the game.
#if DUMMY
using System.Collections;
using System.Collections.Generic;

namespace Il2CppInterop.Runtime.InteropTypes.Arrays
{
    public class Il2CppStructArray<T> : IEnumerable<T>
    {
        private readonly T[] _arr;
        public Il2CppStructArray(T[] arr) { _arr = arr ?? new T[0]; }
        public Il2CppStructArray(int size) { _arr = new T[size]; }
        public int Length => _arr.Length;
        public int Count => _arr.Length;
        public T this[int i] { get => _arr[i]; set => _arr[i] = value; }
        public static implicit operator T[] (Il2CppStructArray<T> a) => a?._arr;
        public static implicit operator Il2CppStructArray<T>(T[] a) => a == null ? null : new Il2CppStructArray<T>(a);
        public T[] ToArray() => _arr;
        public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)_arr).GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => _arr.GetEnumerator();
    }

    public abstract class Il2CppArrayBase<T> : Il2CppStructArray<T>
    {
        protected Il2CppArrayBase(T[] arr) : base(arr) { }
        public static implicit operator Il2CppArrayBase<T>(T[] a) => a == null ? null : new Impl(a);
        private sealed class Impl : Il2CppArrayBase<T> { public Impl(T[] a) : base(a) { } }
    }
}

namespace Il2CppSystem
{
    public class Object { }
}
#endif
