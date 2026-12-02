#!/usr/bin/env python3
"""Build a separate best-observed shiny collection from PKHeX-validated V5.5 artifacts.
Strict output is untouched. IV fallback is not a proof of maximum possible IVs."""
import argparse
import csv
import hashlib
import json
import shutil
from collections import Counter, defaultdict
from pathlib import Path

def one(root, name):
    files = list(root.rglob(name))
    if len(files) != 1:
        raise ValueError(f"{name}: expected one file, got {files}")
    return files[0]

def rows(path):
    with path.open(encoding="utf-8-sig", newline="") as stream:
        yield from csv.DictReader(stream, delimiter="\t")

def write(path, data, fields):
    with path.open("w", encoding="utf-8", newline="") as stream:
        out = csv.DictWriter(stream, fieldnames=fields, delimiter="\t", lineterminator="\n")
        out.writeheader()
        out.writerows(data)

def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()

def run(source, output, game):
    if output.exists() and any(output.iterdir()):
        raise ValueError("Output must be empty")
    output.mkdir(parents=True, exist_ok=True)
    report = one(source, "selection.tsv")
    root = report.parent
    selected = {}
    for row in rows(report):
        state = row["Status"]
        if state == "ALTERNATIVE_NOT_PROMOTED":
            continue
        if row["Key"] in selected:
            raise ValueError("Duplicate target: " + row["Key"])
        selected[row["Key"]] = row
    counts = Counter()
    manifest = []
    pending = []
    used = set()
    for key, row in sorted(selected.items()):
        state = row["Status"]
        if state == "UNRESOLVED":
            counts["UNRESOLVED"] += 1
            pending.append(dict(Key=key,Group=row["Group"],Reason="NO_VALID_SHINY_CANDIDATE"))
            continue
        if state not in ("SELECTED", "REVIEW_REQUIRED"):
            raise ValueError("Unknown status: " + state)
        category = "STRICT" if state == "SELECTED" else "IV_FALLBACK"
        if state == "REVIEW_REQUIRED":
            # Only relax raw IV sum relative to the normal baseline.
            # Keep actual recommended nature, original moves, EV/item, level and prior PKHeX validity.
            eligible = (row["OldNature"] == row["PreferredNature"] or row["NewNature"] == row["PreferredNature"]) and (
                row["NewNature"] == row["PreferredNature"] and int(row["NewIV"]) < int(row["OldIV"])
                and row["MovesPreserved"] == "4" and row["BuildPreserved"] == "True"
                and int(row["NewLevel"]) <= int(row["OldLevel"]))
            if not eligible:
                counts["REVIEW_EXCLUDED"] += 1
                pending.append(dict(Key=key,Group=row["Group"],Reason="QUALITY_RESTRICTION_OTHER_THAN_IV"))
                continue
        group = row["Group"]
        if group not in ("B-Shiny", "E-Alpha/Shiny", "F-NonAlpha/Shiny"):
            raise ValueError("Unexpected collection group: " + group)
        if not all(c.isdigit() or c=="-" for c in key):
            raise ValueError("Invalid native key: " + key)
        folder = root/("selected" if state=="SELECTED" else "review")/group
        path = one(folder,key+".*")
        if digest(path) != row["SHA256"].upper():
            raise ValueError("Candidate digest mismatch: " + key)
        if path.suffix.lower() not in (".pk8",".pk9",".pa8"):
            raise ValueError("Unexpected format: " + str(path))
        dest = output/"collection"/group/path.name
        dest.parent.mkdir(parents=True, exist_ok=True)
        if dest in used or dest.exists():
            raise ValueError("Duplicate output: " + str(dest))
        shutil.copyfile(path,dest)
        if digest(dest) != row["SHA256"].upper():
            raise ValueError("Copied candidate digest mismatch")
        used.add(dest)
        counts[category] += 1
        counts["TRUE_6V"] += int(row["NewIV"]=="186")
        counts["PREFERRED_NATURE"] += int(row["NewNature"]==row["PreferredNature"])
        manifest.append(dict(Key=key,Group=group,Policy=category,Nature=row["NewNature"],
            PreferredNature=row["PreferredNature"],IVTotal=row["NewIV"],IVs=row["NewIVs"],
            Level=row["NewLevel"],Moves=row["NewMoves"],Ball=row["NewBall"],
            SHA256=row["SHA256"],Source=row["Source"],File=str(dest.relative_to(output)),
            IVOptimality="BEST_OBSERVED_NOT_GLOBAL_PROOF"))
    assert len(manifest)+len(pending)==len(selected)
    assert len(used)==len(manifest)
    write(output/"collection-manifest.tsv",manifest,["Key","Group","Policy","Nature","PreferredNature","IVTotal","IVs","Level","Moves","Ball","SHA256","Source","File","IVOptimality"])
    write(output/"remaining.tsv",pending,["Key","Group","Reason"])
    scope = defaultdict(list)
    for row in rows(one(source,"encounter-scope.tsv")):
        scope[row["Key"]].append(row)
    excluded = []
    seen = set()
    for row in pending:
        if row["Reason"] != "NO_VALID_SHINY_CANDIDATE":
            continue
        key = row["Key"]
        eligible = [r for r in scope[key] if r["Eligible"]=="True"]
        if eligible:
            continue
        for s in scope[key]:
            if s["ShinyRule"]=="Never" or s["AlphaMatches"]!="True":
                continue
            types = [name for column,name in [("IsEgg","EGG"),("Gift","GIFT"),("FixedTrainer","FIXED_TRAINER")] if s[column]=="True"]
            if not types:
                continue
            rec = dict(Key=key,Group=s["Collection"],SourceSpecies=s["OriginSpecies"],SourceForm=s["OriginForm"],
                SourceType=s["OriginType"],ShinyRule=s["ShinyRule"],Restrictions=";".join(types),
                Exact=s["Exact"],Status="SOURCE_REQUIRES_SEPARATE_VALIDATION")
            unique = tuple(rec.values())
            if unique not in seen:
                excluded.append(rec)
                seen.add(unique)
    write(output/"restricted-source-candidates.tsv",excluded,["Key","Group","SourceSpecies","SourceForm","SourceType","ShinyRule","Restrictions","Exact","Status"])
    summary = dict(game=game,targets=len(selected),included=len(manifest),counts=dict(counts),
        restricted_source_targets=len({r["Key"] for r in excluded}),restricted_source_rows=len(excluded),
        limitation="Uses prior PKHeX-validated bytes, checked by SHA256. No proof of global IV optimum, shiny lock, HOME acceptance or retail save readback.")
    (output/"summary.json").write_text(json.dumps(summary,indent=2),encoding="utf-8")
    print(json.dumps(summary,sort_keys=True))

if __name__=="__main__":
    p=argparse.ArgumentParser()
    p.add_argument("source",type=Path)
    p.add_argument("output",type=Path)
    p.add_argument("game")
    a=p.parse_args()
    run(a.source,a.output,a.game)
