// SimpleCalculator.h : CSimpleCalculator の宣言

#pragma once
#include "resource.h"       // メイン シンボル



#include "SimpleCom32_i.h"



#if defined(_WIN32_WCE) && !defined(_CE_DCOM) && !defined(_CE_ALLOW_SINGLE_THREADED_OBJECTS_IN_MTA)
#error "DCOM の完全サポートを含んでいない Windows Mobile プラットフォームのような Windows CE プラットフォームでは、単一スレッド COM オブジェクトは正しくサポートされていません。ATL が単一スレッド COM オブジェクトの作成をサポートすること、およびその単一スレッド COM オブジェクトの実装の使用を許可することを強制するには、_CE_ALLOW_SINGLE_THREADED_OBJECTS_IN_MTA を定義してください。ご使用の rgs ファイルのスレッド モデルは 'Free' に設定されており、DCOM Windows CE 以外のプラットフォームでサポートされる唯一のスレッド モデルと設定されていました。"
#endif

using namespace ATL;


// CSimpleCalculator

class ATL_NO_VTABLE CSimpleCalculator :
	public CComObjectRootEx<CComSingleThreadModel>,
	public CComCoClass<CSimpleCalculator, &CLSID_SimpleCalculator>,
	public IDispatchImpl<ISimpleCalculator, &IID_ISimpleCalculator, &LIBID_SimpleCom32Lib, /*wMajor =*/ 1, /*wMinor =*/ 0>
{
public:
	STDMETHOD(Add)(LONG a, LONG b, LONG* result);

	CSimpleCalculator()
	{
	}

DECLARE_REGISTRY_RESOURCEID(106)


BEGIN_COM_MAP(CSimpleCalculator)
	COM_INTERFACE_ENTRY(ISimpleCalculator)
	COM_INTERFACE_ENTRY(IDispatch)
END_COM_MAP()



	DECLARE_PROTECT_FINAL_CONSTRUCT()

	HRESULT FinalConstruct()
	{
		return S_OK;
	}

	void FinalRelease()
	{
	}

public:



};

OBJECT_ENTRY_AUTO(__uuidof(SimpleCalculator), CSimpleCalculator)
