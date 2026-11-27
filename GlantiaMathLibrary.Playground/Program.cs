using GlantiaMathLibrary.Mathematics;



Vector3 myVector = new Vector3(1,0,0);

Vector3 myVector2 = new Vector3(0,1,0);

float distance = Vector3.Distance(myVector,myVector2);
float magnitude = Vector3.Magnitude(myVector);

Vector3 newVector = new Vector3(0,0,0);

newVector = Vector3.Cross(myVector,myVector2);

Console.WriteLine(newVector.x);
Console.WriteLine(newVector.y);
Console.WriteLine(newVector.z);

Console.WriteLine(Vector3.Normalized(newVector).x);
Console.WriteLine(Vector3.Normalized(newVector).y);
Console.WriteLine(Vector3.Normalized(newVector).z);

Console.WriteLine(Vector3.Angle(myVector,myVector2));