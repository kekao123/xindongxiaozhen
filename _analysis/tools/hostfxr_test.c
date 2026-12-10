// Pre-flight harness: replays what MelonLoader.Bootstrap's Dotnet.cs does, with optional parameters
// (hostfxr_initialize_parameters{size, host_path, dotnet_root}) so we can prove the dotnet_root mechanism works.
#include <windows.h>
#include <stdio.h>

typedef int (__cdecl *init_fn)(const wchar_t*, void*, void**);
typedef int (__cdecl *getdel_fn)(void*, int, void**);
typedef int (__cdecl *lagfp_fn)(const wchar_t*, const wchar_t*, const wchar_t*, const void*, void*, void**);

typedef struct
{
    size_t size;
    const wchar_t* host_path;
    const wchar_t* dotnet_root;
} hostfxr_initialize_parameters_t;

int wmain(int argc, wchar_t** argv)
{
    // argv: hostfxr.dll runtimeconfig.json NativeHost.dll [dotnet_root] [host_path]
    if (argc < 4) { wprintf(L"usage: hostfxr_test <hostfxr.dll> <runtimeconfig.json> <NativeHost.dll> [dotnet_root] [host_path]\n"); return 9; }
    HMODULE h = LoadLibraryW(argv[1]);
    if (!h) { wprintf(L"LoadLibrary(%ls) failed: %lu\n", argv[1], GetLastError()); return 1; }
    init_fn init = (init_fn)GetProcAddress(h, "hostfxr_initialize_for_runtime_config");
    getdel_fn getdel = (getdel_fn)GetProcAddress(h, "hostfxr_get_runtime_delegate");
    if (!init || !getdel) { wprintf(L"GetProcAddress failed\n"); return 1; }

    hostfxr_initialize_parameters_t params;
    void* params_ptr = NULL;
    if (argc >= 5) {
        params.size = sizeof(params);
        params.host_path = (argc >= 6) ? argv[5] : NULL;
        params.dotnet_root = argv[4];
        params_ptr = &params;
        wprintf(L"using parameters: dotnet_root=%ls host_path=%ls\n", params.dotnet_root, params.host_path ? params.host_path : L"(null)");
    } else {
        wprintf(L"using parameters: (none)  DOTNET_ROOT env=%ls\n", _wgetenv(L"DOTNET_ROOT") ? _wgetenv(L"DOTNET_ROOT") : L"(unset)");
    }

    void* ctx = NULL;
    int st = init(argv[2], params_ptr, &ctx);
    wprintf(L"hostfxr_initialize_for_runtime_config status=0x%08X ctx=%p\n", st, ctx);
    if (st != 0) return 2;

    void* lagfp = NULL;
    st = getdel(ctx, 5 /* hdt_load_assembly_and_get_function_pointer */, &lagfp);
    wprintf(L"hostfxr_get_runtime_delegate status=0x%08X fn=%p\n", st, lagfp);
    if (st != 0 || !lagfp) return 3;

    void* fp = NULL;
    st = ((lagfp_fn)lagfp)(argv[3], L"MelonLoader.NativeHost.NativeEntryPoint, MelonLoader.NativeHost", L"NativeEntry", (const void*)-1, NULL, &fp);
    wprintf(L"load_assembly_and_get_function_pointer status=0x%08X entry=%p\n", st, fp);
    return st != 0 ? 4 : 0;
}
