# Spell colour review brief

This is the original brief. See the [review record](SPELL-COLOUR.md) for the current status.

You are fixing spell colours in MSUI: Summoner's Legends. Work only in the project checkout.

THE PROBLEM
A spell must follow the element of whoever casts it. Nico decided this on 19 December. About 350 of 1,309 preview spells break it, for example a Fire caster throwing bright blue water. The rule was written down the whole time. The agents before you ignored it, none of their checks tested it, and they still reported every spell as passed. Nico had to find it. Your job is to fix the colours and to make that impossible to repeat.

READ FIRST
1. AGENTS.md and ONGOING_SPEC.md (U7b to U7d, W6)
2. docs/SPELL-COLOUR.md: the evidence, six known bad spells, four ways colours get past the palette, the project's real state and the tools
3. docs/PRODUCT-SPEC.md: "Element palettes on casts" and all of "Basic quality rules for sculpted spells"
4. "Before showing a spell" in tools/roster-map/design/visuals/README.md

Then send Nico one short message: the rule in your own words, and what you will do in stage 1. Do not wait for a reply.

THE RULE
- Magic takes the caster's element: flame, water, light, glow, ground effects, energy, conjured creatures and conjured objects.
- Use the element's whole palette. A flat wash of one colour is also a failure.
- Stone, bone, iron, wood and smoke stay quiet, leaning slightly to the element as the palette already does.
- A piece keeps its own colour only if that colour is what makes it recognisable. Write each exception in a list with its reason. Glowing or conjured pieces cannot be exceptions.
- A spell shared by several elements must be right in every one of them. That is 2,280 spell and element pairs, not 1,309 films.
- Named bosses keep their own colours.
- Change colours only. Keep each spell's design, movement, timing and sound.

STAGE 1: BUILD THE CHECK. FIX NOTHING YET.
- Write a check that covers all 2,280 pairs and all four routes in docs/SPELL-COLOUR.md. Try reading the final colours from the built pieces and materials in a headless run first, because that opens no game windows. Colours inside shader files need their own test.
- It must fail all six known bad spells. It must pass at least ten spells, two per element, that you have looked at and found right. If it does either wrongly, fix the check, never the examples.
- Look at 30 spells picked at random from its passes and 30 from its failures. Report how often it was wrong.
- Make it a required part of verify_cast.py, so no spell can be ready without it. Add a test that proves a wrong-coloured spell is blocked.
- Go through every numbered spell rule in PRODUCT-SPEC. List which ones no check tests. Only list them.
STOP. Show Nico the real number of failures, the check's error rate and the list of untested rules. Wait for a yes.

STAGE 2: TEN SPELLS
- Fix ten: the six known bad ones and four more, so that all five elements and all four routes are covered.
- Prefer one repair at the shared source over hundreds of separate edits. Do not simply delete every Tone=null line. Some of those spells are already drawn in the right element.
- Show Nico one picture sheet: before and after, side by side, at the moment the spell is largest. Show a shared spell in every element that uses it.
STOP. Wait for Nico to say the ten look right. If not, redo these ten. Do not start on the rest.

STAGE 3: THE REST
- Fix everything the check fails, then look at a still of every changed spell in every element that uses it. The check passing is not enough, and neither is looking without the check.
- Work with stills. Do not film yet.
STOP. Tell Nico what changed, what you are unsure about, and how long filming would take with how many game windows. Wait for a yes.

STAGE 4: FILM ONCE, THEN RECORD
- Film each spell that needs it one time, after its code is final. Another 1,247 spells also need their checks recorded again because shared code changed. docs/SPELL-COLOUR.md explains what is stale. Do both jobs in this one pass.
- Record the ten existing checks and the new colour check for what you actually looked at. Finish with the full test list in docs/VERIFICATION.md.

LIMITS
- Never run more than three game windows at once. Nico has complained about this. Say before you start any run longer than five minutes, what it is for and how long it takes.
- Do not build or edit scripts while filming.
- Other projects run python on this computer. Stop only programs you started.
- Work alone, without subagents. Do not commit, push, publish, delete or clean up anything. Many files here are not in Git, so check that a name is free before creating a file.
- Nico will not review sound. This work should not change any.

HOW TO REPORT
- Never write "passed", "done" or "all" without the number checked, the total and how it was checked. "Not checked" is an acceptable answer. A false pass is not.
- If you break a rule or find that an earlier report of yours was wrong, say so first.
- If you think a written rule should not apply, ask. Do not decide it yourself and mention it later.
- Keep messages short and in plain words. Update docs/SPELL-COLOUR.md at the end of each stage.
