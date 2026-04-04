# StaticFiles

## Overview

This directory contains static files of game content (resources like textures, 3d models, sounds, that are packed to `AssetBundle`) that are lazy downloaded from remote origin.

Previously (**2022-02-12**) I downloaded *all* (at least I think so) static files and this is simple way to re-download (scrape) them all.
At the moment of writing this text (**2026-04-05**) such files have not changed (since game is abandoned) and they are the same (compared with SHA256 checksum)

`generate_curl_bat.py` script is used to create curl config file from existing local directory with files.

Usage:

```
python .\generate_curl_bat.py "D:/cdn" --dir "." --out "urls.txt"
```

```
python .\generate_curl_bat.py "D:/gw-01" --dir "." --out "awards.txt" --cdn "http://gw-01.contractwarsgame.com"
```

and then use such config file as follows:

```
curl --config urls.txt
curl --config awards.txt
```

`awards.txt` contains files that are stored and downloaded from different cdn, such files are defined in `AwardsManager_getAwards.json` and `AwardsManager_getSeasonAwardsPath.json`

Checksum is also could be verified for previous and downloaded directories using following command:

```
7z h -scrcSHA256 <directory>
```
