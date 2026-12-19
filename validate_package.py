"""Validate an SSF-R source tree and optional project assets/ZIP. Python 3.9+."""
from pathlib import Path
import argparse
import hashlib
import json
import re
import zipfile

ROOT = Path(__file__).resolve().parent
SRC = ROOT / "SpriteSoundFramework-main"
MANIFEST = "SpriteSoundFramework.dfmod.json"
DLL = "SpriteSoundFramework.dll.bytes"
PROJECT = "Assets/Game/Mods/SSF-Reverberated-1.4.3"
RELEASES = ["Unreleased", "1.4.3 - 2026-12-19", "1.4.2", "1.4.1", "1.4.0", "1.3.9-DEBUG",
            "1.3.8-DEBUG", "1.3.8-RELEASE", "1.3.8", "Earlier work", "1.1"]
GROUPS = ["Added", "Changed", "Deprecated", "Removed", "Fixed", "Security"]


def check(condition, label):
    if not condition:
        raise SystemExit("FAIL " + label)


def text(path):
    return path.read_text(encoding="utf-8-sig")


def data(path):
    return json.loads(text(path))


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def sources(path):
    return {p.name: digest(p) for p in path.glob("*.cs")}


def source_diff(folder, label):
    """Keep missing final newlines explicit so removed and added lines stay separate."""
    import difflib
    lines = []
    for name in sorted(set(sources(folder)) | set(sources(SRC))):
        old = folder / name
        new = SRC / name
        before = text(old).splitlines(True) if old.is_file() else []
        after = text(new).splitlines(True) if new.is_file() else []
        for line in difflib.unified_diff(before, after,
                label + "/" + name if old.is_file() else "/dev/null",
                "1.4.3/" + name if new.is_file() else "/dev/null"):
            lines.append(line if line.endswith("\n") else line + "\n\\ No newline at end of file\n")
    return "".join(lines)


def changelog(write=False):
    md = text(ROOT / "CHANGELOG.md")
    check(md.startswith("# Changelog\n") and "**Target" not in md, "release heading")
    check(re.findall(r"^## (.*)$", md, re.M) == RELEASES, "version coverage and order")
    entries = []
    for section in md.split("\n## ")[1:]:
        version = section.splitlines()[0]
        if version == "Unreleased" and not section.partition("\n")[2].strip():
            continue
        categories = re.findall(r"^### (.*)$", section, re.M)
        check(categories and categories == [g for g in GROUPS if g in categories], version)
        label = "Between 1.1 and 1.3.8" if version == "Earlier work" else version.split(" - ")[0]
        for block in section.split("\n### ")[1:]:
            group = block.splitlines()[0]
            bullets = re.findall(r"^- (.+)$", block, re.M)
            check(bullets, version + " empty " + group)
            entries.extend(f"{label} - {group} - {item}" for item in bullets)
    check(len(entries) == len(set(entries)) == len(re.findall(r"^- ", md, re.M)), "bullet coverage")
    exports = {"CHANGELOG.txt": md, "CHANGELOG-Nexus-1.1-to-1.4.3.txt": "\n".join(entries) + "\n"}
    guide = text(ROOT / "README.md").replace("**", "").replace(chr(96), "")
    plain = re.sub(r"\[([^\]]+)\]\(([^)]+)\)", r"\1 (\2)", guide)
    exports["README.txt"] = re.sub(r"^#{1,6} ", "", plain, flags=re.M)
    for name, content in exports.items():
        if write:
            (ROOT / name).write_bytes(content.encode("utf-8"))
        check(text(ROOT / name) == content, name)
    print("PASS changelog and synchronized exports,", len(entries), "entries")


