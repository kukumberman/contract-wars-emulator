# ce_lua

## Overview

Main purpose of this project is to research about **Mono Features** and how to call in-game functions using `lua`.

Tested in **Cheat Engine 7.6**

**json** library is used for debugging purposes (https://github.com/rxi/json.lua). Download `json.lua` and put in folder where `Cheat Engine` is installed

## Usage
- Open window via `Table` - `Show Cheat Table Lua Script` or press  <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>L</kbd>
- Paste all script contents and click `Execute script`
- Open in-game console and see logs

> [!WARNING] 
> Duplicate messages are not shown in console, that's how game works

## Showcase

```lua
call_console_clear()
call_console_print("hello from lua")
call_console_print(os.date("%Y-%m-%d %H:%M:%S"))
call_console_print(123)
call_console_print(456)
call_console_print(11.22)
call_console_print(77.88)
```

![](.github/console.png)
