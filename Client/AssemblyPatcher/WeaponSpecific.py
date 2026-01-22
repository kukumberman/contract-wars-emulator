from enum import Enum

class WeaponSpecific(Enum):
    any = 0 # 0x0
    storm_trooper = 1 # 0x1
    scout = 4 # 0x4
    sniper = 8 # 0x8
    destroyer = 16 # 0x10
    gunsmith = 32 # 0x20
    careerist = 64 # 0x40
    none = -2147483648 # 0x80000000
