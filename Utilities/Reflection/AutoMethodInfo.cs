using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace VofineLib.Utilities.Reflection
{
    /// <summary>
    /// It stores and automatically looks up the <see cref="MethodInfo"/> upon the first attempt to retrieve the 
    /// <see cref="MethodInfo"/> instance itself. It is recommended to use this EXCLUSIVELY as a class field, 
    /// preferably with the "readonly" modifier.
    /// </summary>
    public class AutoMethodInfo : IAutoMemberInfo
    {
        private MethodInfo value;

        public Type Type { get; }

        public string Name { get; }

        public BindingFlags Flags { get; }

        public IReadOnlyList<Type> Arguments { get; }

        public MethodInfo Value
        {
            get
            {
                if (value == null)
                {
                    if (Arguments != null)
                        value = Type.GetMethod(Name, Flags, Arguments.ToArray());

                    else
                        value = Type.GetMethod(Name, Flags);

                    if (value == null) throw new MissingMemberException(Type.Name, Name);
                }

                return value;
            }
        }

        public AutoMethodInfo(Type type, string name, BindingFlags flags, Type[] arguments = null)
        {
            if (type == null) throw new ArgumentNullException("type");
            if (string.IsNullOrEmpty(name)) throw new ArgumentException("name");

            Type = type;
            Name = name;
            Flags = flags;
            Arguments = (IReadOnlyList<Type>)arguments.Clone();
        }
    }
}
