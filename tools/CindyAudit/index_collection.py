#!/usr/bin/env python3
"""Inventory actual manifest coverage, not merely whether a job uploaded an artifact."""
import csv
import json
import sys
from collections import Counter
from pathlib import Path

root=Path(sys.argv[1])
out=Path(sys.argv[2])
game=sys.argv[3]
out.mkdir(parents=True,exist_ok=True)
def read(name, required=True):
    paths=list(root.rglob(name))
    if not paths and not required:
        return None,None
    if len(paths)!=1:
        raise ValueError(f"{name}: expected one, got {paths}")
    with paths[0].open(encoding="utf-8-sig",newline="") as f:
        return paths[0],list(csv.DictReader(f,delimiter="\t"))
manifest,rows=read("manifest.tsv")
seen=set()
counts=Counter()
quality=Counter()
files=set()
for row in rows:
    group,key=row["Collection"],row["Key"]
    if (group,key) in seen:
        raise ValueError("Duplicate group/key: "+group+"/"+key)
    seen.add((group,key))
    matches=list((manifest.parent/group).glob(key+".*"))
    if len(matches)!=1:
        raise ValueError("Missing or duplicated file: "+group+"/"+key)
    files.add(matches[0].resolve())
    counts[group]+=1
    quality[group+":6V"]+=int(row["IVTotal"]=="186")
    quality[group+":preferred_nature"]+=int(row["Nature"]==row["RecommendedNature"])
extensions={".pk8",".pk9",".pa8",".pa9",".pb7",".pb8"}
actual={p.resolve() for p in manifest.parent.rglob("*") if p.is_file() and p.suffix.lower() in extensions}
if files!=actual:
    raise ValueError("Unindexed entity files")
_,coverage=read("personal-form-coverage.tsv",False)
_,events=read("event-coverage.tsv",False)
_,exceptions=read("exceptions.tsv",False)
form_counts=None
if coverage is not None:
    form_counts=dict(targets=len(coverage),
        normal=sum(r["Normal"]=="True" for r in coverage),
        shiny=sum(r["Shiny"]=="True" for r in coverage),
        gift=sum(r["FixedGift"]=="True" for r in coverage))
    missing=[r for r in coverage if r["Normal"]!="True" or r["Shiny"]!="True"]
    if coverage:
        with (out/"form-gaps.tsv").open("w",encoding="utf-8",newline="") as f:
            w=csv.DictWriter(f,fieldnames=list(coverage[0]),delimiter="\t")
            w.writeheader()
            w.writerows(missing)
if events is not None and events:
    with (out/"event-audit.tsv").open("w",encoding="utf-8",newline="") as f:
        w=csv.DictWriter(f,fieldnames=list(events[0]),delimiter="\t")
        w.writeheader()
        w.writerows(events)
if exceptions is not None and exceptions:
    with (out/"exceptions.tsv").open("w",encoding="utf-8",newline="") as f:
        w=csv.DictWriter(f,fieldnames=list(exceptions[0]),delimiter="\t")
        w.writeheader()
        w.writerows(exceptions)
result=dict(game=game,manifest_entries=len(rows),groups=dict(counts),quality=dict(quality),
    personal_form_coverage=form_counts,
    event_status=None if events is None else dict(Counter(r["Status"] for r in events)),
    customer_exceptions=None if exceptions is None else dict(Counter(r["Reason"] for r in exceptions if r["Collection"].startswith("C-Customer"))),
    limitation="Manifest and files verified; not independent legality, gender/form completeness, all-event proof, global minimum or HOME validation.")
(out/"summary.json").write_text(json.dumps(result,indent=2),encoding="utf-8")
print(json.dumps(result,sort_keys=True))
