using System;
using System.Reflection;

namespace VofineLib.Utilities.Reflection
{
    /// <summary>
    /// It stores and automatically looks up the <see cref="PropertyInfo"/> upon the first attempt to retrieve the 
    /// <see cref="PropertyInfo"/> instance itself. It is recommended to use this EXCLUSIVELY as a class field, 
    /// preferably with the "readonly" modifier.
    /// </summary>
    public class AutoPropertyInfo : IAutoMemberInfo
    {
        private PropertyInfo value;

        public Type Type { get; }

        public string Name { get; }

        public BindingFlags Flags { get; }

        public PropertyInfo Value
        {
            get
            {
                if (value == null)
                {
                    value = Type.GetProperty(Name, Flags);

                    if (value == null) throw new MissingMemberException(Type.Name, Name);
                }

                return value;
            }
        }

        public AutoPropertyInfo(Type type, string name, BindingFlags flags)
        {
            if (type == null) throw new ArgumentNullException("type");

            Type = type;
            Name = name;
            Flags = flags;
        }
    }
}
