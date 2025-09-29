using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public static class CustomPhysics
{
    public static Vector3 ClosestPoint(Vector3 position, Collider collider)
    {
        if (collider is BoxCollider boxCollider)
        {
            return ClosestPointOnBox(position, boxCollider);
        }
        else if (collider is SphereCollider sphereCollider)
        {
            return ClosestPointOnSphere(position, sphereCollider);
        }
        else if (collider is CapsuleCollider capsuleCollider)
        {
            return ClosestPointOnCapsule(position, capsuleCollider);
        }

        // Add more collider types if needed
        return position;
    }

    private static Vector3 ClosestPointOnBox(Vector3 position, BoxCollider boxCollider)
    {
        // Transform the position to local space
        Vector3 localPos = boxCollider.transform.InverseTransformPoint(position) - boxCollider.center;
        Vector3 halfExtents = boxCollider.size / 2;

        // Clamp the local position to the box's extents
        Vector3 clampedLocalPos = Vector3.Max(Vector3.Min(localPos, halfExtents), -halfExtents);

        // Transform the clamped position back to world space
        return boxCollider.transform.TransformPoint(clampedLocalPos + boxCollider.center);
    }

    private static Vector3 ClosestPointOnSphere(Vector3 position, SphereCollider sphereCollider)
    {
        Vector3 center = sphereCollider.transform.position + sphereCollider.center;
        float radius = sphereCollider.radius * Mathf.Max(sphereCollider.transform.lossyScale.x, Mathf.Max(sphereCollider.transform.lossyScale.y, sphereCollider.transform.lossyScale.z));

        Vector3 direction = (position - center);
        float distance = direction.magnitude;

        // If the point is inside the sphere, return the point itself
        if (distance <= radius)
        {
            return position;
        }

        // Otherwise, calculate the closest point on the sphere's surface
        direction.Normalize();
        return center + direction * radius;
    }

    private static Vector3 ClosestPointOnCapsule(Vector3 position, CapsuleCollider capsuleCollider)
    {
        // Get the center and radius of the capsule in world space
        Vector3 center = capsuleCollider.transform.TransformPoint(capsuleCollider.center);
        float radius = capsuleCollider.radius * Mathf.Max(
            capsuleCollider.transform.lossyScale.x,
            Mathf.Max(capsuleCollider.transform.lossyScale.y, capsuleCollider.transform.lossyScale.z)
        );
        float height = capsuleCollider.height * capsuleCollider.transform.lossyScale.y - 2 * radius;

        // Compute the direction and length of the capsule's axis
        Vector3 axisDirection = Vector3.up;
        switch (capsuleCollider.direction)
        {
            case 0: axisDirection = Vector3.right; break;
            case 1: axisDirection = Vector3.up; break;
            case 2: axisDirection = Vector3.forward; break;
        }

        Vector3 point1 = center + axisDirection * (height / 2);
        Vector3 point2 = center - axisDirection * (height / 2);

        // Find the closest point on the capsule's cylindrical section
        Vector3 closestPointOnLine = ClosestPointOnLineSegment(point1, point2, position);
        Vector3 direction = (position - closestPointOnLine).normalized;

        // Return the closest point on the capsule's surface
        return closestPointOnLine + direction * radius;
    }

    public static Vector3 ClosestPointOnLineSegment(Vector3 a, Vector3 b, Vector3 point)
    {
        Vector3 ab = b - a;
        float t = Vector3.Dot(point - a, ab) / ab.sqrMagnitude;
        t = Mathf.Clamp01(t);
        return a + t * ab;
    }

    public static Vector3 MoveTowards(Vector3 current, Vector3 target, float maxDistanceDelta)
    {
        // Calculate the difference vector
        Vector3 toVector = target - current;

        // Calculate the distance between the vectors
        float distance = toVector.magnitude;

        // If the distance is less than or equal to the maximum delta, return the target vector
        if (distance <= maxDistanceDelta || distance == 0f)
        {
            return target;
        }

        // Calculate the move vector
        return current + toVector.normalized * maxDistanceDelta;
    }

    public static float MoveTowards(float current, float target, float maxDelta)
    {
        if (Mathf.Abs(target - current) <= maxDelta)
        {
            return target;
        }
        return current + Mathf.Sign(target - current) * maxDelta;
    }

    public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime, float maxSpeed, float deltaTime)
    {
        smoothTime = Mathf.Max(0.0001f, smoothTime);
        float omega = 2.0f / smoothTime;

        float x = omega * deltaTime;
        float exp = 1.0f / (1.0f + x + 0.48f * x * x + 0.235f * x * x * x);

        Vector3 change = current - target;
        Vector3 originalTo = target;

        // Clamp maximum speed
        float maxChange = maxSpeed * smoothTime;
        if (change.magnitude > maxChange)
        {
            change = change.normalized * maxChange;
        }
        target = current - change;

        Vector3 temp = (currentVelocity + omega * change) * deltaTime;
        currentVelocity = (currentVelocity - omega * temp) * exp;

        Vector3 output = target + (change + temp) * exp;

        // Prevent overshooting
        if (Vector3.Dot(originalTo - current, output - originalTo) > 0)
        {
            output = originalTo;
            currentVelocity = (output - originalTo) / deltaTime;
        }

        return output;
    }

    public static Quaternion Lerp(Quaternion a, Quaternion b, float t)
    {
        // Linearly interpolate the components
        Quaternion result = new Quaternion(
            Mathf.Lerp(a.x, b.x, t),
            Mathf.Lerp(a.y, b.y, t),
            Mathf.Lerp(a.z, b.z, t),
            Mathf.Lerp(a.w, b.w, t)
        );

        // Normalize the result
        result = result.normalized;

        return result;
    }

    public static Vector3 Lerp(Vector3 a, Vector3 b, float t)
    {
        return a + (b - a) * t;
    }

    public static float LerpAngle(float from, float to, float t)
    {
        // Wrap the angles to the range [0, 360]
        from = Wrap(from, 0, 360);
        to = Wrap(to, 0, 360);

        // Calculate the difference
        float delta = to - from;

        // If the difference is larger than 180 degrees, take the shorter path
        if (delta > 180)
        {
            delta -= 360;
        }
        else if (delta < -180)
        {
            delta += 360;
        }

        // Interpolate
        return from + delta * t;
    }
    public static float Wrap(float num, float min, float max)
    {
        num = num % max;
        if (num < min)
        {
            num += max;
        }
        return num;
    }

    
    public static Quaternion RotateTowards(Quaternion current, Quaternion target, float maxDegreesDelta)
    {
        // Calculate the angle between the current and target rotations
        float angleDifference = Quaternion.Angle(current, target);

        // Determine the amount to rotate
        float t = Mathf.Min(1.0f, maxDegreesDelta / angleDifference);

        // Perform spherical linear interpolation
        return Quaternion.Slerp(current, target, t);
    }

    public static Quaternion LookRotation(Vector3 forward, Vector3 up)
    {
        forward = forward.normalized;
        Vector3 right = Vector3.Cross(up, forward).normalized;
        up = Vector3.Cross(forward, right).normalized;

        // Create a 3x3 rotation matrix
        Matrix4x4 rotationMatrix = new Matrix4x4();
        rotationMatrix.SetColumn(0, right);
        rotationMatrix.SetColumn(1, up);
        rotationMatrix.SetColumn(2, forward);
        rotationMatrix.SetColumn(3, new Vector4(0, 0, 0, 1));

        // Convert the matrix to a quaternion
        Quaternion rotation = QuaternionFromMatrix(rotationMatrix);

        return rotation;
    }

    public static Quaternion LookRotation(Vector3 forward)
    {
        return LookRotation(forward, Vector3.up);
    }

    private static Quaternion QuaternionFromMatrix(Matrix4x4 m)
    {
        Quaternion q = new Quaternion();
        q.w = Mathf.Sqrt(Mathf.Max(0, 1 + m[0, 0] + m[1, 1] + m[2, 2])) / 2;
        q.x = Mathf.Sqrt(Mathf.Max(0, 1 + m[0, 0] - m[1, 1] - m[2, 2])) / 2;
        q.y = Mathf.Sqrt(Mathf.Max(0, 1 - m[0, 0] + m[1, 1] - m[2, 2])) / 2;
        q.z = Mathf.Sqrt(Mathf.Max(0, 1 - m[0, 0] - m[1, 1] + m[2, 2])) / 2;
        q.x *= Mathf.Sign(q.x * (m[2, 1] - m[1, 2]));
        q.y *= Mathf.Sign(q.y * (m[0, 2] - m[2, 0]));
        q.z *= Mathf.Sign(q.z * (m[1, 0] - m[0, 1]));
        return q;
    }


    public static Quaternion FromToRotation(Vector3 fromDirection, Vector3 toDirection)
    {
        fromDirection.Normalize();
        toDirection.Normalize();

        float dot = Vector3.Dot(fromDirection, toDirection);
        if (dot >= 1.0f)
        {
            return Quaternion.identity;
        }
        if (dot <= -1.0f)
        {
            Vector3 orthogonal = Vector3.Cross(Vector3.right, fromDirection);
            if (orthogonal.magnitude == 0)
            {
                orthogonal = Vector3.Cross(Vector3.up, fromDirection);
            }
            orthogonal.Normalize();
            return Quaternion.AngleAxis(180, orthogonal);
        }

        Vector3 axis = Vector3.Cross(fromDirection, toDirection).normalized;
        float angle = Mathf.Acos(dot) * Mathf.Rad2Deg;
        return Quaternion.AngleAxis(angle, axis);
    }

    public static Vector3 ProjectOnPlane(Vector3 vector, Vector3 planeNormal)
    {
        // Normalize the plane normal
        planeNormal = planeNormal.normalized;

        // Calculate the dot product of the vector and the plane normal
        float dotProduct = Vector3.Dot(vector, planeNormal);

        // Calculate the projection
        Vector3 projection = vector - dotProduct * planeNormal;

        return projection;
    }
}
