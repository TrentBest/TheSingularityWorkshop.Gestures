using System.Numerics;

namespace TheSingularityWorkshop.Gestures;

/// <summary>A simple spatial target volume expressed in metres in one named frame.</summary>
public sealed class SpatialTargetRegion
{
    private SpatialTargetRegion(SpatialTargetShape shape, Vector3 centerMeters, Vector3 halfExtentsMeters, float radiusMeters)
    {
        Shape = shape;
        CenterMeters = centerMeters;
        HalfExtentsMeters = halfExtentsMeters;
        RadiusMeters = radiusMeters;
    }

    /// <summary>Target geometry.</summary>
    public SpatialTargetShape Shape { get; }

    /// <summary>Center of the target volume in metres.</summary>
    public Vector3 CenterMeters { get; }

    /// <summary>Half-extents for an axis-aligned box; zero for a sphere.</summary>
    public Vector3 HalfExtentsMeters { get; }

    /// <summary>Radius for a sphere; zero for an axis-aligned box.</summary>
    public float RadiusMeters { get; }

    /// <summary>Creates a spherical target with a finite positive radius.</summary>
    public static SpatialTargetRegion Sphere(Vector3 centerMeters, float radiusMeters)
    {
        ValidateFinite(centerMeters, nameof(centerMeters));
        if (!float.IsFinite(radiusMeters) || radiusMeters <= 0f)
            throw new ArgumentOutOfRangeException(nameof(radiusMeters), "Sphere radius must be finite and positive.");
        return new SpatialTargetRegion(SpatialTargetShape.Sphere, centerMeters, Vector3.Zero, radiusMeters);
    }

    /// <summary>Creates an axis-aligned box with finite positive half-extents.</summary>
    public static SpatialTargetRegion AxisAlignedBox(Vector3 centerMeters, Vector3 halfExtentsMeters)
    {
        ValidateFinite(centerMeters, nameof(centerMeters));
        ValidateFinite(halfExtentsMeters, nameof(halfExtentsMeters));
        if (halfExtentsMeters.X <= 0f || halfExtentsMeters.Y <= 0f || halfExtentsMeters.Z <= 0f)
            throw new ArgumentOutOfRangeException(nameof(halfExtentsMeters), "Every box half-extent must be positive.");
        return new SpatialTargetRegion(SpatialTargetShape.AxisAlignedBox, centerMeters, halfExtentsMeters, 0f);
    }

    internal bool Contains(Vector3 positionMeters, float toleranceMeters)
    {
        var dx = (double)positionMeters.X - CenterMeters.X;
        var dy = (double)positionMeters.Y - CenterMeters.Y;
        var dz = (double)positionMeters.Z - CenterMeters.Z;
        var tolerance = (double)toleranceMeters;

        return Shape switch
        {
            SpatialTargetShape.Sphere =>
                dx * dx + dy * dy + dz * dz <= Square((double)RadiusMeters + tolerance),
            SpatialTargetShape.AxisAlignedBox =>
                Math.Abs(dx) <= HalfExtentsMeters.X + tolerance &&
                Math.Abs(dy) <= HalfExtentsMeters.Y + tolerance &&
                Math.Abs(dz) <= HalfExtentsMeters.Z + tolerance,
            _ => false
        };
    }

    private static double Square(double value) => value * value;

    private static void ValidateFinite(Vector3 value, string parameterName)
    {
        if (!float.IsFinite(value.X) || !float.IsFinite(value.Y) || !float.IsFinite(value.Z))
            throw new ArgumentOutOfRangeException(parameterName, "Vector components must be finite.");
    }
}

/// <summary>Supported target-region geometries for the initial deterministic evaluator.</summary>
public enum SpatialTargetShape
{
    /// <summary>A sphere expanded radially by the declared tolerance.</summary>
    Sphere,
    /// <summary>An axis-aligned box expanded equally along each axis by the declared tolerance.</summary>
    AxisAlignedBox
}
