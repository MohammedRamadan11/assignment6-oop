using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assingnment6_oop.firstProject
{
     class Point3D : ICloneable, IComparable<Point3D>
    {
        #region attributes
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }

        #endregion

        #region constractors
        public Point3D() : this(0, 0, 0) { }
        public Point3D(int x, int y) : this(x, y, 0) { }
        public Point3D(int x, int y, int z)
        {
            X = x; Y = y; Z = z;
        }

        #endregion


        #region Method

        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }

        public override bool Equals(object obj)
        {
            if (obj is Point3D p)
                return (X == p.X && Y == p.Y && Z == p.Z);
            return false;
        }

        public override int GetHashCode() => (X, Y, Z).GetHashCode();


        public static bool operator ==(Point3D p1, Point3D p2)
        {
            if (ReferenceEquals(p1, null) || ReferenceEquals(p2, null)) return false;
            return p1.Equals(p2);
        }
        public static bool operator !=(Point3D p1, Point3D p2) => !(p1 == p2);

        public int CompareTo(Point3D other)
        {
            int result = X.CompareTo(other.X);
            if (result == 0)
                result = Y.CompareTo(other.Y);
            return result;
        }

        public object Clone() => new Point3D(X, Y, Z);














        #endregion
    }
}








