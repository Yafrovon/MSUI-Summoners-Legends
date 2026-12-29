"""Internal spell review. A rendered movie alone never clears a test."""
import argparse
import csv
import hashlib
import json
import sqlite3
from collections import defaultdict
from pathlib import Path

import lead_matter
import spell_colour
from register import ROOT, index, require, rows

TESTS = {r['part']:r['test'] for r in rows('criteria.psv')}
require(tuple(TESTS) == ('Intent','Entrance','Formation','Travel','Impact','Exit','Recovery','Identity','Sound','Speed'),
        'Changing the review contract requires a new revision')
PROOF = ROOT/'_work/review/kept/Spellcraft'
BANK = ROOT/'_work/packs/spellcraft-audio'


import two_matter


def capture_index(proof):
    """Use the newest capture at each slot, even after a partial re-record."""
    index_by_speed = {}
    for speed in (1,2,3):
        folder = proof / ('reel' if speed==1 else f'reel-{speed}x')
        captures = index_by_speed[speed] = {}
        for record in sorted(folder.glob('*.json'),key=lambda p:p.stat().st_mtime_ns):
            batch = json.loads(record.read_text('utf8'))
            for i,key in enumerate(batch['keys'],batch['first']):
                captures[i] = key,batch.get('rigs',{}).get(key)
    return index_by_speed


def branch_index(directory):
    """Newest batch per slot, preserving newest-first precedence on timestamp ties."""
    slots = {}
    for record in sorted(directory.glob('*.json'),key=lambda p:p.stat().st_mtime_ns,reverse=True):
        batch=json.loads(record.read_text('utf8'))
        log=record.with_suffix('.log')
        lines=log.read_text('utf8').splitlines() if log.exists() else []
        for i,key in enumerate(batch['keys'],batch['first']):
            slots.setdefault(i,(key,batch.get('rigs',{}).get(key),lines))
    return slots


def matching_targets(lines,tour,expected):
    """A resisted hit keeps its recipient. A counter has its own trigger and control."""
    counts=[line.rsplit(' · ',1)[-1] for line in lines if line.startswith(f'BOOK STUDY {tour} · ')]
    return counts==[f'{expected} recipients']


# Every spell passes through these on its way to the screen, so a change here makes every older film and note old.
COLOUR_STEP = [ROOT/'godot/scripts/ElementTones.cs',ROOT/'godot/scripts/ElementWear.cs',ROOT/'godot/shaders/worn.gdshaderinc']