def documents():
    for page in ROOT.rglob("*.md"):
        body = text(page)
        for link in re.findall(r"\]\(([^)]+)\)", body):
            if link.startswith(("https://", "http://")):
                continue
            file, _, anchor = link.partition("#")
            target = (page.parent / file).resolve() if file else page
            check(ROOT in target.parents and target.is_file(), f"{page.name} {link}")
            if anchor:
                ids = [re.sub(r"[^\w -]", "", h.lower()).replace(" ", "-")
                       for h in re.findall(r"^#+ (.+)$", text(target), re.M)]
                check(anchor in ids, link)
    print("PASS internal Markdown links and anchors")


def release_checks(args):
    records = ROOT / "ValidationRecords"
    evidence = data(records / "Release-Builds.json")
    builds = evidence["builds"]
    check(evidence["version"] + " - " + evidence["finalized"] == RELEASES[1], "release date")
    check(set(builds) == {"StandaloneWindows", "StandaloneOSX", "StandaloneLinux64"}, "targets")
    check(len({item["assemblySHA256"] for item in builds.values()}) == 1, "shared SSF assembly")
    filename = evidence["file"]
    check(filename == "sprite sound framework - reverberated.dfmod", "mod name")
    # Keep recorded Mono skips separate from both desktop tests and the player report.
    lines = [line for p in records.rglob("*.txt") for line in text(p).splitlines()]
    check(sum(line.startswith("PASS ") for line in lines) == 127 and
          sum(line.startswith("SKIP ") for line in lines) == 2 and
          not any(line.startswith("FAIL ") for line in lines), "test record totals")
    report = text(records / "Barum-1.4.3.md")
    check(all(k in report for k in ("binding=accepted extras=1", "stage=ready hooks-retained=true",
              "2.2.2.0", "2.4.2.0", "2026-12-14", "Player.log")), "gameplay evidence")
    print("PASS release records, 127 passes and 2 skips")
    for target, item in builds.items():
        if args.builds:
            path = args.builds / target / filename
            check(path.stat().st_size == item["bytes"] and digest(path) == item["sha256"], target)
        if args.packages:
            path = args.packages / ("SSF-Reverberated-1.4.3-" + target[len("Standalone"):] + ".zip")
            with zipfile.ZipFile(path) as z:
                check(sorted(z.namelist()) == sorted(["LICENSE", "README.txt", filename])
                      and z.testzip() is None, "player files " + target)
                check(z.read("LICENSE") == (SRC / "LICENSE").read_bytes() and
                      z.read("README.txt") == (ROOT / "PLAYER-README.txt").read_bytes(), "player guide and license")
                check(z.getinfo(filename).file_size == item["bytes"] and
                      hashlib.sha256(z.read(filename)).hexdigest() == item["sha256"], "player mod " + target)
        if args.builds or args.packages:
            print("PASS", target, item["sha256"])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("baseline", "original", "project", "archive", "packages", "builds"):
        parser.add_argument("--" + name, type=Path)
    parser.add_argument("--sync", action="store_true", help="Regenerate the README and changelog text exports first")
    args = parser.parse_args()
    record = data(ROOT / "baseline.json")
    old = record["source142"]
    current = sources(SRC)
    if args.baseline:
        check(sources(args.baseline) == old, "all final 1.4.2 source hashes")
        check(source_diff(args.baseline, "1.4.2") == text(ROOT / "History/1.4.2-to-1.4.3.diff"), "1.4.2 comparison")
        print("PASS supplied final 1.4.2 baseline")
    if args.original:
        check(sources(args.original) == record["source11"], "all original 1.1 hashes")
        check(source_diff(args.original, "1.1") == text(ROOT / "History/1.1-to-1.4.3.diff"), "1.1 comparison")
        print("PASS supplied original 1.1 baseline")
    check(len(current) == 10 and current.keys() == old.keys(), "source set")
    check(current == data(ROOT / "source-hashes.json"), "current source hashes")
    changed = {name for name in current if current[name] != old[name]}
    check(changed == {"SpriteSoundHarmonyBootstrap.cs", "SpriteSound_NPCFRPatch.cs"}, "scope")
    print("PASS two changed source files, eight preserved")
    info = data(SRC / MANIFEST)
    check(info["ModVersion"] == "1.4.3" and all(info[k] == v for k,v in record["identity"].items()), "identity")
    check(info["Dependencies"] == [{"Name":"daggerfall.harmony","IsOptional":False,"IsPeer":False}], "provider")
    check(data(SRC / "modsettings.json") == record["settings"], "installed settings")
    check(info["ModDescription"].startswith("DISCLAIMER: Generative AI was used to create/patch this mod.")
          and "Mods/Logs/SSF" in info["ModDescription"], "description")
    expected = {PROJECT + "/" + SRC.name + "/" + f for f in [*current, "modsettings.json"]}
    check(len(info["Files"]) == len(expected) and set(info["Files"]) == expected, "source manifest")
    logger = text(SRC / "SpriteSoundLog.cs")
    check(all(x in logger for x in ['"Logs", "SSF"', '"ssf.log"', '"ssf-prev.log"']), "logger paths")
    template = data(ROOT / "DeveloperTests/UnityProjectManifest.json")
    paths = {PROJECT + "/Source/" + f for f in current} | {PROJECT + "/" + MANIFEST, PROJECT + "/modsettings.json"}
    check(len(paths) == len(template["Files"]) and set(template["Files"]) == paths
          and template == dict(info, Files=template["Files"]), "Unity source project template")
    if args.project:
        directory = args.project / PROJECT
        built = data(directory / MANIFEST)
        check(data(directory / "modsettings.json") == record["settings"], "project settings")
        if built == template:
            check(sources(directory / "Source") == current, "project source hashes")
            check(not any(p.name.lower().startswith("0harmony.") for p in directory.rglob("*")),
                  "Harmony must stay outside the mod directory")
            print("PASS Unity source project manifest, settings and all ten source files")
        else:
            check(built == dict(info, Files=[PROJECT + "/" + DLL, PROJECT + "/modsettings.json"]), "generated manifest")
            check({p.relative_to(directory).as_posix() for p in directory.rglob("*") if p.is_file()
                   and p.suffix != ".meta"} == {DLL, MANIFEST, "modsettings.json"}, "project asset set")
            check((directory / DLL).read_bytes()[:2] == b"MZ", "compiled assembly")
            print("PASS Unity project assets. DLL SHA-256", digest(directory / DLL))
    release_checks(args)
    changelog(args.sync)
    documents()
    files = {}
    for p in ROOT.rglob("*"):
        if not p.is_file():
            continue
        name = p.relative_to(ROOT)
        if name.parts[:2] == ("DeveloperTests", "TestResults") or "__pycache__" in name.parts:
            continue  # local test outputs must never enter the ZIP
        check(p.suffix.lower() in {".md",".txt",".cs",".meta",".diff",".py",".json",".ps1"}
              or p.name == "LICENSE", "unexpected package file " + str(name))
        check(p.name.lower() not in {"player.log","ssf.log","mods.json"}, "private file")
        body = text(p)
        check(not re.search(r"(?i)([a-z]:[/\\]+users[/\\]|/home/[a-z0-9_.-]+/)",body), "private path " + str(name))
        if name.parts[0] != "History" and p.suffix in {".md",".txt",".cs",".json",".ps1"}:
            check(not re.search(r"SSF/Logs|SSF(?:-prev)?\.log", body), "obsolete path " + str(name))
        files[name.as_posix()] = p
    if args.archive:
        with zipfile.ZipFile(args.archive) as archive:
            check(len(archive.namelist()) == len(files) and set(archive.namelist()) == set(files),
                  "archive entries and duplicates")
            check(archive.testzip() is None, "zip CRC")
            for name, p in files.items():
                check(archive.read(name) == p.read_bytes(), "archive content " + name)
        print("PASS exact ZIP file set and byte comparison")
    print("PASS metadata, paths and", len(files), "source package files")


if __name__ == "__main__":
    main()
