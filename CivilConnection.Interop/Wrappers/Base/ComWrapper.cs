using System;
using System.Reflection;

namespace CivilConnection.Interop.Wrappers.Base
{
    public abstract class ComWrapper
    {
        public dynamic ComObject { get; }

        protected ComWrapper(object obj)
        {
            ComObject = obj ?? throw new ArgumentNullException(nameof(obj));
        }

        public string ObjectName { get; protected set; }

        public string Handle
        {
            get
            {
                try
                {
                    return (string)ComObject.Handle;
                }
                catch
                {
                    return string.Empty;
                }
            }
        }

        public long? ObjectId
        {
            get
            {
                try
                {
                    return Convert.ToInt64(ComObject.ObjectId);
                }
                catch
                {
                    return null;
                }
            }
        }

        protected T GetComProperty<T>(string propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                throw new ArgumentException("Property name cannot be empty.", nameof(propertyName));

            try
            {
                var value = ComObject.GetType().InvokeMember(
                    propertyName,
                    BindingFlags.GetProperty,
                    binder: null,
                    target: ComObject,
                    args: null);

                if (value == null)
                    return default;

                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch (TargetInvocationException ex)
            {
                throw new InvalidOperationException(
                    $"Failed to read COM property '{propertyName}'.",
                    ex.InnerException ?? ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Failed to read COM property '{propertyName}'.",
                    ex.InnerException ?? ex);
            }
        }

        public override string ToString()
        {
            return $"{GetType().Name}(Handle={Handle})";
        }
    }
}
