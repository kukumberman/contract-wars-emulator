local json = require "json"

if syntaxcheck then return end

if (LaunchMonoDataCollector() == 0) then return end

local function find_console_print_method(param_mono_type)
    local class_id = mono_findClass("", "Console")
    local methods = mono_class_enumMethods(class_id)

    for i = 1, #methods do
        local method = methods[i]
        local method_id = method["method"]
        if (method["name"] == "print") then
            local params = mono_method_get_parameters(method_id)
            if (#params.parameters == 1 and params.parameters[1]["type"] == param_mono_type) then
                return method_id
            end
        end
    end
end

local function get_mono_type(param)
    local type_str = type(param)
    if (type_str == "string") then
        return MONO_TYPE_STRING
    elseif (type_str == "number") then
        return MONO_TYPE_I4
    else
        return nil
    end
end

local function call_console_print(message)
    local mono_type = get_mono_type(message)

    local args = {
        {
            type = monoTypeToVartypeLookup[mono_type],
            value = message,
        }
    }

    if (mono_type == MONO_TYPE_STRING) then
        args[1].type = vtString
    end

    if (mono_type == MONO_TYPE_I4) then
        mono_invoke_method(nil, console_print_int, 0, args)
    elseif (mono_type == MONO_TYPE_STRING) then
        mono_invoke_method(nil, console_print_string, 0, args)
    else
        assert(false, "unknown mono_type")
    end
end

local function call_console_clear()
    local class_id = mono_findClass("", "Console")
    local instance = mono_class_findInstancesOfClassListOnly("", class_id)[1]
    local console_clear = mono_class_findMethod(class_id, "Clear")
    mono_invoke_method(nil, console_clear, instance, {})
end

local console_print_string = find_console_print_method(MONO_TYPE_STRING)
local console_print_int = find_console_print_method(MONO_TYPE_I4)

print(string.format("%x", console_print_string))
print(string.format("%x", console_print_int))

call_console_clear()
call_console_print("hello from lua")
call_console_print(os.date("%Y-%m-%d %H:%M:%S"))
call_console_print(123)
call_console_print(456)
call_console_print(11.22)
call_console_print(77.88)
