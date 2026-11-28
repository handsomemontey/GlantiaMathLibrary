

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


    public static Vector3 Forward {get; private set;} = new Vector3(0,0,1);
    public static Vector3 Right {get; private set;} = new Vector3(1,0,0);
    public static Vector3 Up {get; private set;} = new Vector3(0,1,0);
    public static Vector3 Zero {get; private set;} = new Vector3(0,0,0);
    public static Vector3 One {get; private set;} = new Vector3(1,1,1);


    //PUBLIC API

    public static float DegToRad(float degree)
    {
        return degree * (MathF.PI / 180f);
    }

    public static float RadToDeg(float radian)
    {
        return radian * (180f / MathF.PI);
    }

    public static Vector3 Add(Vector3 vector , float k)
    {
        return new Vector3(vector.x + k,vector.y + k,vector.z + k);
    }

    public static Vector3 Add(Vector3 vector1, Vector3 vector2)
    {
        return new Vector3(vector1.x + vector2.x, vector1.y + vector2.y , vector1.z + vector2.z);
    }

    public static Vector3 Substract(Vector3 vector , float k)
    {
        return new Vector3(vector.x - k,vector.y - k,vector.z -k);
    }

    public static Vector3 Substract(Vector3 vector1, Vector3 vector2)
    {
        return new Vector3(vector1.x - vector2.x, vector1.y - vector2.y , vector1.z - vector2.z);
    }

    public static Vector3 Multiply(Vector3 vector , float k)
    {
        return new Vector3(vector.x * k,vector.y * k, vector.z * k);
    }

    public static Vector3 Scale(Vector3 vector1, Vector3 vector2)
    {
        return new Vector3(vector1.x * vector2.x, vector1.y * vector2.y , vector1.z * vector2.z);
    }

    public static Vector3 Divide(Vector3 vector ,float k)
    {
        return new Vector3(vector.x / k,vector.y / k,vector.z / k);
    }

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

    public static float SqrMagnitude(Vector3 vector)
    {
        return Dot(vector,vector);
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

    public static Vector3 Normalize(Vector3 vector)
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
        float radian = MathF.Acos(cosAngle);
        float deg = radian * 180f / MathF.PI;

        return deg;
    }

    public static Vector3 Reflect(Vector3 inDirection,Vector3 inNormal)
    {
        Vector3 reflectedVector = new Vector3(0,0,0);
        reflectedVector = inDirection - 2 * Dot(inDirection,inNormal) * inNormal;

        return reflectedVector;
    }

    public static Vector3 Project(Vector3 a ,Vector3 b)
    {
        return (Dot(a,b) / SqrMagnitude(b)) * b;
    }

    public static Vector3 Lerp(Vector3 a , Vector3 b, float t)
    {
        return a + t * (b - a);
    }

    public static Vector3 Reject(Vector3 a , Vector3 b)
    {
        return a - Project(a,b);
    }

    public static Vector3 ClampMagnitude(Vector3 vector, float m)
    {
        if(Magnitude(vector) <= m)
        {
            return vector;
        }
        else if(Magnitude(vector) > m)
        {
            return m * Normalize(vector);
        }
        else
        {
            return Zero;
        }
    }

    public static Vector3 MoveTowards(Vector3 currentVector,Vector3 targetVector,float maxDistanceDelta)
    {
        Vector3 newVector = One;

        Vector3 delta = targetVector - currentVector;

        if(Magnitude(delta) <= maxDistanceDelta || Magnitude(delta) == 0)
        {
            return targetVector;
        }
        else if(Magnitude(delta) > maxDistanceDelta)
        {
            newVector = currentVector + (maxDistanceDelta * Normalize(delta));
        }

        return newVector;
        
    }
    
    public static float SignedAngle(Vector3 a , Vector3 b, Vector3 Axis)
    {
        float deg = Angle(a,b);
        float signedAngle = deg * Math.Sign(Dot(Cross(a,b), Axis));
        return signedAngle;
    }
    

    public static Vector3 Normal(Vector3 a , Vector3 b)
    {
        return Normalize(Cross(a,b));
    }

    
    #region OPERATOR OVERLOADING

    public static Vector3 operator +(Vector3 a, Vector3 b) => new Vector3(a.x + b.x, a.y + b.y, a.z + b.z);
    public static Vector3 operator -(Vector3 a, Vector3 b) => new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
    public static Vector3 operator *(Vector3 a, float d) => new Vector3(a.x * d, a.y * d, a.z * d);
    public static Vector3 operator *(float d,Vector3 a) => new Vector3(a.x * d, a.y * d, a.z * d);
    public static Vector3 operator *(Vector3 a , Vector3 b) => new Vector3(a.x * b.x , a.y * b.y , a.z * b.z);
    
    #endregion
}
