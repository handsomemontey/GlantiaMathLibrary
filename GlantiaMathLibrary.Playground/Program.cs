using GlantiaMathLibrary.Mathematics;



// Vector3 myVector = new Vector3(1,0,0);

// Vector3 myVector2 = new Vector3(0,1,0);

// float distance = Vector3.Distance(myVector,myVector2);
// float magnitude = Vector3.Magnitude(myVector);

// Vector3 newVector = new Vector3(0,0,0);

// newVector = Vector3.Cross(myVector,myVector2);

// Console.WriteLine(newVector.x);
// Console.WriteLine(newVector.y);
// Console.WriteLine(newVector.z);

// Console.WriteLine(Vector3.Normalize(newVector).x);
// Console.WriteLine(Vector3.Normalize(newVector).y);
// Console.WriteLine(Vector3.Normalize(newVector).z);

// Console.WriteLine(Vector3.Angle(myVector,myVector2));

// Vector3 testVector1 = new Vector3(0,1,0);
// Vector3 testVector2 = new Vector3(1,1,1);

// Vector3 result = Vector3.Scale(Vector3.Substract(testVector2,testVector1),Vector3.Forward);

// Console.WriteLine(result.x);
// Console.WriteLine(result.y);
// Console.WriteLine(result.z);

Matrix4x4 matrix = new Matrix4x4();

matrix[0,0] = 2;

Console.WriteLine(Matrix4x4.Identity()[0,0]);