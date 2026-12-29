"""One spelling per (family, element), shared by the atlas and comparison tools."""
import csv
from pathlib import Path

HERE = Path(__file__).resolve().parent
SCHOOLS = ('Fire', 'Water', 'Wind', 'Light', 'Dark')


def name_rows(path):
    with path.open(encoding='utf8') as f:
        for row in csv.reader(f, delimiter='|'):
            if row and not row[0].startswith('#') and row[0] != 'family':
                yield row[0], row[1:]


def register():
    rows = list(name_rows(HERE.parents[2] / 'content/war/awakened-names.txt'))
    with (HERE / 'expansion.psv').open(encoding='utf8') as f:
        rows.extend((r['family'], r['names'].split()) for r in csv.DictReader(f, delimiter='|'))
    rows.extend(name_rows(HERE / 'scarlet-names.psv'))
    result = {}
    used = {}
    for family, names in rows:
        for color, name in zip(SCHOOLS, names, strict=True):
            key = family, color
            norm = name.casefold().replace("'", "")
            if not norm.isalpha() or norm in used or key in result:
                raise ValueError(f'Check {key} name {name!r}, already used by {used.get(norm)}')
            result[key] = name
            used[norm] = key
    return result


def original_names():
    return {(family, color): name for family, names in name_rows(HERE / 'atlas-v1-names.psv')
            for color, name in zip(SCHOOLS, names, strict=True)}