def inspect(folder, films, group, plan, mixes, captures, playback, branches=None):
    if branches is None:
        branches={}
    row = group[0]
    key, tour = row['proposed_key'], row['tour_key']
    blockers = []
    if row['proxy']:
        blockers.append('Temporary body')
    # Bind observations to the actual footage, sound, brief and casting source.
    digest = hashlib.sha256()
    def stamp(value):
        digest.update(json.dumps(value,sort_keys=True).encode())
    stamp([key,TESTS,plan,sorted((r['member'], r['base'],r['awakened'],r['motion']) for r in group)])
    source = ROOT/row['source'].rsplit(':',1)[0]
    if not source.exists():
        blockers.append('Missing source')
    else:
        stamp(hashlib.sha256(source.read_bytes()).hexdigest())
    for shared in COLOUR_STEP:
        stamp([shared.name,hashlib.sha256(shared.read_bytes()).hexdigest()])
    video = f"cast-{row['image']:04}.mp4"
    files = [folder/'Spellcraft-frames'/video]
    if key in ('kind:81:3','book:Orroth','book:Tharnok','book:Granthir','book:Aurelon','book:Melandor'):
        files.extend([ROOT/'godot/scripts/SculptedHeartwood.cs',ROOT/'godot/scripts/SculptedMantle.cs'])
    if key=='book:Orroth':
        files.append(ROOT/'godot/scripts/SculptedSapling.cs')
    if key=='book:Melandor':
        files.append(ROOT/'godot/scripts/SculptedBog.cs')
    if key.startswith('kind:81:1:') and key!='kind:81:1:Guard':
        files.extend([ROOT/'godot/scripts/SculptedHeartwood.cs',ROOT/'godot/scripts/SculptedMantle.cs'])
    if key=='kind:81:1:Roar':
        files.append(ROOT/'godot/scripts/SculptedHandCasts21.cs')
    if key=='kind:81:1:Bash':
        files.append(ROOT/'godot/scripts/SculptedBog.cs')
    if key in ('book:Sedge','book:Wicker'):
        files.extend([ROOT/'godot/shaders/mire.gdshader',ROOT/'godot/scripts/SculptedKiln.cs'])
    if key in ('kind:81:0','kind:81:1:Guard','kind:83:0','kind:83:1:Guard','book:Peat','book:Burr','book:Sedge','book:Boggart'):
        files.append(ROOT/'godot/scripts/SculptedMantle.cs')
    if key in ('book:Cinderwake','book:Duskfall'):
        files.append(ROOT/'godot/shaders/weather_front.gdshader')
    if key in ('book:Syrion','book:Vezara'):
        files.append(ROOT/'godot/shaders/channel_heat.gdshader')
    if key in ('book:Sathia','book:Merise','book:Lilika','book:Estelle','book:Vesper'):
        files.append(ROOT/'godot/scripts/SculptedRibbons.cs')
    if key=='book:Merise':
        files.append(ROOT/'godot/scripts/SculptedBog.cs')
    if key in ('book:Sathia','book:Merise','book:Lilika','book:Estelle',
               'kind:66:1:Web','kind:66:1:Strip','kind:66:1:Hush'):
        files.append(ROOT/'godot/scripts/SculptedMantle.cs')
    if key=='kind:66:1:Strip':
        files.append(ROOT/'godot/scripts/SculptedQuarry.cs')
    if row.get('family')=='Tunnel Worm':
        files.append(ROOT/'godot/scripts/SculptedMantle.cs')
        if key in ('kind:60:0','kind:60','book:Jib'):
            files.append(ROOT/'godot/scripts/SculptedQuarry.cs')
        if key in ('kind:60:1:Bash','book:Gullet'):
            files.append(ROOT/'godot/scripts/SculptedBog.cs')
        if key=='book:Jib':
            files.append(ROOT/'godot/scripts/SculptedBloodwork.cs')
        if key=='book:Gullet':
            files.append(ROOT/'godot/shaders/gullet.gdshader')
    if key in ('kind:76:0','book:Kalthos','book:Belrak'):
        files.append(ROOT/'godot/scripts/SculptedWardenGrip.cs')
    if key=='kind:76:1:Rally':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedCackle.cs','SculptedVanguard.cs','SculptedVigil.cs'))
    if key.startswith('catalog:Phoenix:'):
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs'))
        if captures[1].get(row['image'],(None,None))[1]!='17765':
            blockers.append('Check Phoenix on the intact study bird 17765')
    if key in ('kind:0:0','kind:0','kind:0:2:Execute','kind:65:0','kind:65:1:Rip','book:Oggra','kind:76:0','book:Kalthos','book:Belrak','kind:93:0','kind:93:1:Bash','kind:93:1:Dig','book:Drog','book:Bork'):
        files.extend(ROOT/'godot/scripts'/name for name in ('SculptedArmory.cs','SculptedHighwaymen.cs'))
    if key in (
            'book:Isolde','book:Beatrice','book:Elya','book:Skarven','book:Blossom','book:Akil','book:Zizi',
            'catalog:Tauren Shaman:2:Spirit Rain','kind:64:1:Nova','book:Ullo','book:Basha','kind:77:1:Nova',
            'kind:74:1:Nova','kind:75:1:Nova','book:Ulf','kind:91:1:Nova','book:Rivra',
            'catalog:Frost Wyrm:2:Pale Breath','book:Rime'):
        files.extend([ROOT/'godot/scripts/BookKits.cs',ROOT/'godot/shaders/book_light.gdshader'])
    if key in ('book:Agatha','book:Isolde','book:Severine','book:Beatrice','book:Lucienne'):
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedChrysalis.cs','SculptedRecital.cs','SculptedSutures.cs','SculptedMoonhunt.cs',
            'SculptedSunclaw.cs','SculptedPerformance.cs'))
    if key=='catalog:Frost Wyrm:2:Pale Breath':
        files.extend(ROOT/'godot/scripts'/name for name in ('SculptedVanguard.cs','SculptedMoonhunt.cs'))
    if row.get('family')=='Dwarf Rifleman':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'GunArms.cs','SculptedVanguard.cs','SculptedPerformance.cs','SculptedMoonhunt.cs','SculptedVigil.cs',
            'SculptedPollen.cs','SculptedCarapace.cs','SculptedQuarry.cs','SculptedBloodwork.cs','SculptedScarab.cs'))
        files.extend(ROOT/'_work/packs/book-fauna'/name for name in ('3761.glb','source-rifle-8095.glb'))
    if row.get('family')=='Scarlet Champion':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'GreatArms.cs','GreatSwings.cs','SculptLoft.cs','SculptedMusketry.cs','SculptedVanguard.cs','SculptedPerformance.cs',
            'SculptedVigil.cs','SculptedBloodwork.cs','SculptedCarapace.cs','SculptedQuarry.cs','SculptedBreakers.cs'))
        files.append(ROOT/'godot/shaders/blade_wake.gdshader')
        files.extend(ROOT/'_work/packs/book-fauna'/name for name in (
            '2041.glb','source-arm-15576.glb','source-helm-15562.glb','source-shoulder-15575-left.glb'))
    if row.get('family')=='Scarlet Commander':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'GreatArms.cs','GreatSwings.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs','SculptedVanguard.cs',
            'SculptedPerformance.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs'))
        files.append(ROOT/'godot/shaders/blade_wake.gdshader')
        files.extend(ROOT/'_work/packs/book-fauna'/name for name in (
            '2042.glb','source-arm-2466.glb','source-helm-8068.glb','source-shoulder-15754-left.glb'))
    if key.startswith('catalog:Scarlet Inquisitor:'):
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs','SculptedVanguard.cs',
            'SculptedPerformance.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Plainstrider':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Forest Grell':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedMischief.cs','SculptedSkyfair.cs','SculptedClockyard.cs','SculptedHighpass.cs','SculptedOldwood.cs','SculptedTimberden.cs','SculptedManor.cs','SculptedCharnel.cs','SculptedHighcrag.cs','SculptedFathoms.cs','SculptedOgrehold.cs','SculptedObservatory.cs','SculptedFelpack.cs','SculptedNightcourt.cs','SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Cloud Serpent':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedSkyfair.cs','SculptedClockyard.cs','SculptedHighpass.cs','SculptedOldwood.cs','SculptedTimberden.cs','SculptedManor.cs','SculptedCharnel.cs','SculptedHighcrag.cs','SculptedFathoms.cs','SculptedOgrehold.cs','SculptedObservatory.cs','SculptedFelpack.cs','SculptedNightcourt.cs','SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Clockwork Walker':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedClockyard.cs','SculptedHighpass.cs','SculptedOldwood.cs','SculptedTimberden.cs','SculptedManor.cs','SculptedCharnel.cs','SculptedHighcrag.cs','SculptedFathoms.cs','SculptedOgrehold.cs','SculptedObservatory.cs','SculptedFelpack.cs','SculptedNightcourt.cs','SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Cliff Giant':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedHighpass.cs','SculptedOldwood.cs','SculptedTimberden.cs','SculptedManor.cs','SculptedCharnel.cs','SculptedHighcrag.cs','SculptedFathoms.cs','SculptedOgrehold.cs','SculptedObservatory.cs','SculptedFelpack.cs','SculptedNightcourt.cs','SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Treant':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedOldwood.cs','SculptedTimberden.cs','SculptedManor.cs','SculptedCharnel.cs','SculptedHighcrag.cs','SculptedFathoms.cs','SculptedOgrehold.cs','SculptedObservatory.cs','SculptedFelpack.cs','SculptedNightcourt.cs','SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Timbermaw':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedTimberden.cs','SculptedManor.cs','SculptedCharnel.cs','SculptedHighcrag.cs','SculptedFathoms.cs','SculptedOgrehold.cs','SculptedObservatory.cs','SculptedFelpack.cs','SculptedNightcourt.cs','SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Lost Banshee':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedManor.cs','SculptedCharnel.cs','SculptedHighcrag.cs','SculptedFathoms.cs','SculptedOgrehold.cs','SculptedObservatory.cs','SculptedFelpack.cs','SculptedNightcourt.cs','SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Jungle Silverback':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedMistwood.cs','SculptedCharnel.cs','SculptedFathoms.cs','SculptedOgrehold.cs','SculptedObservatory.cs','SculptedFelpack.cs','SculptedNightcourt.cs','SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Highland Wyvern':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedHighcrag.cs','SculptedCharnel.cs','SculptedFathoms.cs','SculptedOgrehold.cs','SculptedObservatory.cs','SculptedFelpack.cs','SculptedNightcourt.cs','SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Grave Ghoul':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedCharnel.cs','SculptedFathoms.cs','SculptedOgrehold.cs','SculptedObservatory.cs','SculptedFelpack.cs','SculptedNightcourt.cs','SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Brine Hydra':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedFathoms.cs','SculptedOgrehold.cs','SculptedObservatory.cs','SculptedFelpack.cs','SculptedNightcourt.cs','SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Ogre Brute':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedOgrehold.cs','SculptedObservatory.cs','SculptedFelpack.cs','SculptedNightcourt.cs','SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Human Wizard':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedObservatory.cs','SculptedFelpack.cs','SculptedNightcourt.cs','SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Felhound Keeper':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedFelpack.cs','SculptedNightcourt.cs','SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Dreadlord':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedNightcourt.cs','SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Quillboar Scout':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedRazorfen.cs','SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Orc Raider':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedRaidcamp.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Jungle Stalker':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedCanopy.cs','SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Bone Guard':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedCrypt.cs','SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Riverpaw Gnoll':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedRiverpaw.cs','SculptedNightwatch.cs','SculptedSteppe.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Risen Watchman':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedNightwatch.cs','SculptedStrider.cs','SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs','SculptedQuarry.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Plague Walker':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptCarve.cs','SculptedPestilence.cs','SculptedTribunal.cs','SculptedMarshal.cs','SculptLoft.cs','SculptedRavager.cs','SculptedMusketry.cs',
            'SculptedVanguard.cs','SculptedPerformance.cs','SculptedVigil.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedBreakers.cs'))
        files.extend(ROOT/'godot/shaders'/name for name in ('cursed_matter.gdshader','sick_fog.gdshader','living_ink.gdshader','living_water.gdshader'))
    if row.get('family')=='Grove Dryad':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'GroveArms.cs','SculptedVanguard.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedSutures.cs','SculptedBog.cs','SculptedCarapace.cs',
            'SculptedSunclaw.cs','SculptedBloodwork.cs'))
        for name in {'kind:30:0':['HandCasts06'],'rule:Mend':['SecondsB'],
                     'kind:30:1:Prolong':['Support0','Support1'],'kind:30:1:Purify':['Moves10']}.get(key,[]):
            files.append(ROOT/f'godot/scripts/Sculpted{name}.cs')
    if row.get('family')=='Marsh Crocolisk' and key!='book:Gulch':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedPerformance.cs','SculptedMoonhunt.cs','SculptedSunclaw.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedScarab.cs','SculptedBloodwork.cs','SculptedBog.cs',
            'SculptedBreakwater.cs','SculptedCarapace.cs','SculptedMoves09.cs'))
        files.append(ROOT/'godot/shaders/marsh.gdshader')
        if key=='kind:29:0':files.append(ROOT/'godot/shaders/wake.gdshader')
        if key=='book:Latch':
            files.extend([ROOT/'godot/scripts/BookKits.cs',ROOT/'godot/shaders/book_light.gdshader'])
    if row.get('family')=='Centaur Skirmisher':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SteppeArms.cs','SculptedVanguard.cs','SculptedPerformance.cs','SculptedMoonhunt.cs','SculptedSunclaw.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedBloodwork.cs','SculptedSkyward.cs','SculptedQuarry.cs',
            'SculptedSupport0.cs','SculptedSupport1.cs','SculptedSupport2.cs','SculptedHandCasts06.cs','SculptedMoves09.cs'))
    if row.get('family')=='Carrion Kite':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedPerformance.cs','SculptedMoonhunt.cs','SculptedSunclaw.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedKennel.cs','SculptedQuarry.cs','VineyardRoute.cs'))
        if key.startswith('kind:27:'):
            files.append(ROOT/'godot/scripts'/('SculptedHandCasts06.cs' if key.endswith(':Gust') else 'SculptedMoves09.cs'))
    if row.get('family')=='Reef Crab':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedBloodwork.cs','SculptedWildOrchard.cs','SculptedPithead.cs','SculptedQuarry.cs'))
        if key.startswith('kind:25:'):
            files.append(ROOT/'godot/scripts'/'SculptedMoves08.cs')
    if row.get('family')=='Bristleback':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedBloodwork.cs','SculptedWildOrchard.cs','SculptedSunclaw.cs','SculptedQuarry.cs'))
        if key.startswith('kind:24:'):
            files.append(ROOT/'godot/scripts'/'SculptedMoves08.cs')
    if row.get('family')=='Sunscale Raptor':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedBloodwork.cs','SculptedKennel.cs','SculptedWildOrchard.cs','SculptedHunt.cs'))
        if key.startswith('kind:21:'):
            origin={'kind:21:1:Gust':'HandCasts05','kind:21:1:Volley':'HandCasts23'}.get(key,'Moves07')
            files.append(ROOT/'godot/scripts'/f'Sculpted{origin}.cs')
    if row.get('family')=='Troll Magi':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedQuarry.cs','SculptedWildOrchard.cs'))
        origin={'basic:Hex':'Basics','rule:Plague':'SecondsC','kind:2:1:Blight':'HandCasts22',
                'kind:2:1:Brand':'Support3','kind:2':'Kinds1'}.get(key,'Moves00' if key.startswith('kind:2:') else None)
        if origin:
            files.append(ROOT/'godot/scripts'/f'Sculpted{origin}.cs')
        if origin=='Support3':
            files.append(ROOT/'godot/scripts/SculptedSupport0.cs')
    if row.get('family')=='Thorn Satyr':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedQuarry.cs','SculptedKinds2.cs'))
        if key.startswith('kind:20:'):
            origin={'kind:20:0':'HandCasts05','kind:20:1:Drain':'HandCasts19','kind:20:1:Hush':'Support3'}.get(key,'Moves06')
            files.append(ROOT/'godot/scripts'/f'Sculpted{origin}.cs')
            if origin=='Support3':
                files.append(ROOT/'godot/scripts/SculptedSupport0.cs')
    if row.get('family')=='Stone Basilisk':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedRecital.cs','SculptedBloodwork.cs','SculptedQuarry.cs'))
        if key.startswith('kind:26'):
            origin={'kind:26:1:Dazzle':'Support3','kind:26:1:Web':'Moves08','kind:26:1:Plague':'Moves08','kind:26':'Kinds2'}.get(key,'HandCasts05')
            files.append(ROOT/'godot/scripts'/f'Sculpted{origin}.cs')
    if row.get('family')=='Naga Siren' and key!='book:Sarissa':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedPithead.cs','SculptedSkyward.cs','SculptedBloodwork.cs'))
        if key=='book:Ashalyn':
            files.append(ROOT/'godot/scripts/VineyardRoute.cs')
        if key.startswith('kind:17:'):
            origin={'kind:17:1:Embolden':'Support0','kind:17:1:Mend':'Moves05','kind:17:1:Purify':'HandCasts20'}.get(key,'HandCasts04')
            files.append(ROOT/'godot/scripts'/f'Sculpted{origin}.cs')
    if row.get('family')=='Storm Harpy':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedVigil.cs',
            'SculptedDen.cs','SculptedBloodwork.cs','SculptedSkyward.cs'))
        if key.startswith('kind:10:'):
            origin={'kind:10:1:Dazzle':'Support3','kind:10:1:Drain':'HandCasts02','kind:10:1:Gust':'HandCasts23'}.get(key,'Moves03')
            files.append(ROOT/'godot/scripts'/f'Sculpted{origin}.cs')
    if row.get('family')=='Mine Spider':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedMoonhunt.cs','SculptedVigil.cs',
            'SculptedDen.cs','SculptedPithead.cs','SculptedBloodwork.cs','SculptedKennel.cs',
            'SculptedHighwaymen.cs','SculptedRecital.cs','SculptedChrysalis.cs','SculptedPerformance.cs'))
        if key.startswith('kind:8:') or key=='rule:Web':
            origin={'kind:8:1:Dazzle':'Support3','rule:Web':'SecondsB'}.get(key,'Moves02')
            files.append(ROOT/'godot/scripts'/f'Sculpted{origin}.cs')
    if row.get('family')=='Forest Bear':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedPithead.cs','SculptedBriars.cs','SculptedBloodwork.cs'))
        if key.startswith('kind:7'):
            origin={'kind:7:1:Roar':'HandCasts02','kind:7':'Kinds1'}.get(key,'Moves02')
            files.append(ROOT/'godot/scripts'/f'Sculpted{origin}.cs')
    if row.get('family')=='Murloc Tidecaller':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedPithead.cs','SculptedSkyward.cs','SculptedBloodwork.cs'))
        if key=='book:Glippa':
            files.append(ROOT/'godot/scripts/VineyardRoute.cs')
        origin={'kind:6:0':'HandCasts01','kind:6:1:Purify':'HandCasts20','kind:6:1:Mend':'HandCasts01',
                'kind:6:1:Pulse':'HandCasts01','kind:6':'Spells'}.get(key)
        if origin:
            files.append(ROOT/'godot/scripts'/f'Sculpted{origin}.cs')
    if row.get('family')=='Wind Spirit':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedPithead.cs'))
        if key=='book:Scirocco':
            files.append(ROOT/'godot/scripts/VineyardRoute.cs')
        origin={'kind:13:0':'HandCasts18','kind:13:1:Purify':'HandCasts03','kind:13:1:Mend':'HandCasts03',
                'kind:13:1:Pulse':'HandCasts03','kind:13:2:Haven':'Moves04'}.get(key)
        if origin:
            files.append(ROOT/'godot/scripts'/f'Sculpted{origin}.cs')
    if row.get('family')=='Kobold Miner':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedBloodwork.cs','SculptedQuarry.cs','SculptedHighwaymen.cs'))
        if key.startswith('kind:5:'):
            files.append(ROOT/'godot/scripts/SculptedMoves01.cs')
    if row.get('family')=='Defias Bandit':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedKennel.cs','SculptedBloodwork.cs'))
        if key.startswith('kind:22:'):
            files.append(ROOT/'godot/scripts/SculptedMoves07.cs')
    if row.get('family')=='Hive Grub':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedKennel.cs','SculptedBloodwork.cs'))
        if key in ('kind:59:1:Blight','kind:59:1:Drain'):
            files.append(ROOT/'godot/scripts/SculptedMoves19.cs')
        if key=='kind:59:0':
            files.append(ROOT/'godot/scripts/SculptedHandCasts10.cs')
    if row.get('family')=='Cave Bat':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedKennel.cs'))
        if key.startswith('kind:63:'):
            files.append(ROOT/'godot/scripts'/('SculptedHandCasts10.cs' if key.endswith(':Gust') else 'SculptedMoves21.cs'))
    if row.get('family')=='Grove Hippogryph':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedBloodwork.cs'))
        origin={'kind:62:0':'HandCasts10','kind:62:1:Pulse':'HandCasts10',
                'kind:62:1:Embolden':'Support0','kind:62':'Kinds6',
                'kind:62:1:Mend':'Moves20','kind:62:2:Revive':'Moves20'}.get(key)
        if origin:
            files.append(ROOT/'godot/scripts'/f'Sculpted{origin}.cs')
    if row.get('family')=='Core Hound':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs',
            'SculptedVigil.cs','SculptedDen.cs','SculptedBloodwork.cs'))
        if captures[1].get(row['image'],(None,None))[1]!='12168':
            blockers.append('Check the twin heads on one body using display 12168')
    if row.get('family')=='Dire Wolf':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedMoonhunt.cs','SculptedVigil.cs'))
        if key in ('basic:Fang','kind:4:1:Rip','book:Fenric'):
            files.append(ROOT/'godot/scripts/SculptedKennel.cs')
        if key in ('kind:4:1:Rip','kind:4:2:Ambush','book:Bracken'):
            files.append(ROOT/'godot/scripts/SculptedBloodwork.cs')
        if key=='kind:4:1:Howl':
            files.append(ROOT/'godot/scripts/SculptedHandCasts01.cs')
        if key=='kind:4':
            files.append(ROOT/'godot/scripts/SculptedSpells.cs')
    if row.get('family')=='Feral Worgen':
        files.extend(ROOT/'godot/scripts'/name for name in (
            'SculptedVanguard.cs','SculptedCarapace.cs','SculptedPerformance.cs','SculptedVigil.cs'))
        if key in ('kind:12','kind:12:1:Rip','kind:12:2:Ambush','kind:12:2:DrainLife','book:Merrick','book:Silas'):
            files.append(ROOT/'godot/scripts/SculptedBloodwork.cs')
        if key=='kind:12:1:Drain':
            files.append(ROOT/'godot/scripts/SculptedHandCasts02.cs')
        if key=='kind:12:1:Howl':
            files.append(ROOT/'godot/scripts/SculptedHandCasts21.cs')
    if row.get('family')=='Human Warrior':
        files.extend([ROOT/'godot/scripts/SculptedPerformance.cs',ROOT/'godot/scripts/SculptedCarapace.cs'])
        if key in ('kind:0','kind:0:0','kind:0:2:Execute'):
            files.append(ROOT/'godot/scripts/SculptedQuarry.cs')
        if key in ('kind:0:1:Bash','rule:Rally','kind:0:2:Execute','kind:0:3','book:Rourke'):
            files.append(ROOT/'godot/scripts/SculptedVigil.cs')
        if key in ('kind:0:3','kind:0','book:Oswin','book:Rourke'):
            files.append(ROOT/'godot/scripts/SculptedBloodwork.cs')
    if row.get('family')=='Hive Sentinel':
        files.extend([ROOT/'godot/scripts/SculptedPerformance.cs',ROOT/'godot/scripts/SculptedCarapace.cs'])
        if key in ('book:Othik','book:Anukhet'):
            files.append(ROOT/'godot/scripts/SculptedVigil.cs')
        if key in ('book:Othik','book:Khezz'):
            files.append(ROOT/'godot/scripts/SculptedBloodwork.cs')
        if key=='book:Khezz':
            files.append(ROOT/'godot/scripts/SculptedQuarry.cs')
    if row.get('family')=='Plains Kodo':
        files.extend([ROOT/'godot/scripts/SculptedPerformance.cs',ROOT/'godot/scripts/SculptedCarapace.cs'])
        if key=='kind:55:0':
            files.append(ROOT/'godot/scripts/SculptedQuarry.cs')
        if key in ('kind:55:1:Roar','kind:55:1:Quicken','book:Tamka','book:Torob'):
            files.append(ROOT/'godot/scripts/SculptedVigil.cs')
        if key in ('kind:55:1:Roar','book:Noma'):
            files.append(ROOT/'godot/shaders/herd.gdshader')
    if row.get('family')=='Sand Scarab':
        files.extend([ROOT/'godot/scripts/SculptedPerformance.cs',ROOT/'godot/scripts/SculptedCarapace.cs'])
        if key in ('kind:50:0','kind:50:1:Strip'):
            files.append(ROOT/'godot/scripts/SculptedQuarry.cs')
        if key in ('kind:50:1:Bash','book:Djet'):
            files.append(ROOT/'godot/scripts/SculptedVigil.cs')
    if row.get('family')=='Spineback':
        files.extend([ROOT/'godot/scripts/SculptedPerformance.cs',ROOT/'godot/scripts/SculptedCarapace.cs'])
        if key in ('kind:57','kind:57:1:Volley','book:Kraal'):
            files.append(ROOT/'godot/scripts/SculptedBloodwork.cs')
        if key=='kind:57:1:Volley':
            files.append(ROOT/'godot/scripts/SculptedBog.cs')
        if key in ('kind:57','kind:57:0'):
            files.append(ROOT/'godot/scripts/SculptedQuarry.cs')
        if key=='book:Ozu':
            files.append(ROOT/'godot/scripts/SculptedSutures.cs')
    if row.get('family')=='Swarm Gladiator':
        files.extend([ROOT/'godot/scripts/SculptedVigil.cs',ROOT/'godot/scripts/SculptedPerformance.cs',
                      ROOT/'godot/scripts/SculptedCarapace.cs'])
        if key in ('kind:51:0','kind:51:1:Rip',"book:Qar'zul","book:Tal'qir",'book:Vekris'):
            files.append(ROOT/'godot/scripts/SculptedSutures.cs')
        if key=='kind:51:1:Rally':
            files.append(ROOT/'godot/scripts/SculptedHandCasts09.cs')
        if key in ('kind:51:1:Rip','book:Vekris','book:Krixan',"book:Tal'qir",'book:Xoth'):
            files.append(ROOT/'godot/scripts/SculptedBloodwork.cs')
        if key=='kind:51:1:Rip':
            files.extend([ROOT/'godot/scripts/SculptedKennel.cs',ROOT/'godot/scripts/SculptedBog.cs'])
    if row.get('family')=='Thunder Lizard' and key not in ('book:Gorum','book:Banto'):
        files.extend([ROOT/'godot/scripts/SculptedVigil.cs',ROOT/'godot/scripts/SculptedPerformance.cs',
                      ROOT/'godot/scripts/SculptedCarapace.cs'])
        if key in ('kind:56:0','kind:56:1:Brand'):
            files.append(ROOT/'godot/scripts/SculptedSutures.cs')
        if key in ('kind:56:0','kind:56:1:Gust','kind:56:1:Volley'):
            files.append(ROOT/'godot/scripts/SculptedBog.cs')
        if key=='kind:56:1:Gust':
            files.append(ROOT/'godot/scripts/SculptedHandCasts10.cs')
        if key=='kind:56:1:Volley':
            files.append(ROOT/'godot/scripts/SculptedBloodwork.cs')
    if row.get('family')=='Winged Battleguard':
        files.extend([ROOT/'godot/scripts/SculptedVigil.cs',ROOT/'godot/scripts/SculptedPerformance.cs'])
        if key in ('kind:53:0','kind:53:1:Bash'):
            files.append(ROOT/'godot/scripts/SculptedSutures.cs')
        if key in ('kind:53:0','book:Tishet'):
            files.append(ROOT/'godot/scripts/SculptedQuarry.cs')
        if key=='book:Tishet':
            files.append(ROOT/'godot/scripts/SculptedBloodwork.cs')
    if row.get('family')=='Briar Champion':
        files.extend([ROOT/'godot/scripts/SculptedVigil.cs',ROOT/'godot/scripts/SculptedPerformance.cs'])
        if key in ('kind:65:1:Rally','kind:65:1:Mirror'):
            files.append(ROOT/'godot/scripts/SculptedKinds9.cs')
        if key=='kind:65:1:Rally':
            files.append(ROOT/'godot/scripts/SculptedMoves21.cs')
        if key in ('kind:65:0','kind:65:1:Rip','kind:65:1:Bash','kind:65:1:Mirror','book:Oggra'):
            files.append(ROOT/'godot/scripts/SculptedSutures.cs')
        if key in ('kind:65:1:Rip','book:Oggra'):
            files.append(ROOT/'godot/scripts/SculptedBloodwork.cs')
        if key=='kind:65:0':
            files.append(ROOT/'godot/scripts/SculptedQuarry.cs')
        if key=='kind:65:1:Rip':
            files.append(ROOT/'godot/scripts/SculptedKennel.cs')
        if key=='book:Kazrun':
            files.append(ROOT/'godot/scripts/SculptedBreakwater.cs')
    if row.get('family')=='Cinder Imp':
        files.extend([ROOT/'godot/scripts/SculptedVigil.cs',ROOT/'godot/scripts/SculptedPerformance.cs'])
        if key=='kind:64:0':
            files.append(ROOT/'godot/scripts/SculptedHandCasts11.cs')
        if key=='kind:64:1:Nova':
            files.extend([ROOT/'godot/scripts/SculptedHandCasts22.cs',ROOT/'godot/scripts/SculptedBreakwater.cs',
                          ROOT/'godot/scripts/SculptedKinds9.cs'])
        if key=='kind:64:1:Volley':
            files.append(ROOT/'godot/scripts/SculptedBloodwork.cs')
        if key.startswith('book:'):
            files.append(ROOT/'godot/scripts/SculptedKennel.cs')
        if key=='book:Fizzle':
            files.append(ROOT/'godot/scripts/SculptedQuarry.cs')
    if row.get('family')=='Crypt Weaver':
        files.extend([ROOT/'godot/scripts/SculptedVigil.cs',ROOT/'godot/scripts/SculptedPerformance.cs',
                      ROOT/'godot/scripts/SculptedSutures.cs'])
        if key in ('kind:71:0','kind:71:1:Plague','book:Nerubi',"book:Zol'tek"):
            files.append(ROOT/'godot/scripts/SculptedKennel.cs')
        if key=='kind:71:1:Strip':
            files.append(ROOT/'godot/scripts/SculptedQuarry.cs')
        if key in ('kind:71:1:Web','kind:71:1:Plague'):
            files.append(ROOT/'godot/scripts/SculptedKinds9.cs')
    if row.get('family')=='Deep Snapper':
        files.extend([ROOT/'godot/scripts/SculptedPerformance.cs',ROOT/'godot/scripts/SculptedVigil.cs'])
        if key=='kind:61:0':
            files.append(ROOT/'godot/scripts/SculptedQuarry.cs')
        if key in ('kind:61:1:Guard','book:Ullo','book:Basha','book:Drozz'):
            files.append(ROOT/'godot/scripts/SculptedKinds9.cs')
        if key=='kind:61:1:Guard':
            files.append(ROOT/'godot/scripts/SculptedMoves20.cs')
        if key=='kind:61:1:Rip':
            files.extend([ROOT/'godot/scripts/SculptedBloodwork.cs',ROOT/'godot/scripts/SculptedKennel.cs'])
        if key=='book:Krazik':
            files.append(ROOT/'godot/scripts/SculptedSutures.cs')
    if row.get('family')=='Plague Hound':
        files.extend([ROOT/'godot/scripts/SculptedVigil.cs',ROOT/'godot/scripts/SculptedPerformance.cs'])
        if key in ('kind:67:1:Howl','kind:67:1:Plague'):
            files.append(ROOT/'godot/scripts/SculptedHandCasts11.cs')
        if key=='book:Brutus':
            files.append(ROOT/'godot/scripts/SculptedSutures.cs')
        if key in ('kind:67:1:Rip','book:Brutus'):
            files.append(ROOT/'godot/scripts/SculptedBloodwork.cs')
    if row.get('family')=='Restless Spirit':
        files.extend([ROOT/'godot/scripts/RestlessSpiritBody.cs',ROOT/'godot/shaders/spirit_body.gdshader',
                      ROOT/'godot/scripts/SculptedPerformance.cs'])
        if key.startswith('kind:69') and key!='kind:69:1:Purify':
            files.append(ROOT/'godot/scripts/SculptedHandCasts12.cs')
    if row.get('family')=='Stitched Horror':
        files.extend([ROOT/'godot/scripts/SculptedMantle.cs',ROOT/'godot/scripts/SculptedPerformance.cs'])
        if key in ('kind:70:0','kind:70'):
            files.append(ROOT/'godot/scripts/SculptedQuarry.cs')
        if key in ('kind:70','book:Thread'):
            files.append(ROOT/'godot/scripts/SculptedBloodwork.cs')
        if key=='kind:70:1:Mark':
            files.append(ROOT/'godot/scripts/SculptedKinds9.cs')
    passive_controls = {'book:Drazzi':'No critical strike on the basilisk',
                        'book:Sythren':'No damage breaks an allied shield',
                        'book:Bobbin':'The wounded ally remains at half health',
                        'book:Orso':'The bear remains at half health',
                        'book:Oggle':'No ally crosses below half health',
                        'book:Etesia':'No control on another ally',
                        'book:Soot':'The miner is not below half health',
                        'book:Pudding':'Molt has already spent its first hit shield',
                        'book:Murk':'After Sound without a haste event',
                        'book:Aster':'Nest Watch without a surviving low ally',
                        'book:Slag':'Hungry Twins without any shield break',
                        'catalog:Troll Magi:4:Venom Pact':'Venom Pact on an unpoisoned target',
                        'book:Skritch':'Bad Bargain with nothing stolen',
                        'book:Hayate':'Riding the Jet with a foe that gains less than 30 bar',
                        'book:Sparky':'Safety Valve with the walker above half health',
                        'book:Vigdar':'Falling Scree with no hasted attacker',
                        'book:Hawthorn':'Living Fence with no friend below half health',
                        'book:Pala':'War Drum without a friend losing turn bar',
                        'book:Sybil':'Last Word without a foe gaining a shield',
                        'book:Goro':'Family Fury without a heavy blow to an ally',
                        'book:Drask':'Second Pass without an ally hitting a branded foe',
                        'book:Morsel':'Spoiled Meat without a foe receiving direct healing',
                        'book:Heloise':'Rebuttal without a foe using a skill that does no damage',
                        'catalog:Human Wizard:4:Static Lock':'Static Lock on a foe that is not slowed',
                        'book:Durmak':'Unleashed without a foe gaining immunity',
                        'book:Malveth':'Stolen Will without a counter from the foe',
                        'book:Pokka':'Prickly Hide without a direct hit on him',
                        'book:Barnaby':'Blight Carrier without a direct hit on him',
                        'book:Wulfric':'Defiant Remains while his shield holds',
                        'book:Riff':'Scavenger with no kill by an ally',
                        'book:Taji':'Still as Grass after the cat was hit',
                        'book:Morcant':'Dead Man\'s Grip with no fallen ally',
                        'book:Conradin':'Answer in Steel without a direct hit on him',
                        'book:Torvald':'Watchtower without a critical hit on an ally',
                        'book:Bryony':'Closed Bud at the 40 percent threshold',
                        'book:Oldsnap':'Bank Watch without an attack on the lowest ally',
                        'book:Yesun':'Pathfinder without a grant of party haste',
                        'book:Lark':'Second Helpings without a killing blow',
                        'book:Pearl':'Hard Carapace without a critical hit on self',
                        'book:Tusk':'No retaliation at half health',
                        'book:Iksu':'Scent of Blood at the threshold',
                        'book:Bracken':'White Sentinel without a qualifying direct attack',
                        'book:Oswin':'Shieldwall Turn without a stunned ward',
                        'kind:0:3':'Last Bastion without a wound',
                        'book:Othik':'Brood Reflex with no injured ward',
                        'book:Dun':'Thunder Hoof without a provoked ally',
                        'book:Nebet':'Buried Trap without a glancing blow',
                        'book:Kraal':'Raised Spines without a direct hit',
                        'book:Xoth':'Crowd Favorite without a qualifying ally hit',
                        'book:Drumm':'Discharge without an enemy bar reduction',
                        'book:Qirasha':'Royal Escort without a threatened ally',
                        'book:Kazrun':'Blood Price without a branded action',
                        'book:Zob':'Lamp Oil without a poison tick',
                        "book:Zol'tek":'Final Clutch without a cleanse',
                        'book:Basha':'Pearl Trap without a shield hit',
                        'book:Bones':'Sickbed without a heal',
                        'book:Marion':'Vigil without danger',
                        'book:Molar':'Sinkhole without an extra turn',
                        'book:Thread':'Mend the Seam without critical damage'}
    two_films,two_problems = two_matter.quiet(key,row,PROOF,video)
    files.extend(two_films)
    blockers.extend(two_problems)
    from three_casts import THREE_PASSIVES,three_files
    passive_controls.update(THREE_PASSIVES);files.extend(three_files(key))
    if key in passive_controls:
        first=row['image']
        for speed in (1,2,3):
            branch=PROOF/'branches'/'off'/f'{speed}x'
            files.append(branch/video)
            log=branch/f'{first:04}-{first+1:04}.log'
            lines=log.read_text('utf8').splitlines() if log.exists() else []
            if (f'STUDY NO TRIGGER {tour}' not in lines or
                    'SCULPT PASS 1 of 1309' not in lines or
                    any(line.startswith(('STUDY AUDIO ', 'ERROR:')) for line in lines)):
                blockers.append(f'Check {passive_controls[key]} at {speed}x')
    if row.get('family')=='Wandering Shade':
        files.append(ROOT/'godot/scripts/SculptedMantle.cs')
        if captures[1].get(row['image'],(None,None))[1]!='10553':
            blockers.append('Check the visible Shade body with the intact base texture')
        if key=='book:Veil':
            for speed in (1,2,3):
                log=PROOF/f'PassiveOff{speed}.log'
                lines=log.read_text('utf8').splitlines() if log.exists() else []
                if ('STUDY NO TRIGGER book:Veil' not in lines or any(
                        s.startswith('STUDY AUDIO book:Veil ') for s in lines)):
                    blockers.append(f'Check silence when Stolen Shadow does not trigger at {speed}x')
    if row.get('family')=='Earth Warden':
        body_log=PROOF/'SingleBody.log'
        checks=body_log.read_text('utf8').splitlines() if body_log.exists() else []
        required={f'WARDEN PASS {display} {speed}x' for display in (171,8550,11712) for speed in (1,2,3)}
        if not required.issubset(checks) or any('Exception' in line or 'ERROR:' in line for line in checks):
            blockers.append('Check single Earth Warden body through death and revival')
        stamp(sorted(required.intersection(checks)))
        files.append(ROOT/'godot/scripts/WardenBodyTest.cs')
        files.append(ROOT/'godot/scripts/EarthWardenBody.cs')
    if key in ('kind:79','book:Tiderock'):
        files.append(ROOT/'godot/shaders/mantle.gdshader')
    if key in ('basic:Sunder','kind:79:1:Bash','kind:79'):
        files.append(ROOT/'godot/scripts/SculptedQuarry.cs')
    if key=='kind:79:1:Bash':
        files.append(ROOT/'godot/scripts/SculptedPhalanx.cs')
    if key in ('kind:78:0','kind:78:1:Gust','kind:77:0','kind:77:1:Volley'):
        files.append(ROOT/'godot/scripts/SculptedWeather.cs')
    if key=='kind:74:0':
        files.append(ROOT/'godot/scripts/SculptedHandCasts12.cs')
    if key=='book:Piri':
        files.append(ROOT/'godot/shaders/hatch_fire.gdshader')
    files.extend(two_matter.depends(key))
    for speed in (1,2,3):
        if speed>1:
            files.append(PROOF/f'reel-{speed}x'/video)
        # Count direct targets in the normal three-on-two fixture. Self rewards
        # and passive triggers can be separate from the struck row.
        required={'One foe':1,'All foes':2,'Party':3,'Two foes':2,'Two allies':2,
                  'One ally':1,'Fallen ally':1,'Self':1,'Self and all foes':2}.get(row.get('target'))
        if required:
            normal=PROOF/('reel' if speed==1 else f'reel-{speed}x')
            if normal not in branches:
                branches[normal]=branch_index(normal)
            evidence=branches[normal].get(row['image'])
            if not evidence or evidence[0]!=tour or not matching_targets(evidence[2],tour,required):
                blockers.append(f'Expected {required} recipients in the normal film at {speed}x')
        actual,rig = captures[speed].get(row['image'],(None,None))
        if actual!=tour:
            blockers.append(f'No matching {speed}x capture record')
        elif rig!=captures[1].get(row['image'],(None,None))[1]:
            blockers.append(f'Casting body changed at {speed}x')
    mix = mixes.get(tour)
    if not row.get('sound') or not mix:
        blockers.append('No matching sound film')
    else:
        files.extend(folder/'Spellcraft-frames'/film for film in films)
        suffixes=['','-cut'] if 'cut' in mix else ['']
        suffixes.extend('-'+variant for variant in mix.get('variants',[]))
        for suffix in suffixes:
            files.extend(BANK/f"{mix['id']}{suffix}-{s}.wav" for s in (1,2,3))
        stamp(mix)
        for speed in (1,2,3):
            if f'STUDY AUDIO {tour} {speed}x' not in playback[speed]:
                blockers.append(f'No {speed}x playback evidence')
            for variant in mix.get('variants',[]):
                branch=PROOF/'branches'/variant/f'{speed}x'
                files.append(branch/video)
                if branch not in branches:
                    branches[branch]=branch_index(branch)
                entry=branches[branch].get(row['image'])
                if entry is not None:
                    recorded,body,lines=entry
                    if variant!='single' and row.get('target')=='All foes' and not matching_targets(lines,tour,2):
                        blockers.append(f'Check both enemy recipients in {variant} at {speed}x')
                    if variant=='single' and not matches_single_fixture(lines,tour):
                        blockers.append(f'Wrong recipient count in single film at {speed}x')
                    if (recorded!=tour or body!=captures[1].get(row['image'],(None,None))[1]
                        or f'STUDY BRANCH {tour} {variant} {speed}x' not in lines
                        or f'STUDY AUDIO {tour} {speed}x' not in lines):
                        blockers.append(f'Wrong {variant} {speed}x playback')
                else:
                    blockers.append(f'No {variant} {speed}x capture')
        if 'cut' in mix:
            for speed in (1,2,3):
                log = PROOF/('ListenCut.log' if speed==1 else f'Interrupt{speed}.log')
                if not log.is_file() or f'STUDY AUDIO {tour} {speed}x cut' not in log.read_text('utf8').splitlines():
                    blockers.append(f'No interrupted {speed}x playback evidence')
                if speed>1:
                    files.append(PROOF/f'Interrupt{speed}.mp4')
    files.extend(lead_matter.depends(key))
    for path in files:
        # A complete fragment shader can be smaller than a kilobyte.
        # Check source structure independently of the media truncation guard.
        shader=path.suffix=='.gdshader'
        small_source=path.suffix=='.cs' and path.is_file() and path.stat().st_size<1000
        if not path.is_file() or (not shader and not small_source and path.stat().st_size<1000):
            blockers.append(f'Missing {path.parent.name}/{path.name}')
        elif small_source and not complete_helper(path.read_text('utf8')):
            blockers.append(f'Incomplete C# source {path.name}')
        elif shader and not complete_shader(path.read_text('utf8')):
            blockers.append(f'Incomplete shader {path.name}')
        else:
            stamp([path.parent.name,path.name,hashlib.sha256(path.read_bytes()).hexdigest()])
    for line in two_matter.way(key):stamp(line)
    return digest.hexdigest()[:24],blockers


