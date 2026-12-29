"""Catalogue of every sculpted cast: what it is, where its code is and whether a unit still plays it.

A cast that loses its last user is shelved, not deleted. Its code stays in godot/scripts and this catalogue says
where, so it can be given to another move later.

    python tools/cast_catalogue.py                  writes _work/atlas/casts.sqlite and prints a summary
    python tools/cast_catalogue.py --shelved        also lists the shelved casts

Tables:
    casts    one row a cast: key, subject, family, slot, rule, file, method, line, lines, weight, staging,
             status ('in use', 'borrowed' or 'shelved'), users, note. A cast retired by hand has "shelf:" before
             its key ("shelf:hand:" for a hand-built cast spell, "shelf:flat:" for a withdrawn shared-builder
             one); the note says what it showed (content/war/shelf.txt).
    python tools/cast_catalogue.py --twins          lists subjects in play that share a word with another
    members  one row a member's move: family, element, slot, move, rule, cast_key

The database is rebuilt from the code and content each time. It is a local index and is not checked in.
"""
import glob, os, re, sqlite3, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ELEMENTS = ["Fire", "Water", "Wind", "Light", "Dark"]


def rows(name):
    path = os.path.join(ROOT, "content", "war", name + ".txt")
    with open(path, encoding="utf-8") as handle:
        return [line.rstrip("\n").split("|") for line in handle if line.strip() and not line.startswith("#")]


def techniques():
    source = open(os.path.join(ROOT, "src", "Game.Core", "War", "Techniques.cs"), encoding="utf-8").read()
    body = source[source.index("public enum Technique"):]
    body = re.sub(r"//.*", "", body[body.index("{") + 1:body.index("}")])
    names = [name.strip() for name in body.split(",") if name.strip()]
    return names, names.index("Pulse"), names.index("Embolden"), names.index("Hush")


def registered():
    """Every cast in a table, with the file and line of the method that builds it."""
    entry = re.compile(r'new\("([^"]+)","([^"]+)",\(v,c\)=>v\.(\w+)\(c\),([^,\)]+)(?:,CastMode\.(\w+))?\)')
    method = re.compile(r"^\s*float (\w+)\(Casting c[,)]")
    casts, places = [], {}
    for path in sorted(glob.glob(os.path.join(ROOT, "godot", "scripts", "Sculpted*.cs"))):
        lines = open(path, encoding="utf-8").read().split("\n")
        starts = [i for i, line in enumerate(lines) if method.match(line)]
        for n, i in enumerate(starts):
            end = starts[n + 1] if n + 1 < len(starts) else len(lines)
            # A method runs to the comment block that opens the next one.
            while end > i and (lines[end - 1].strip().startswith("//") or not lines[end - 1].strip()):
                end -= 1
            places[method.match(lines[i]).group(1)] = (os.path.relpath(path, ROOT).replace("\\", "/"), i + 1, end - i)
        for match in entry.finditer("\n".join(lines)):
            casts.append(match.groups())
    return casts, places


def stand_ins():
    source = open(os.path.join(ROOT, "godot", "scripts", "SculptedSpells.cs"), encoding="utf-8").read()
    return dict(re.findall(r"\[Technique\.(\w+)\]=Technique\.(\w+)", source))


