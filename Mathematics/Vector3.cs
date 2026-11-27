
namespace GlantiaMathLibrary.Mathematics;

public struct Vector3
{
    public float x {get; private set;}
    public float y {get; private set;}
    public float z {get; private set;}

    public Vector3(float x,float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }



    //PUBLIC API
    public static float Distance(Vector3 a,Vector3 b)
    {
        float distance = (float)Math.Sqrt(Math.Pow(a.x - b.x,2) + Math.Pow(a.y - b.y,2) + Math.Pow(a.z - b.z,2));
        return distance;
    }

    public static float Magnitude(Vector3 vector)
    {
        float magnitude = (float) Math.Sqrt(Math.Pow(vector.x,2) + Math.Pow(vector.y,2) + Math.Pow(vector.z,2));
        return magnitude;
    }

    public static float Dot(Vector3 a,Vector3 b)
    {
       return (a.x * b.x) + (a.y * b.y) + (a.z * b.z);
    }

    public static Vector3 Cross(Vector3 a , Vector3 b)
    {
        Vector3 result = new Vector3(0,0,0);

        result.x = (a.y * b.z) - (a.z * b.y);
        result.y = (a.z * b.x) - (a.x * b.z);
        result.z = (a.x * b.y) - (a.y * b.x);

        return result;
    }

    public static Vector3 Normalized(Vector3 vector)
    {
        Vector3 result = new Vector3(0,0,0);
        float magnitude = Magnitude(vector);

        if(magnitude == 0) return new Vector3(0,0,0);

        result.x = vector.x / magnitude;
        result.y = vector.y / magnitude;
        result.z = vector.z / magnitude;

        return result;
    }

    public static float Angle(Vector3 a , Vector3 b)
    {
        float dot = Dot(a,b);
        float magA = Magnitude(a);
        float magB  = Magnitude(b);

        if(magA == 0 || magB == 0) return 0;

        float cosAngle = (float) Math.Clamp(dot / (magA * magB),-1,1);
        float radian = (float)Math.Acos(cosAngle);
        float deg = radian * 180f / (float)Math.PI;

        return deg;
    }

    // public Vector3 Reflect(Vector3 inDirection,Vector3 inNormal)
    // {
    //     Vector3 reflected = new Vector3(0,0,0);

    //     reflected = 
    // }

    public Vector3 Normal(Vector3 a , Vector3 b)
    {
        return Normalized(Cross(a,b));
    }
    #region OPERATOR OVERLOADING

    public static Vector3 operator +(Vector3 a, Vector3 b) => new Vector3(a.x + b.x, a.y + b.y, a.z + b.z);
    public static Vector3 operator -(Vector3 a, Vector3 b) => new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
    public static Vector3 operator *(Vector3 a, float d) => new Vector3(a.x * d, a.y * d, a.z * d);
    
    #endregion
}
