from typing import Union
import argparse
from pathlib import Path
from urllib.parse import urljoin
from itertools import chain
import json
import sys

CDN_BASE_URL = "https://cdn-01.contractwarsgame.com"


def get_all_files(base_directory: Union[str, Path]):
    base_path = Path(base_directory)
    files = [
        path.relative_to(base_path).as_posix()
        for path in base_path.rglob("*")
        if path.is_file()
    ]
    return files


def curl_config_url_entry(cdn: str, relative_path: str, download_dir: Path):
    output = download_dir / relative_path
    output_path = output.as_posix()
    return [
        f'url = "{urljoin(cdn, relative_path)}"',
        f'output = "{output_path}"',
        "",
    ]


def main():
    parser = argparse.ArgumentParser(description="My first CLI tool")

    parser.add_argument(
        "base_directory", type=str, help="Base directory where all files are located"
    )

    parser.add_argument(
        "--out",
        type=str,
        help="Path where generated curl config file will be saved",
        required=True,
    )

    parser.add_argument(
        "--dir",
        type=str,
        help="Path to directory where downloaded files will be stored, defaults to cwd",
        default=".",
        required=False,
    )

    parser.add_argument(
        "--cdn",
        type=str,
        help=f"Base url for cdn, optional, defaults to '{CDN_BASE_URL}'",
        default=CDN_BASE_URL,
        required=False,
    )

    args = parser.parse_args()

    args_line = repr(sys.argv)
    args_json_str = json.dumps(vars(args))

    base_directory = Path(args.base_directory)
    download_dir = Path(args.dir)
    out_file = Path(args.out)
    cdn = args.cdn

    files = get_all_files(base_directory)

    print(f"Found {len(files)} files in '{base_directory.resolve()}'")

    header = [
        "# This file was generated with following arguments:",
        f"# {args_line}",
        f"# {args_json_str}",
        "",
        f"# Found {len(files)} files",
        "",
        "# Usage:",
        "# `curl -K urls.txt`",
        "# or",
        "# `curl --config urls.txt`",
        "",
        "create-dirs",
        "",
    ]

    lines = header + list(
        chain.from_iterable(
            curl_config_url_entry(cdn, relative_path, download_dir)
            for relative_path in files
        )
    )

    with out_file.open("w") as f:
        lines_with_newline = [line + "\n" for line in lines]
        f.writelines(lines_with_newline)


if __name__ == "__main__":
    main()
