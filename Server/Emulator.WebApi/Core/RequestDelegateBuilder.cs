using System.Linq.Expressions;
using System.Reflection;

namespace Emulator.WebApi.Core;

internal class RequestDelegateBuilder
{
    private readonly RequestDelegateFactoryOptions _requestDelegateFactoryOptions;

    public RequestDelegateBuilder(RequestDelegateFactoryOptions requestDelegateFactoryOptions)
    {
        _requestDelegateFactoryOptions = requestDelegateFactoryOptions;
    }

    public IReadOnlyDictionary<string, RequestDelegate> BuildDictionary(
        IReadOnlyDictionary<string, Type> idToTypeMap
    )
    {
        var dict = new Dictionary<string, RequestDelegate>();

        foreach (var pair in idToTypeMap)
        {
            dict.Add(pair.Key, CreateRequestDelegate(pair.Value));
        }

        return dict;
    }

    private RequestDelegate CreateRequestDelegate(Type type)
    {
        var methodInfo = type.GetMethod("InvokeAsync", BindingFlags.Static | BindingFlags.Public);

        if (methodInfo == null)
        {
            throw new Exception();
        }

        var delegateType = CreateDelegateType(methodInfo);

        var delegateInstance = Delegate.CreateDelegate(delegateType, methodInfo);

        RequestDelegate requestDelegate = RequestDelegateFactory
            .Create(delegateInstance, _requestDelegateFactoryOptions)
            .RequestDelegate;

        return requestDelegate;
    }

    private static Type CreateDelegateType(MethodInfo method)
    {
        var parameterTypes = method.GetParameters().Select(p => p.ParameterType).ToList();

        if (method.ReturnType == typeof(void))
        {
            return Expression.GetActionType(parameterTypes.ToArray());
        }

        parameterTypes.Add(method.ReturnType);
        return Expression.GetFuncType(parameterTypes.ToArray());
    }
}