def build():
    names, last_old_second, first_new, last_new_second = techniques()
    is_second = lambda rule: names.index(rule) <= last_old_second or first_new <= names.index(rule) <= last_new_second
    families = rows("families")
    branches = {row[0]: row for row in rows("branches")}
    additions = {row[0]: row for row in rows("additions")}
    fourths = {row[0]: row for row in rows("fourth")}
    described = {(row[0], int(row[1]), row[2]): row[5] for row in rows("casts")}
    # What a shelved cast showed, kept when its move was given a new cast.
    retired = {(row[0], int(row[1]), row[2]): row[5] for row in rows("shelf")}
    retired_subject = {(row[0], int(row[1]), row[2], row[3]): row[5] for row in rows("shelf")}
    casts, places = registered()
    # The new-book preview and its alternatives have their own user matrix.
    # Mixing them into the playable roster would mark every preview as unused.
    casts = [cast for cast in casts if not cast[0].startswith(("book:", "shelf:book:", "catalog:"))]
    keys = {cast[0] for cast in casts}
    borrowed = stand_ins()

    members, users, lenders = [], {}, {}
    for kind, family in enumerate(families):
        name, stars = family[0], int(family[2])
        row = branches[name]
        seconds, signatures = [(family[5], family[5])], [(row[2], family[6])]
        entries = row[3:] + (additions[name][2:] if name in additions else [])
        for entry in entries:
            rule, move = entry.split(":")[:2]
            (seconds if is_second(rule) else signatures).append((rule, move))
        pairs = (additions[name][1] if name in additions else row[1]).split()
        for school, pair in enumerate(pairs):
            second, signature = seconds[int(pair[0])], signatures[int(pair[1])]
            moves = [(0, family[4], "basic"), (1, second[1], second[0]), (2, signature[1], signature[0])]
            fourth = fourths.get(name)
            if fourth and (len(fourth) > 5 and fourth[5] == "all" or stars >= 4 or stars == 3 and school >= 3):
                moves.append((3, fourth[2], "fourth"))
            for slot, move, rule in moves:
                own = f"kind:{kind}:{slot}" if slot in (0, 3) else f"kind:{kind}:{slot}:{rule}"
                if own in keys:
                    key = own
                elif slot == 3:
                    continue  # An always-on passive has no cast.
                elif rule in borrowed:
                    key = "rule:" + borrowed[rule]
                    lenders.setdefault(key, set()).add(rule)
                elif slot == 0:
                    key = "basic:" + move
                elif slot == 1 or int(pair[1]) > 0:
                    key = "rule:" + rule
                else:
                    key = f"kind:{kind}"
                users[key] = users.get(key, 0) + 1
                members.append((name, ELEMENTS[school], slot, move, rule, key))

    out = os.path.join(ROOT, "_work", "atlas")
    os.makedirs(out, exist_ok=True)
    path = os.path.join(out, "casts.sqlite")
    if os.path.exists(path):
        os.remove(path)
    db = sqlite3.connect(path)
    db.execute("""create table casts(key text primary key, subject text, family text, slot integer, rule text,
        file text, method text, line integer, lines integer, weight real, staging text, status text,
        users integer, note text)""")
    db.execute("create table members(family text, element text, slot integer, move text, rule text, cast_key text)")
    for key, subject, method, weight, mode in casts:
        # A cast retired by hand keeps its old key behind "shelf:".
        shelf = key.startswith("shelf:")
        # "shelf:flat:" marks the shared-builder cast spells of 19 December, withdrawn as copies.
        flat = key.startswith("shelf:flat:")
        # "shelf:hand:" marks a hand-built cast spell that gave its move to another, as when two shared a subject.
        hand = key.startswith("shelf:hand:")
        parts = (key[11:] if flat or hand else key[6:] if shelf else key).split(":")
        family, slot, rule = "", None, ""
        if parts[0] == "kind":
            family = families[int(parts[1])][0]
            slot = int(parts[2]) if len(parts) > 2 else 2
            rule = parts[3] if len(parts) > 3 else ("basic" if slot == 0 else "fourth" if slot == 3 else "family signature")
        elif parts[0] == "boss":
            family, slot, rule = "named boss " + parts[1], int(parts[2]) if len(parts) > 2 else 2, "boss"
        else:
            slot, rule = (0 if parts[0] == "basic" else None), parts[1]
        count = users.get(key, 0)
        status = "shelved" if shelf else "in use" if count or parts[0] == "boss" else "shelved"
        lookup = (family, slot, "basic" if rule == "basic" else rule)
        note = (retired if shelf else described).get(lookup, "") if family else ""
        if shelf and not flat:
            # A retired cast is described by the shelf row that names its subject, when there is one.
            note = retired_subject.get(lookup + (subject,), "") if family else ""
        if flat:
            note = "Withdrawn shared-builder cast spell. " + note
        if key in lenders:
            status = "borrowed" if count else status
            note = "Borrowed until they have casts of their own by: " + ", ".join(sorted(lenders[key]))
        file, line, length = places.get(method, ("", 0, 0))
        db.execute("insert into casts values(?,?,?,?,?,?,?,?,?,?,?,?,?,?)", (key, subject, family, slot, rule, file,
            method, line, length, float(weight.replace("f", "") or 0), mode or "Stand", status, count, note))
    db.executemany("insert into members values(?,?,?,?,?,?)", members)
    db.commit()
    return db, path


if __name__ == "__main__":
    db, path = build()
    print(os.path.relpath(path, ROOT).replace("\\", "/"))
    for status, count, lines in db.execute("select status,count(*),sum(lines) from casts group by status order by status"):
        print(f"  {status:9} {count:4} casts  {lines:6} lines of code")
    missing = db.execute("select count(*) from casts where file=''").fetchone()[0]
    if missing:
        print(f"  {missing} casts whose method was not found")
    if "--twins" in sys.argv:
        # Subjects in play that share a word. Rule 7 asks for no subject twice: read this before naming a new cast.
        skip = set("of a in the and on with its to from full two three by seen into that an over under through for at s".split())
        words = {}
        for key, subject, family in db.execute("select key,subject,family from casts where status!='shelved'"):
            for word in set(re.findall(r"[a-z]+", subject.lower())) - skip:
                word = word[:-1] if word.endswith("s") and len(word) > 3 and not word.endswith("ss") else word
                words.setdefault(word, []).append((family or key, subject))
        shared = sorted(((len(v), k, v) for k, v in words.items() if len(v) > 1), reverse=True)
        print(f"  {len(shared)} words are in more than one subject in play")
        for count, word, uses in shared:
            print(f"  {count:2} {word:12} " + "; ".join(f"{family}: {subject}" for family, subject in sorted(uses)))
    if "--shelved" in sys.argv:
        for key, subject, file, line in db.execute("select key,subject,file,line from casts where status='shelved' order by key"):
            print(f"  shelved  {key:16} {subject:22} {file}:{line}")
