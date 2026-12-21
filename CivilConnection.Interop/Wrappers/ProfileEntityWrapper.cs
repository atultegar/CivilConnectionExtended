using CivilConnection.Interop.Wrappers.Base;

namespace CivilConnection.Interop.Wrappers
{
    public class ProfileEntityWrapper : ComWrapper
    {
        public ProfileEntityWrapper(object entity) : base(entity)
        {
        }

        public int Type => GetComProperty<int>("Type");

        public double StartStation => GetComProperty<double>("StartStation");

        public double EndStation => GetComProperty<double>("EndStation");

        public double StartElevation => GetComProperty<double>("StartElevation");

        public double EndElevation => GetComProperty<double>("EndElevation");

        public double HighLowPointStation
        {
            get
            {
                try
                {
                    return GetComProperty<double>("HighLowPointStation");
                }
                catch
                {
                    return double.NaN;
                }
            }
        }

        public double HighLowPointElevation
        {
            get
            {
                try
                {
                    return GetComProperty<double>("HighLowPointElevation");
                }
                catch
                {
                    return double.NaN;
                }
            }
        }

        public bool HasHighLowPoint
        {
            get
            {
                try
                {
                    GetComProperty<object>("HighLowPointStation");
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
    }
}
