using System;
using System.Reflection;

namespace VofineLib.Utilities.Reflection
{
    /// <summary>
    /// It stores and automatically looks up the <see cref="FieldInfo"/> upon the first attempt to retrieve the 
    /// <see cref="FieldInfo"/> instance itself. It is recommended to use this EXCLUSIVELY as a class field, 
    /// preferably with the "readonly" modifier.
    /// </summary>
    public class AutoFieldInfo : IAutoMemberInfo
    {
        private FieldInfo value;

        public Type Type { get; }

        public string Name { get; }

        public BindingFlags Flags { get; }

        public FieldInfo Value
        {
            get
            {
                if (value == null)
                {
                    value = Type.GetField(Name, Flags);

                    if (value == null) throw new MissingMemberException(Type.Name, Name);
                }

                return value;
            }
        }

        public AutoFieldInfo(Type type, string name, BindingFlags flags)
        {
            if (type == null) throw new ArgumentNullException("type");
            if (string.IsNullOrEmpty(name)) throw new ArgumentException("name");

            Type = type;
            Name = name;
            Flags = flags;
        }
    }
}
