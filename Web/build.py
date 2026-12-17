"""Build a static Web demo using the console game's Japanese dictionary."""
import json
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
(output / "dictionary.mjs").write_text(
    "export default " + json.dumps(mappings, ensure_ascii=False) + ";\n"
)
