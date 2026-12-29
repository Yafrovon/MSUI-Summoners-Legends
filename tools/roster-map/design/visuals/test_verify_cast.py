"""Run with python tools/roster-map/design/visuals/test_verify_cast.py."""
import json
import os
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch
from verify_cast import TESTS, branch_index, capture_index, evaluate, inspect


class ReviewTests(unittest.TestCase):
    def test_group_cast_requires_two_enemy_recipients(self):
        from verify_cast import matching_targets
        one='BOOK STUDY book:Oats · Herd Rush · 1 recipients'
        both=one.replace('1 recipients','2 recipients')
        self.assertTrue(matching_targets([both],'book:Oats',2))
        self.assertTrue(matching_targets([one],'book:Oats',1))
        self.assertFalse(matching_targets([both],'book:Oats',3))
        for evidence in ([],[one],[one,both],[both.replace('Oats','Grunter')]):
            self.assertFalse(matching_targets(evidence,'book:Oats',2))

    def test_partial_branch_recapture_preserves_neighbors_and_requires_current_log(self):
        with tempfile.TemporaryDirectory() as tmp:
            folder=Path(tmp)
            old=folder/'a.json'
            old.write_text(json.dumps(dict(first=2,keys=['b','c','d'],rigs={'c':'old'})))
            old.with_suffix('.log').write_text('first')
            os.utime(old,(100,100))
            new=folder/'b.json'
            new.write_text(json.dumps(dict(first=3,keys=['c'],rigs={'c':'new'})))
            slots=branch_index(folder)
            self.assertEqual(slots,{2:('b',None,['first']),3:('c','new',[]),4:('d',None,['first'])})
            new.with_suffix('.log').write_text('replay')
            self.assertEqual(branch_index(folder)[3],('c','new',['replay']))

    def setUp(self):
        self.plan = dict(TESTS)
        self.records = {('v1',name):dict(result='Pass',observation='test fixture') for name in TESTS}

    def state(self,version='v1',issues=()):
        return evaluate(self.plan,version,self.records,issues)['state']

    def test_short_helper_is_hashed_only_when_complete(self):
        from verify_cast import complete_helper
        helper='namespace ScrollsAndSlots; public partial class Valley { void Apply(){} }'
        self.assertTrue(complete_helper(helper))
        for broken in ('',helper[:-2],helper.replace('void Apply(){}','')):
            self.assertFalse(complete_helper(broken))

    def test_all_checks_required(self):
        self.assertEqual(self.state(),'Ready')
        for name in TESTS:
            item = self.records.pop(('v1',name))
            self.assertEqual(self.state(),'Blocked')
            self.records['v1',name] = dict(item,result='Fail')
            self.assertEqual(self.state(),'Fix')
            self.records['v1',name] = item

    def test_missing_plan(self):
        del self.plan['Exit']
        self.assertEqual(self.state(),'Blocked')

    def test_changed_evidence(self):
        self.assertEqual(self.state('v2'),'Blocked')

    def test_missing_audio_even_if_marked_pass(self):
        self.assertEqual(self.state(issues=['No matching sound film']),'Blocked')

    def test_wrong_colours_block_a_spell_that_passes_everything_else(self):
        """Through compile_review itself, so that taking the colour check out of it fails here."""
        import spell_colour
        from verify_cast import compile_review
        group=[dict(proposed_key='book:Vorga',tour_key='book:Vorga',source='godot/scripts/SculptedThreeWyrm.cs:10',
                    element=e,family='Frost Wyrm',title='Cold Hunger',motion='') for e in ('Dark','Water')]
        home='SculptedThreeWyrm.cs'
        now=spell_colour.stamp(home,frozenset([home]),[])
        self.assertTrue((spell_colour.SCRIPTS/home).is_file())
        plans=[dict(TESTS,key='book:Vorga')]
        checks=[dict(key='book:Vorga',revision='v1',part=part,result='Pass',observation='test fixture') for part in TESTS]
        def review(dark='Pass',stamp=now,looks=('Dark','Water'),missing=()):
            row=dict(key='book:Vorga',stamp=stamp,why='71% of its colour is outside Dark',shaders='',picture='p.webp')
            results={('book:Vorga',e):dict(row,element=e,result=dark if e=='Dark' else 'Pass') for e in ('Dark','Water') if e not in missing}
            seen={('book:Vorga',e):dict(key='book:Vorga',element=e,stamp=now,picture='p.webp',colours='violet body, black iron',result='Pass') for e in looks}
            with tempfile.TemporaryDirectory() as tmp, patch('verify_cast.PROOF',Path(tmp)), \
                    patch('verify_cast.rows',lambda name:plans if name=='cast-intent.psv' else checks), \
                    patch('verify_cast.inspect',lambda *a:('v1',[])), patch('verify_cast.lead_matter.blocks',lambda *a:[]), \
                    patch('verify_cast.two_matter.blocks',lambda *a:[]), patch('spell_colour.judged',lambda:results), \
                    patch('spell_colour.looked',lambda:seen), patch('verify_cast.sqlite3.connect') as connect:
                connect.return_value.__enter__.return_value.execute.return_value=None
                return compile_review(Path(tmp),group,{},{})['reports']['book:Vorga']
        right=review()
        self.assertEqual((right['state'],right['blockers']),('Ready',[]))
        for wrong,words in ((review(dark='Fail'),'wrong in Dark'),(review(stamp='older code'),'code changed'),
                            (review(missing=('Water',)),'not checked in Water'),(review(looks=('Dark',)),'look at its picture in Water')):
            self.assertEqual(wrong['passed'],len(TESTS))          # Ten typed passes and it still is not ready.
            self.assertEqual(wrong['state'],'Blocked')
            self.assertTrue(any(words in b for b in wrong['blockers']),wrong['blockers'])

    def test_a_changed_colour_step_makes_every_older_check_old(self):
        from verify_cast import COLOUR_STEP
        self.assertTrue(all(p.is_file() for p in COLOUR_STEP))
        row=dict(proposed_key='book:Amelith',tour_key='book:Amelith',family='Sun Priest',source='godot/scripts/SculptedCathedral.cs:10',
                 proxy=False,image=1,member='Amelith',base='',awakened='',motion='')
        with tempfile.TemporaryDirectory() as tmp, patch('verify_cast.PROOF',Path(tmp)):
            step=Path(tmp)/'ElementWear.cs'
            step.write_text('one')
            with patch('verify_cast.COLOUR_STEP',[step]):
                revision=lambda:inspect(Path(tmp),[],[row],self.plan,{},capture_index(Path(tmp)),{})[0]
                old=revision()
                self.assertEqual(old,revision())
                step.write_text('two')
                self.assertNotEqual(old,revision())

    def test_warden_requires_all_bodies_and_speeds(self):
        with tempfile.TemporaryDirectory() as tmp, patch('verify_cast.PROOF', Path(tmp)):
            folder=Path(tmp)
            row=dict(proposed_key='book:Dawnrock',tour_key='book:Dawnrock',family='Earth Warden',
                     source='godot/scripts/SculptedMantle.cs',proxy=False,image=745,
                     member='Dawnrock',base='',awakened='',motion='')
            log=folder/'SingleBody.log'
            message='Check single Earth Warden body through death and revival'
            def issues():
                return inspect(folder,[],[row],self.plan,{},capture_index(folder),{})[1]
            self.assertIn(message,issues())
            lines=[f'WARDEN PASS {display} {speed}x' for display in (171,8550,11712) for speed in (1,2,3)]
            for index in range(len(lines)):
                log.write_text('\n'.join(lines[:index]+lines[index+1:]+[lines[(index+1)%9]]))
                self.assertIn(message,issues())
            log.write_text('\n'.join(lines))
            self.assertNotIn(message,issues())
            log.write_text('\n'.join(lines+['ERROR: duplicated mesh']))
            self.assertIn(message,issues())

    def test_shade_rig_and_passive_silence(self):
        with tempfile.TemporaryDirectory() as tmp, patch('verify_cast.PROOF', Path(tmp)):
            root=Path(tmp)
            row=dict(proposed_key='book:Veil',tour_key='book:Veil',family='Wandering Shade',
                     source='godot/scripts/SculptedNightfall.cs',proxy=False,image=717,
                     member='Veil',base='',awakened='',motion='')
            def issues(rig):
                captures={speed:{717:('book:Veil',rig)} for speed in range(1,4)}
                return inspect(root,[],[row],self.plan,{},captures,{})[1]
            body='Check the visible Shade body with the intact base texture'
            quiet='Check silence when Stolen Shadow does not trigger at 3x'
            self.assertIn(body,issues('4870'))
            self.assertNotIn(body,issues('10553'))
            self.assertIn(quiet,issues('10553'))
            log=root/'PassiveOff3.log'
            log.write_text('STUDY NO TRIGGER book:Veil\nSTUDY AUDIO book:Veil 3x')
            self.assertIn(quiet,issues('10553'))
            log.write_text('STUDY NO TRIGGER book:Veil\nSTUDY AUDIO book:Kharzul 3x')
            self.assertNotIn(quiet,issues('10553'))

    def test_sinkhole_requires_three_quiet_control_runs(self):
        with tempfile.TemporaryDirectory() as tmp, patch('verify_cast.PROOF', Path(tmp)):
            root=Path(tmp)
            row=dict(proposed_key='book:Molar',tour_key='book:Molar',family='Tunnel Worm',
                     source='godot/scripts/SculptedBurrows.cs',proxy=False,image=700,
                     member='Molar',base='',awakened='',motion='')
            def issues():
                return inspect(root,[],[row],self.plan,{},capture_index(root),{})[1]
            valid='STUDY NO TRIGGER book:Molar\nSCULPT PASS 1 of 1309\n'
            for speed in (1,2,3):
                log=root/'branches'/'off'/f'{speed}x'/'0700-0701.log'
                log.parent.mkdir(parents=True)
                message=f'Check Sinkhole without an extra turn at {speed}x'
                self.assertIn(message,issues())
                for bad in (valid.replace('Molar','Veil'),valid+f'STUDY AUDIO book:Molar {speed}x',
                            valid+'ERROR: stray reaction',valid.splitlines()[0]):
                    log.write_text(bad)
                    self.assertIn(message,issues())
                log.write_text(valid)
                self.assertNotIn(message,issues())

    def test_single_recipient_footage(self):
        from verify_cast import matches_single_fixture
        line='BOOK STUDY book:Scab · Fever Run · 1 recipients'
        self.assertTrue(matches_single_fixture([line],'book:Scab'))
        harvest='BOOK STUDY book:Zathris · Sour Harvest · 1 recipients'
        self.assertTrue(matches_single_fixture([harvest],'book:Zathris'))
        self.assertFalse(matches_single_fixture([harvest.replace('1','2')],'book:Zathris'))
        lullaby='BOOK STUDY book:Lilika · Lullaby · 2 recipients'
        self.assertTrue(matches_single_fixture([lullaby],'book:Lilika'))
        self.assertFalse(matches_single_fixture([lullaby.replace('2','1')],'book:Lilika'))
        for events in ([],[line,line],[line.replace('Scab','Gullet')],[line.replace('1','2')]):
            self.assertFalse(matches_single_fixture(events,'book:Scab'))

    def test_small_shader(self):
        from verify_cast import complete_shader
        code='shader_type spatial;\nvoid fragment(){ALBEDO=vec3(1.0);}'
        self.assertTrue(complete_shader(code))
        for partial in ('',code[:-1],code.split('void')[0],code.replace('fragment','vertex')):
            self.assertFalse(complete_shader(partial))

    def test_partial_recapture_and_fast_body_change(self):
        with tempfile.TemporaryDirectory() as tmp:
            root=Path(tmp)
            for name in ('reel','reel-2x','reel-3x'):
                dest=root/name
                dest.mkdir()
                original=dest/'large.json'
                original.write_text(json.dumps(dict(first=8,keys=['a','b'],rigs={'b':'32'})))
                os.utime(original,(10,10))
            (dest/'single.json').write_text(json.dumps(dict(first=9,keys=['b'],rigs={})))
            captures=capture_index(root)
            self.assertEqual(captures[3][8],('a',None))
            self.assertEqual(captures[3][9],('b',None))
            row=dict(proposed_key='b',tour_key='b',proxy=False,source='not-installed',
                     image=9,member='',base='',awakened='',motion='')
            _,issues=inspect(root,[],[row],self.plan,{},captures,{})
            self.assertIn('Casting body changed at 3x',issues)
            self.assertNotIn('Casting body changed at 2x',issues)


if __name__=='__main__':
    unittest.main()
