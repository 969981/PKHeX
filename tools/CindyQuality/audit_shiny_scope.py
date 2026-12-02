#!/usr/bin/env python3
"""Classify remaining native shiny gaps from the actual V5.5 evidence, never infer global locks."""
import argparse
import csv
import json
from collections import Counter, defaultdict
from pathlib import Path

def read_one(root, filename):
    matches = list(root.rglob(filename))
    if len(matches) != 1:
        raise ValueError(f"Expected exactly one {filename}, got {matches}")
    with matches[0].open(encoding="utf-8-sig", newline="") as f:
        return list(csv.DictReader(f, delimiter="\t"))

def write_rows(path, rows, fields):
    with path.open("w", encoding="utf-8", newline="") as f:
        writer = csv.DictWriter(f, fieldnames=fields, delimiter="\t", lineterminator="\n")
        writer.writeheader()
        writer.writerows(rows)

def yes(value):
    if value not in ("True", "False"):
        raise ValueError(f"Unexpected boolean: {value}")
    return value == "True"

def run(root, out, label):
    scope = defaultdict(list)
    for row in read_one(root, "encounter-scope.tsv"):
        scope[row["Key"]].append(row)
    deltas = {}
    for row in read_one(root, "quality-delta.tsv"):
        if row["Key"] in deltas:
            raise ValueError("Duplicate repair key: " + row["Key"])
        deltas[row["Key"]] = row
    if set(scope) - set(deltas):
        raise ValueError("Encounter audit contains unexpected keys")
    selections = {}
    for row in read_one(root, "selection.tsv"):
        if row["Status"] == "ALTERNATIVE_NOT_PROMOTED":
            continue
        if row["Key"] in selections:
            raise ValueError("Duplicate selected target: " + row["Key"])
        selections[row["Key"]] = row
    if set(deltas) - set(selections):
        raise ValueError("Repair target not present in selection manifest")
    counts = Counter()
    gaps = []
    reviews = []
    for key, selected in sorted(selections.items()):
        state = selected["Status"]
        counts[state] += 1
        if state == "SELECTED":
            continue
        if key not in deltas:
            raise ValueError(f"Missing repair evidence: {key}")
        candidates = scope[key]
        allowed = [r for r in candidates if r["ShinyRule"] != "Never"]
        eligible = [r for r in candidates if yes(r["Eligible"])]
        eggs = [r for r in allowed if yes(r["IsEgg"]) and yes(r["AlphaMatches"])]
        gifts = [r for r in allowed if yes(r["Gift"]) and yes(r["AlphaMatches"])]
        fixed = [r for r in allowed if yes(r["FixedTrainer"]) and yes(r["AlphaMatches"])]
        if state == "REVIEW_REQUIRED":
            why = []
            if int(selected["NewIV"]) < int(selected["OldIV"]):
                why.append("IV_SUM_LOWER")
            if selected["OldNature"] == selected["PreferredNature"] and selected["NewNature"] != selected["PreferredNature"]:
                why.append("RECOMMENDED_NATURE_LOST")
            if int(selected["MovesPreserved"]) != 4:
                why.append("MOVES_CHANGED")
            if selected["BuildPreserved"] != "True":
                why.append("EV_OR_ITEM_CHANGED")
            if int(selected["NewLevel"]) > int(selected["OldLevel"]):
                why.append("LEVEL_INCREASE")
            if not why:
                raise ValueError(f"Review row has no documented downgrade: {key}")
            reviews.append(dict(Game=label,Key=key,Reasons=";".join(why),
                PreferredNature=selected["PreferredNature"],ActualNature=selected["NewNature"],
                IVTotal=selected["NewIV"],OldIVTotal=selected["OldIV"],IVs=selected["NewIVs"],
                Moves=selected["NewMoves"],OldMoves=selected["OldMoves"],Source=selected["Source"]))
            continue
        if state != "UNRESOLVED":
            raise ValueError(f"Unknown selection state: {state}")
        if eligible:
            category = "ELIGIBLE_NATIVE_SEARCH_UNRESOLVED"
        elif eggs or gifts or fixed:
            category = "EXCLUDED_EGG_GIFT_OR_FIXED_TRAINER"
        elif allowed:
            category = "NONLOCKED_SCOPE_CONSTRAINT_MISMATCH"
        elif candidates:
            category = "ALL_RETURNED_TEMPLATES_NEVER"
        else:
            category = "NO_RETURNED_NATIVE_TEMPLATE"
        counts[category] += 1
        gaps.append(dict(Game=label,Key=key,Category=category,NativeScope=len(candidates),
            NonNever=len(allowed),Eligible=len(eligible),Eggs=len(eggs),Gifts=len(gifts),FixedTrainer=len(fixed),
            NonExact=sum(not yes(r["Exact"]) for r in candidates),
            Evidence=deltas[key]["Evidence"],GlobalLockProof="NOT_ESTABLISHED"))
    if counts["UNRESOLVED"] != len(gaps) or counts["REVIEW_REQUIRED"] != len(reviews):
        raise ValueError("Audit totals mismatch")
    out.mkdir(parents=True, exist_ok=True)
    write_rows(out/"unresolved.tsv", gaps, ["Game","Key","Category","NativeScope","NonNever","Eligible","Eggs","Gifts","FixedTrainer","NonExact","Evidence","GlobalLockProof"])
    write_rows(out/"quality-review.tsv", reviews, ["Game","Key","Reasons","PreferredNature","ActualNature","IVTotal","OldIVTotal","IVs","Moves","OldMoves","Source"])
    reasons = Counter(reason for row in reviews for reason in row["Reasons"].split(";"))
    result = {"game":label,"targets":len(selections),"counts":dict(counts),"review_reasons":dict(reasons),
        "review_recommended_nature":sum(r["ActualNature"]==r["PreferredNature"] for r in reviews),
        "review_true_6v":sum(r["IVTotal"]=="186" for r in reviews),
        "review_iv_min":min((int(r["IVTotal"]) for r in reviews),default=None),
        "review_iv_max":max((int(r["IVTotal"]) for r in reviews),default=None),
        "global_lock_proven":0,
        "limitation":"Returned templates only; no complete version/form/gender/transfer/event availability proof."}
    (out/"summary.json").write_text(json.dumps(result,indent=2),encoding="utf-8")
    print(json.dumps(result,sort_keys=True))

if __name__ == "__main__":
    parser=argparse.ArgumentParser()
    parser.add_argument("root",type=Path)
    parser.add_argument("out",type=Path)
    parser.add_argument("label")
    args=parser.parse_args()
    run(args.root,args.out,args.label)