def matches_single_fixture(lines,tour):
    # Lullaby targets both guards but only one falls asleep. Scab and
    # Gullet face a single enemy, while Peat attacks one with one slowed.
    count={'book:Halden':1,'book:Gervais':1,'book:Bryony':1,'book:Thessa':3,'book:Oldsnap':1,'book:Mako':2,'retained:kind:29:1:Rip':1,'book:Agatha':2,'book:Khasar':1,'book:Yesun':3,'book:Grunter':1,'retained:kind:24:1:Rip':1,'retained:kind:21:1:Rip':1,'book:Kiri':1,'book:Zathris':1,'book:Silas':1,'book:Lilika':2,'book:Scab':1,'book:Gullet':1,'book:Peat':1,'book:Nix':1,'book:Echo':1,'book:Krixan':1,'catalog:Core Hound:2:Cinder Collar':1,'retained:kind:53:1:Aegis':1,'retained:kind:49:1:Aegis':1}.get(tour)
    # Agent Two. Last Sheaf kills its one target and the healthiest survivor takes the rest.
    # Nocturne has two friends left standing. The last ones have one foe on the lawn. Silver Arrow has one target.
    count={'book:Chaff':1,'book:Galespire':1,'book:Viper':1,'book:Noctua':2,'book:Rassik':1,'book:Auril':1,'book:Nyxar':1,'book:Arannis':1,'book:Calion':1,'catalog:Anubisath Sentinel:2:Gate Watch':1,'book:Khepra':1,'book:Rahel':1,'catalog:Human Paladin:2:Shelter':1}.get(tour,count)
    events=[s for s in lines if s.startswith(f'BOOK STUDY {tour} · ')]
    return count is not None and len(events)==1 and events[0].endswith(f' · {count} recipients')


