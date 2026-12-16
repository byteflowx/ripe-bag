#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace App.Scripts.Engine.Web
{
    public static class WebPage
    {
        public static void Reload()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            JS_WebPage_Reload();
#endif
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void JS_WebPage_Reload();
#endif
    }
}
