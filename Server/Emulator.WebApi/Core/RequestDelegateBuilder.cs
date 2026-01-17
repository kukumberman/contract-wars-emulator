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

    public IReadOnlyDictionary<Type, RequestDelegate> BuildDictionary(IReadOnlyList<Type> types)
    {
        var dict = new Dictionary<Type, RequestDelegate>();

        foreach (var type in types)
        {
            dict.Add(type, CreateRequestDelegate(type));
        }

        return dict;
    }

    public RequestDelegate CreateRequestDelegate(Type type)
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

    public Func<HttpContext, Task<IResult>> CreateCallback(
        string queryParamName,
        IReadOnlyList<Type> types
    )
    {
        var dict = BuildDictionary(types);
        return EmulatedRouteHandler.Create(queryParamName, dict);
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
