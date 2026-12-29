using Godot;
namespace ScrollsAndSlots;

// Every script here means this class when it writes GD, because a name in our own namespace wins over `using Godot`.
// It passes each call to the engine and adds one thing: a shader, once loaded, stays in memory.
//
// A shader that nothing holds is handed to the garbage collector. If a cast asks for the same shader in the moment it is
// being collected, Godot 4.6 fails with "Handle is not initialized". Holding it here means that moment never comes.
// Load shaders through GD, never through Godot.GD or ResourceLoader. Add a line here to use another GD call.
static class GD
{
    static readonly System.Collections.Concurrent.ConcurrentDictionary<string,Shader> shaders=new();
    public static T Load<T>(string path) where T:class
    {
        if(typeof(T)!=typeof(Shader))return Godot.GD.Load<T>(path);
        if(shaders.TryGetValue(path,out var kept)&&GodotObject.IsInstanceValid(kept))return (T)(object)kept;
        var fresh=Godot.GD.Load<Shader>(path);
        if(fresh!=null)shaders[path]=fresh;
        return (T)(object)fresh!;
    }
    // On leaving the game, with the other caches.
    public static void ReleaseShaders()=>shaders.Clear();
    public static void Print(string what)=>Godot.GD.Print(what);
    public static void Print(params object[] what)=>Godot.GD.Print(what);
    public static void PrintErr(string what)=>Godot.GD.PrintErr(what);
    public static void PrintErr(params object[] what)=>Godot.GD.PrintErr(what);
    public static void PushWarning(string message)=>Godot.GD.PushWarning(message);
    public static void PushWarning(params object[] what)=>Godot.GD.PushWarning(what);
    public static void PushError(string message)=>Godot.GD.PushError(message);
    public static void PushError(params object[] what)=>Godot.GD.PushError(what);
    public static float Randf()=>Godot.GD.Randf();
}
