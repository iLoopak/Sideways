#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
using System;
using System.Runtime.InteropServices;
using UnityEngine;

// Driving and the interactive map need responsive input. Allow system idle sleep.
public partial class Drive
{
    const string ObjC = "/usr/lib/libobjc.A.dylib";
    const ulong InteractiveAllowIdleSleep = (0x00FFFFFFUL & ~(1UL << 20)) | 0xFF00000000UL;
    [DllImport(ObjC)] static extern IntPtr objc_getClass(string name);
    [DllImport(ObjC)] static extern IntPtr sel_registerName(string name);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] static extern IntPtr Send(IntPtr obj, IntPtr selector);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] static extern IntPtr StringFromUtf8(IntPtr obj, IntPtr selector, string value);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] static extern IntPtr Begin(IntPtr obj, IntPtr selector, ulong flags, IntPtr reason);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] static extern void End(IntPtr obj, IntPtr selector, IntPtr activity);
    IntPtr processInfo, activity;
    void LateUpdate()
    {
        // The map freezes the simulation but still handles pan, zoom and selection.
        if (!Application.isFocused || (pause && page != Page.Map) || trial.results)
        {
            ReleaseActivity();
            return;
        }
        if (activity != IntPtr.Zero) return;
        processInfo = Send(objc_getClass("NSProcessInfo"), sel_registerName("processInfo"));
        var reason = StringFromUtf8(objc_getClass("NSString"), sel_registerName("stringWithUTF8String:"), "Driving and map navigation");
        activity = Begin(processInfo, sel_registerName("beginActivityWithOptions:reason:"), InteractiveAllowIdleSleep, reason);
        Send(activity, sel_registerName("retain"));
    }
    void ReleaseActivity()
    {
        if (activity == IntPtr.Zero) return;
        End(processInfo, sel_registerName("endActivity:"), activity);
        Send(activity, sel_registerName("release"));
        activity = IntPtr.Zero;
    }
    void OnDisable() => ReleaseActivity();
}
#endif
