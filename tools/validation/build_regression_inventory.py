"""Inventory historical receipts and all managed test projects without inferring coverage."""
import hashlib
import json
from pathlib import Path
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[2]


def text_sha256(path):
    """Review identity is independent of Git's platform line-ending conversion."""
    return hashlib.sha256(path.read_text(encoding="utf-8-sig").encode("utf-8")).hexdigest().upper()


def build_inventory():
    records = []
    review_file = ROOT / "docs/development/regression-coverage-review.json"
    reviews = json.loads(review_file.read_text(encoding="utf-8"))["cases"] if review_file.exists() else []
    for path in sorted((ROOT / "docs").rglob("*")):
        if path.is_file() and "validation" in path.name.lower() and path.suffix.lower() in (".json", ".md"):
            records.append({
                "artifact": path.relative_to(ROOT).as_posix(),
                "sha256": text_sha256(path),
                "coverageReview": "pending",
                "automatedCases": [],
            })
            for review in reviews:
                if review["receipt"] != records[-1]["artifact"]:
                    continue
                source = ROOT / review["testSource"]
                if (records[-1]["sha256"] == review["receiptSha256"] and source.is_file()
                        and text_sha256(source) == review["testSourceSha256"]):
                    if records[-1]["coverageReview"] != "review-stale":
                        records[-1]["coverageReview"] = review["coverageReview"]
                    records[-1]["automatedCases"].append(review["id"])
                else:
                    records[-1]["coverageReview"] = "review-stale"
    projects = []
    tests = []
    for project in sorted(ROOT.rglob("*.csproj")):
        if {"bin", "obj", ".git"}.intersection(project.relative_to(ROOT).parts):
            continue
        tree = ET.parse(project)
        if not any(node.tag.split("}")[-1] == "IsTestProject" and node.text == "true" for node in tree.iter()):
            continue
        project_tests = [path.relative_to(ROOT).as_posix() for path in sorted(project.parent.rglob("*Tests.cs"))
                         if not {"bin", "obj"}.intersection(path.relative_to(project.parent).parts)]
        projects.append({"project": project.relative_to(ROOT).as_posix(), "testFileCount": len(project_tests)})
        tests.extend(project_tests)
    return {
        "schema": 2,
        "hashing": "SHA256 of UTF-8 text without BOM and with normalized LF line endings",
        "scope": "Discovery of named historical validation receipts and managed test files; not a completeness claim or semantic coverage proof",
        "command": "pwsh -NoProfile -File tools/Test-Regressions.ps1 -NoRestore",
        "historicalReceiptCount": len(records),
        "managedTestProjectCount": len(projects),
        "managedTestFileCount": len(tests),
        "records": records,
        "managedTestProjects": projects,
        "managedTestFiles": tests,
        "remaining": "Review each receipt and unnamed validation evidence against actual automated assertions; backfill missing functional, visual, audio and original-game cases",
    }


if __name__ == "__main__":
    inventory = build_inventory()
    destination = ROOT / "docs/development/regression-inventory.json"
    destination.write_text(json.dumps(inventory, indent=2) + "\n", encoding="utf-8")
    print(f"Inventoried {inventory['historicalReceiptCount']} named receipts and "
          f"{inventory['managedTestFileCount']} test files across {inventory['managedTestProjectCount']} projects; "
          "semantic coverage review remains pending.")
