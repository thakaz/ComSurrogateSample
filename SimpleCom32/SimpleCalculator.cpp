#include "pch.h"
#include "SimpleCalculator.h"

STDMETHODIMP CSimpleCalculator::Add(LONG a, LONG b, LONG* result)
{
    if (result == nullptr)
    {
        return E_POINTER;
    }

    *result = a + b;
    return S_OK;
}