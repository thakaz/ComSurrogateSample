// dllmain.h : モジュール クラスの宣言です。

class CSimpleCom32Module : public ATL::CAtlDllModuleT< CSimpleCom32Module >
{
public :
	DECLARE_LIBID(LIBID_SimpleCom32Lib)
	DECLARE_REGISTRY_APPID_RESOURCEID(IDR_SIMPLECOM32, "{9c345adb-1c78-4493-afa5-e6c50810de25}")
};

extern class CSimpleCom32Module _AtlModule;
