namespace D2R.Game.Common
{
    /// <summary>
    /// Converts between Unity's vectors and the <see cref="System.Numerics"/> vectors used by Core.
    /// </summary>
    public static class VectorConversions
    {
        public static System.Numerics.Vector3 ToNumerics(this UnityEngine.Vector3 vector) =>
            new System.Numerics.Vector3(vector.x, vector.y, vector.z);

        public static UnityEngine.Vector3 ToUnity(this System.Numerics.Vector3 vector) =>
            new UnityEngine.Vector3(vector.X, vector.Y, vector.Z);
    }
}
