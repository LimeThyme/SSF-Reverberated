"""Package verified SSF 1.4.3 outputs in a new folder. Run with Python 3.9+."""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess
import sys
import zipfile

ROOT = Path(__file__).resolve().parent
PREFIX = "SSF-Reverberated-1.4.3-"


def archive(path, items):
    with zipfile.ZipFile(path, "x", compression=zipfile.ZIP_DEFLATED) as z:
        for name, source in sorted(items.items()):
            entry = zipfile.ZipInfo(name, (2026, 12, 19, 0, 0, 0))
            entry.create_system = 3
            entry.external_attr = 0o100644 << 16
            z.writestr(entry, source.read_bytes(), compress_type=zipfile.ZIP_DEFLATED)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("builds", type=Path)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    output = args.output.resolve()
    if output == ROOT or ROOT in output.parents or output.exists():
        parser.error("Choose a new directory outside the source tree.")
    verify = [sys.executable, str(ROOT / "validate_package.py"), "--builds", str(args.builds)]
    subprocess.run(verify, check=True)
    record = json.loads((ROOT / "ValidationRecords/Release-Builds.json").read_text(encoding="utf8"))
    sources = {}
    for path in ROOT.rglob("*"):
        relative = path.relative_to(ROOT)
        if path.is_symlink() or any(x in relative.parts for x in ("TestResults", "__pycache__", ".git")):
            parser.error("Use a clean source tree without temporary files or links.")
        if path.is_file():
            sources[relative.as_posix()] = path
    output.mkdir(parents=True)
    source_zip = output / (PREFIX + "Source.zip")
    archive(source_zip, sources)
    for target in record["builds"]:
        label = target[len("Standalone"):]
        archive(output / (PREFIX + label + ".zip"), {
            record["file"]: args.builds / target / record["file"],
            "README.txt": ROOT / "PLAYER-README.txt",
            "LICENSE": ROOT / "SpriteSoundFramework-main/LICENSE",
        })
    subprocess.run(verify + ["--archive", str(source_zip), "--packages", str(output)], check=True)
    checksums = "".join(hashlib.sha256(p.read_bytes()).hexdigest() + "  " + p.name + "\n"
                        for p in sorted(output.glob("*.zip")))
    (output / "SHA256SUMS.txt").write_bytes(checksums.encode("ascii"))


if __name__ == "__main__":
    main()
