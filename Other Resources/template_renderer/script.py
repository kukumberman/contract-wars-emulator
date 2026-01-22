from pathlib import Path
import json
import os
import csv
from jinja2 import Environment, FileSystemLoader
from enums import Skills, Weapons, WeaponSpecific

ESkills = Skills.Skills
EWeapons = Weapons.Weapons
EWeaponSpecific = WeaponSpecific.WeaponSpecific


def read_json_file(path: str | Path):
    with open(path, "r", encoding="utf-8") as f:
        return json.load(f)


def read_skills_dict(path: str | Path):
    obj = read_json_file(path)
    return {item["type"]: item for item in obj["skills"]}


def read_weapons_dict(path: str | Path):
    obj = read_json_file(path)
    return {item["type"]: item for item in obj["weapons"]}


class App:
    def run(self):
        config_path = Path("../../Server/Emulator.WebApi/json/setting")

        self.skills_en = read_skills_dict(config_path / "getSkillsEn.json")
        self.skills_ru = read_skills_dict(config_path / "getSkillsRu.json")
        self.weapons_en = read_weapons_dict(config_path / "getWeaponsEn.json")
        self.weapons_ru = read_weapons_dict(config_path / "getWeaponsRu.json")

        env = Environment(loader=FileSystemLoader("./templates"), autoescape=True)
        self.template = env.get_template("generic.md")

        skills_rows = [self.create_skill_object(skill) for skill in ESkills]
        weapons_rows = [self.create_weapon_object(weapon) for weapon in EWeapons]

        self.out_path = Path("out")
        os.makedirs(self.out_path, exist_ok=True)

        self.write_template("weapons_output.md", weapons_rows)
        self.write_template("skills_output.md", skills_rows)

        self.write_csv("skills_output.csv", skills_rows)
        self.write_csv("weapons_output.csv", weapons_rows)

    def create_skill_object(self, entry: ESkills):
        type_str = entry.name

        skill_en_data = self.skills_en.get(type_str, {})
        skill_ru_data = self.skills_ru.get(type_str, {})

        class_id = skill_en_data.get("class", "")
        if (class_id == 128):
            class_id = 8

        class_name = EWeaponSpecific(class_id).name if class_id != "" else ""

        return {
            "type": type_str,
            "id": entry.value,
            "name_en": skill_en_data.get("name", ""),
            "function_en": skill_en_data.get("function", ""),
            "bonus_en": skill_en_data.get("bonus", ""),
            "name_ru": skill_ru_data.get("name", ""),
            "function_ru": skill_ru_data.get("function", ""),
            "bonus_ru": skill_ru_data.get("bonus", ""),
            "class_id": class_id,
            "class_name": class_name,
        }

    def create_weapon_object(self, entry: EWeapons):
        type_str = entry.name

        weapon_en_data = self.weapons_en.get(type_str, {})
        weapon_ru_data = self.weapons_ru.get(type_str, {})

        return {
            "type": type_str,
            "id": entry.value,
            "InterfaceName_en": weapon_en_data.get("InterfaceName", ""),
            "Name_en": weapon_en_data.get("Name", ""),
            "ShortName_en": weapon_en_data.get("ShortName", ""),
            "InterfaceName_ru": weapon_ru_data.get("InterfaceName", ""),
            "Name_ru": weapon_ru_data.get("Name", ""),
            "ShortName_ru": weapon_ru_data.get("ShortName", ""),
        }

    def write_template(self, filename: str, data):
        weapons_output = self.template.render(columns=data[0].keys(), rows=data)

        with open(self.out_path / filename, "w", encoding="utf-8") as f:
            f.write(weapons_output)

    def write_csv(self, filename: str, data):
        with open(self.out_path / filename, "w", newline="", encoding="utf-8") as file:
            writer = csv.DictWriter(file, fieldnames=data[0].keys())
            writer.writeheader()
            writer.writerows(data)


if __name__ == "__main__":
    App().run()
