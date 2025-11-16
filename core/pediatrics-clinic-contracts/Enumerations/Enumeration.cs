namespace pediatrics_clinic_contracts.Enumerations
{
    using System.Reflection;

    public class Enumeration<T> where T : struct, IComparable
    {
        public T Id { get; }

        public string Name { get; }

        protected Enumeration(T id, string name)
        {
            Id = id;
            Name = name;
        }

        protected Enumeration()
        {
            Id = default!;
            Name = string.Empty;
        }

        public override string ToString()
        {
            return Name;
        }

        public static IEnumerable<TResult> GetAll<TResult>() where TResult : Enumeration<T>, new()
        {
            Type type = typeof(TResult);

            FieldInfo[] fields = type.GetTypeInfo().GetFields(BindingFlags.Public |
                                                      BindingFlags.Static |
                                                      BindingFlags.DeclaredOnly);
            foreach (FieldInfo info in fields)
            {
                var instance = new TResult();
                var locatedValue = info.GetValue(instance) as TResult;

                if (locatedValue != null)
                {
                    yield return locatedValue;
                }
            }
        }

        public static TResult GetById<TResult>(T id) where TResult : Enumeration<T>, new()
        {
            return GetAll<TResult>().SingleOrDefault(x => x.Id.Equals(id))!;
        }

        public static TResult GetByName<TResult>(string name) where TResult : Enumeration<T>, new()
        {
            return GetAll<TResult>().SingleOrDefault(x => x.Name == name)!;
        }

        public override bool Equals(object? obj)
        {
            var otherValue = obj as Enumeration<T>;
            if (otherValue == null)
            {
                return false;
            }

            bool typeMatches = GetType().Equals(obj?.GetType());
            bool valueMatches = Id.Equals(otherValue.Id);
            return typeMatches && valueMatches;
        }

        public int CompareTo(object obj)
        {
            return Id.CompareTo(((Enumeration<T>)obj).Id);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public static bool operator ==(Enumeration<T>? a, Enumeration<T>? b)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null))
            {
                return true;
            }

            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(Enumeration<T>? a, Enumeration<T>? b)
        {
            return !(a == b);
        }
    }
}