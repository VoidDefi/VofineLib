using System;
using System.Reflection;

namespace VofineLib.Utilities.Reflection
{
    public interface IAutoMemberInfo
    {
        public abstract Type Type { get; }

        public abstract string Name { get; }

        public abstract BindingFlags Flags { get; }
    }
}
