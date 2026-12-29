"""The gate for quality rules 1 and 58 must refuse what it is there to refuse."""
import unittest

import lead_matter as gate

KEY='book:Hargan'
GOOD=dict(key=KEY,material='m',builds='b',consumes='c',compared='a',revision='r1',still='x.jpg',result='Pass',observation='o',ground='g')


class Gate(unittest.TestCase):
    def setUp(self):
        self.stills=gate.STILLS;gate.STILLS=type('Folder',(),{'__truediv__':lambda s,n:type('File',(),{'is_file':lambda f:n=='x.jpg'})()})()

    def tearDown(self):gate.STILLS=self.stills

    def ask(self,revision='r1',grounds=(KEY,),**change):
        return gate.blocks(KEY,revision,{KEY:{**GOOD,**change}},grounds)

    def test_a_complete_record_passes(self):self.assertEqual(self.ask(),[])
    def test_a_cast_outside_the_table_is_left_alone(self):self.assertEqual(gate.blocks('book:Nobody','r1',{},()),[])
    def test_a_retained_key_is_the_same_cast(self):self.assertTrue(gate.blocks('retained:'+KEY,'r2',{KEY:GOOD},(KEY,)))
    def test_an_old_version_is_refused(self):self.assertTrue(self.ask('r2'))
    def test_a_failure_is_refused(self):self.assertTrue(self.ask(result='Fail'))
    def test_a_missing_still_is_refused(self):self.assertTrue(self.ask(still='y.jpg'))
    def test_every_part_must_be_written(self):
        for field in ('material','builds','consumes','compared','observation','ground'):
            with self.subTest(field):self.assertTrue(self.ask(**{field:' '}))
    def test_a_ground_that_is_not_built_is_refused(self):self.assertTrue(self.ask(grounds=()))
    def test_its_own_material_needs_a_note_that_says_so(self):
        plain={'book:Censured':{**GOOD,'key':'book:Censured'}};own={'book:Censured':{**GOOD,'key':'book:Censured','material':gate.OWN+'a burning quill'}}
        self.assertTrue(gate.blocks('book:Censured','r1',plain,('book:Censured',)));self.assertEqual(gate.blocks('book:Censured','r1',own,('book:Censured',)),[])
    def test_aloft_and_grounded_is_refused(self):
        self.assertTrue(self.ask(ground=gate.ALOFT+'it is thrown'))
        self.assertEqual(self.ask(ground=gate.ALOFT+'it is thrown',grounds=()),[])


class Depends(unittest.TestCase):
    """A change to the way a caster takes, or to a second ground, has to reopen the checks."""
    def names(self,key):return [p.name for p in gate.depends(key)]
    def test_a_moving_caster_is_bound_to_its_road(self):
        for key in ('kind:16:0','retained:kind:16:0','book:Vaeros'):
            with self.subTest(key):self.assertIn('CasterRoads.cs',self.names(key));self.assertIn('RoadsDragons.cs',self.names(key))
    def test_a_second_ground_is_bound_to_its_own_helper(self):
        self.assertIn('KindledWork.cs',self.names('book:Kragg'));self.assertIn('KindledHalls.cs',self.names('book:Kragg'))
    def test_a_cast_that_neither_moves_nor_was_rebuilt_is_left_alone(self):self.assertEqual(self.names('book:Nobody'),[])
    def test_an_older_cast_is_bound_to_what_its_review_added(self):
        names=self.names('book:Pickles')
        for name in ('HallowedWork.cs','HallowedFive.cs','EnchantedGround.cs','enchanted_ground.gdshader'):
            with self.subTest(name):self.assertIn(name,names)
        for key in ('book:Lumi','retained:kind:59:0'):
            with self.subTest(key):self.assertIn('hem_out.gdshader',self.names(key));self.assertIn('HallowedFive.cs',self.names(key))
        self.assertIn('CasterRoads.cs',self.names('kind:59:0'));self.assertNotIn('CasterRoads.cs',self.names('book:Lumi'))
    def test_a_light_that_thins_out_over_the_turf_is_bound_to_its_shader(self):
        for name in ('HallowedFeather.cs','feather_glow.gdshader'):
            with self.subTest(name):self.assertIn(name,self.names('book:Skarven'))
        self.assertNotIn('feather_glow.gdshader',self.names('book:Lumi'))
    def test_an_edge_drawn_again_is_bound_to_its_new_design(self):
        self.assertIn('HallowedRelit.cs',self.names('book:Vaeros'));self.assertIn('hem_out.gdshader',self.names('kind:22:0'))
        self.assertNotIn('HallowedRelit.cs',self.names('book:Lumi'))
    def test_a_rebuilt_cast_is_not_bound_to_the_older_ones(self):self.assertNotIn('HallowedWork.cs',self.names('book:Kragg'))
    def test_every_road_and_ground_has_one_home(self):
        for call in ('Work','Ground','Go','Edge','Feather','Relit'):self.assertTrue(gate.homes(call))


class Records(unittest.TestCase):
    def test_every_record_names_files_that_exist(self):
        for key in gate.records():
            with self.subTest(key):
                files=gate.depends(key);row=gate.records()[key]
                if not (row['material'].startswith(gate.OWN) and row['ground'].startswith(gate.ALOFT)):self.assertTrue(files)
                for path in files:self.assertTrue(path.is_file(),path)


if __name__=='__main__':unittest.main()
