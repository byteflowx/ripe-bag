namespace App.Scripts.Engine.Time
{
    public sealed class UnityTimeService : IUnityTimeService
    {
        public float RealtimeSinceStartup => UnityEngine.Time.realtimeSinceStartup;
    }
}
