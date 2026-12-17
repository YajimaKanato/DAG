"""Build a static Web demo using the console game's Japanese dictionary."""
import json
import os
import re
import shutil
import sys
from pathlib import Path

web = Path(__file__).resolve().parent
source = web.parent / "DAG/Typing/JapaneseRomajiDictionary.cs"
output = Path(sys.argv[1])
pattern = re.compile(r'^\s*new\((.+)\),\s*$', re.MULTILINE)
rows = [json.loads(f"[{line}]") for line in pattern.findall(source.read_text())]
if not rows:
    raise SystemExit("No Japanese romaji mappings found")

# Mirror the Japanese dictionary's single-n rule.
mappings = {kana: candidates for kana, *candidates in rows}
for kana, *candidates in rows:
    combined = ["n" + candidate for candidate in candidates if candidate[0] != "n"]
    if combined:
        mappings.setdefault("ん" + kana, combined)

output.mkdir(parents=True, exist_ok=True)
for filename in ("index.html", "app.css", "app.mjs", "graph.mjs"):
    shutil.copyfile(web / filename, output / filename)

revision = os.environ.get("GITHUB_SHA")
if revision:
    # Keep each deployment's HTML, code, and dictionary on the same version.
    for filename, assets in (
        ("index.html", ("app.css", "app.mjs")),
        ("app.mjs", ("graph.mjs", "dictionary.mjs")),
    ):
        path = output / filename
        contents = path.read_text()
        for asset in assets:
            contents = contents.replace(f"./{asset}", f"./{asset}?v={revision}")
        path.write_text(contents)
(output / "dictionary.mjs").write_text(
    "export default " + json.dumps(mappings, ensure_ascii=False) + ";\n"
)