def complete_helper(code):
    # A compiled partial class may be much smaller than a film or sound.
    # Guard against an empty or cut-off helper before hashing the exact bytes.
    return ('namespace ScrollsAndSlots;' in code and 'partial class Valley' in code
            and code.count('{')==code.count('}')>=2 and code.rstrip().endswith('}'))


def complete_shader(code):
    return ('shader_type ' in code and 'void fragment(' in code and
            code.count('{')==code.count('}')>0 and code.rstrip().endswith('}'))


def evaluate(plan, revision, observations, blockers):
    results = {}
    for part in TESTS:
        expected = plan.get(part,'').strip()
        record = observations.get((revision,part))
        state = 'Unchecked' if expected else 'Plan missing'
        note = ''
        if record:
            note = record['observation']
            if expected:
                state = record['result']
        results[part] = [state,expected,note]
    passed = sum(x[0]=='Pass' for x in results.values())
    state = 'Fix' if any(x[0]=='Fail' for x in results.values()) else (
        'Ready' if passed==len(TESTS) and not blockers else 'Blocked')
    return dict(state=state,passed=passed,parts=results,blockers=blockers,revision=revision)


def compile_review(folder, casts, clips, mixes):
    groups = defaultdict(list)
    for r in casts:
        groups[r['proposed_key']].append(r)
    plans = index(rows('cast-intent.psv'),['key'])
    checks = index(rows('cast-checks.psv'),['key','revision','part'])
    require(all(k in groups for k, in plans),'Unknown cast plan')
    by_key = defaultdict(dict)
    for (key,revision,part),record in checks.items():
        require((key,) in plans and part in TESTS and revision, (key,part))
        require(record['result'] in ('Pass','Fail') and record['observation'].strip(),record)
        by_key[key][revision,part] = record
    reports = {}
    # One snapshot per run. No state survives a new capture or verification.
    branches = {}
    captures = capture_index(PROOF)
    homes = frozenset(spell_colour.spell_homes(r['source'] for r in casts))
    playback = {}
    for speed in (1,2,3):
        log = PROOF/f'Listen{speed}.log'
        playback[speed] = set(log.read_text('utf8').splitlines()) if log.is_file() else set()
    for key,group in groups.items():
        plan = plans.get((key,),{})
        revision,issues = inspect(folder,clips.get(key,[]),group,plan,mixes,captures,playback,branches) if plan else ('',['Write the performance brief'])
        issues = [*issues,*lead_matter.blocks(key,revision)]
        issues = [*issues,*two_matter.blocks(key,revision)]
        # Rule 13, in every element that uses the spell. No typed note can stand in for it.
        issues = [*issues,*spell_colour.blocks(key,{r['element'] for r in group},*spell_colour.spell_homes([group[0]['source']]),homes)]
        report = evaluate(plan,revision,by_key[key],issues)
        if by_key[key] and not any(version==revision for version,_ in by_key[key]):
            report['blockers'].append('Evidence changed. Recheck this version.')
        reports[key] = report
    with sqlite3.connect(folder/'Spellcraft.sqlite') as db, (folder/'Spellcraft-checklist.csv').open('w',encoding='utf-8-sig',newline='') as out:
        db.execute('drop table if exists cast_check')
        db.execute('''create table cast_check(cast_key,revision,stage,criterion,expected,result,observation,
            readiness,blockers,primary key(cast_key,stage))''')
        writer = csv.writer(out)
        writer.writerow(['Family','Spell','Visual direction','Key','Revision','Stage','Criterion','Expected','Result','Observation','Readiness','Blockers'])
        for key,report in reports.items():
            r = groups[key][0]
            for part,(result,expected,note) in report['parts'].items():
                record = [key,report['revision'],part,TESTS[part],expected,result,note,report['state'],' / '.join(report['blockers'])]
                db.execute('insert into cast_check values(?,?,?,?,?,?,?,?,?)',record)
                writer.writerow([r['family'],r['title'],r['motion'],*record])
    return dict(tests=TESTS,reports=reports)


if __name__=='__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('folder',type=Path)
    parser.add_argument('keys',nargs='+')
    args = parser.parse_args()
    from gallery import build
    payload = build(args.folder,PROOF,ROOT/'_work/review/disposable',reel=True)
    failed = False
    for key in args.keys:
        report = payload['reports'][key]
        print(key,report['revision'],report['state'],report['passed'],'/',len(TESTS))
        for part,(result,expected,note) in report['parts'].items():
            print(part,result,note or expected or TESTS[part])
        for problem in report['blockers']:
            print('Blocked:',problem)
        failed |= report['state']!='Ready'
    raise SystemExit(int(failed))
