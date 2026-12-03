"""Global event maintenance: real exporter in isolated roots; no gameplay/database."""
from pathlib import Path
import json,os,shutil,subprocess,time,unittest,uuid
from test_function_maintenance import patch_row
ROOT=Path(__file__).resolve().parents[3]
GROUP=next(g for g in json.loads((ROOT/'unitydata/tools/unity-owned-tables.json').read_text(encoding='utf-8'))['groups'] if g['group']=='GlobalEvents')
OUTPUTS=[p+'/'+n+'.json' for p in ['unitydata/export/server/generated/json_server','unityserver/config/json','unitydata/export/client/source/Configs','unityclient/Assets/Resources/ProjectXData/Configs'] for n in ['event','daily']]+[p+'/daily_tasks.json' for p in ['unitydata/export/client/source/Tasks','unityclient/Assets/Resources/ProjectXData/Tasks']]
TOOLS=['Export-UnityOwnedTables.ps1','Export-UnityServerData.ps1','Export-UnityClientData.ps1','Read-UnityVisualExcel.ps1','ItemStackRules.ps1','UnityFunctionData.ps1','UnityGlobalEventData.ps1']

class GlobalEventExportTests(unittest.TestCase):
 def setUp(self):
  self.case=ROOT/'.local/global-event-tests'/uuid.uuid4().hex;self.case.mkdir(parents=True)
  for rel in ['unitydata/excel/event_config.xlsx','unitydata/excel/daily.xlsx','unitydata/excel/ui_config.xlsx','unitydata/excel/function.xlsx','unityserver/config/json/ui_registry.json','unityserver/config/json/function.json','unityserver/sql/sqlite/001_initial_schema.sql']+OUTPUTS:
   d=self.case/rel;d.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(ROOT/rel,d)
  shutil.copy2(ROOT/'unityserver/config/json/sevendays.json',self.case/'unityserver/config/json/sevendays.json')
  d=self.case/'unitydata/tools';d.mkdir(parents=True,exist_ok=True)
  for n in TOOLS:shutil.copy2(ROOT/'unitydata/tools'/n,d/n)
  (d/'unity-owned-tables.json').write_text(json.dumps({'schemaVersion':1,'groups':[GROUP]}),encoding='utf-8')
  self.events=self.case/'unitydata/excel/event_config.xlsx';self.tasks=self.case/'unitydata/excel/daily.xlsx'
 def run_export(self,*args,entry='Export-UnityOwnedTables.ps1'):
  cmd=['pwsh.exe','-NoProfile','-File',str(self.case/'unitydata/tools'/entry),'-Root',str(self.case)]
  cmd+=['-Group','GlobalEvents','-Mode','Both'] if entry=='Export-UnityOwnedTables.ps1' else ['-DataGroup','GlobalEvents']
  return subprocess.run(cmd+list(args),capture_output=True,text=True,encoding='utf-8',errors='replace',timeout=60)
 def ok(self,p):self.assertEqual(p.returncode,0,p.stdout+'\n'+p.stderr)
 def outputs(self):return {p:(self.case/p).read_bytes() for p in OUTPUTS}
 def rows(self,n,scope='unityserver/config/json'):return {r['id']:r for r in json.loads((self.case/scope/(n+'.json')).read_text(encoding='utf-8-sig'))}
 def run_native(self):
  exe=Path(os.environ.get('PROJECTX_EVENT_TEST_EXE',str(ROOT/'.local/unityserver-build/server-win/Debug/kapai.exe')))
  self.assertTrue(exe.is_file(),'Build native server before running this integration test')
  deadline=time.monotonic()+30
  while True:
   try:p=subprocess.run([str(exe),'--validate-global-events'],cwd=self.case/'unityserver/config',capture_output=True,text=True,encoding='utf-8',errors='replace',timeout=20)
   except PermissionError as error:
    if error.winerror!=32 or time.monotonic()>=deadline:raise
    time.sleep(.2);continue
   if p.returncode in (0xC0000043,-1073741757) and not p.stdout and not p.stderr and time.monotonic()<deadline:
    time.sleep(.2);continue
   return p
 def test_baseline_idempotence_and_no_inline_conditions(self):
  before=self.outputs();self.ok(self.run_export());self.assertEqual(before,self.outputs());self.ok(self.run_export('-ValidateOnly'))
  self.assertEqual(len(self.rows('daily')),148)
  registry=json.loads((self.case/'unityserver/config/json/ui_registry.json').read_text(encoding='utf-8-sig'))
  pages={r['ui_id'] for r in registry if r['track_first']==1}
  first_events=[r['param1'] for r in self.rows('event').values() if r['type']==1011]
  self.assertEqual(set(first_events),pages);self.assertEqual(len(first_events),len(pages))
  self.assertTrue(all('condition' not in t and t['event_id'] in self.rows('event') for t in self.rows('daily').values()))
 def test_first_ui_event_rejects_unknown_identity(self):
  before=self.outputs();patch_row(self.events,1018,'param1',999999)
  self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
 def test_changed_shared_goal_propagates_and_real_native_loader_reads_it(self):
  old=self.rows('daily')[10];patch_row(self.events,1001,'num',4);patch_row(self.tasks,10,'event_id',1001);self.ok(self.run_export())
  for scope in ['unityserver/config/json','unitydata/export/server/generated/json_server','unitydata/export/client/source/Configs','unityclient/Assets/Resources/ProjectXData/Configs']:
   self.assertEqual(self.rows('event',scope)[1001]['num'],4);self.assertEqual(self.rows('daily',scope)[10]['event_id'],1001)
  self.assertEqual(old['reward'],self.rows('daily')[10]['reward'])
  p=self.run_native()
  self.assertEqual(p.returncode,0,p.stdout+p.stderr);report=json.loads(next(x for x in p.stdout.splitlines() if x.startswith('{')))
  self.assertEqual(report['sample_1001_target'],4);self.assertEqual(report['tasks'],148)
 def test_missing_or_disabled_event_is_rejected_without_writes(self):
  before=self.outputs();patch_row(self.tasks,10,'event_id',1015);self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
 def test_dongfu_events_reject_unimplemented_history_and_extra_parameter(self):
  events=self.rows('event')
  self.assertEqual({events[30100+i]['type'] for i in range(15)},set(range(1100,1115)))
  before=self.outputs();patch_row(self.events,30100,'param2',1)
  self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
  patch_row(self.events,30100,'param2',0);patch_row(self.events,30100,'count_start',1)
  self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
 def test_unimplemented_event_cannot_be_enabled(self):
  before=self.outputs();patch_row(self.events,1015,'enabled',1);self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
 def test_task_completion_condition_requires_valid_target_and_no_cycles(self):
  patch_row(self.events,1015,'param1',10);patch_row(self.events,1015,'enabled',1)
  patch_row(self.tasks,11,'event_id',1015);self.ok(self.run_export())
  self.assertEqual(self.rows('event')[1015]['type'],1009)
  before=self.outputs();patch_row(self.tasks,10,'event_id',1015)
  self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
  patch_row(self.tasks,10,'event_id',10);patch_row(self.events,1015,'param1',65535)
  self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
 def test_opening_story_completion_requires_current_state_contract(self):
  event=self.rows('event')[30130]
  self.assertEqual((event['type'],event['num'],event['param1'],event['count_start']),(1130,1,0,1))
  before=self.outputs();patch_row(self.events,30130,'param1',1)
  self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
  patch_row(self.events,30130,'param1',0);patch_row(self.events,30130,'count_start',2)
  self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
 def test_function_identity_and_full_width_equipment_uid(self):
  before=self.outputs();patch_row(self.events,30139,'param1',999999)
  self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
  patch_row(self.events,30139,'param1',6)
  self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
  patch_row(self.events,30139,'param1',32)
  patch_row(self.events,30146,'type',1014);patch_row(self.events,30146,'param1',4294967295)
  self.ok(self.run_export());self.assertEqual(self.rows('event')[30146]['param1'],4294967295)
  p=self.run_native();self.assertEqual(p.returncode,0,p.stdout+p.stderr)
  before=self.outputs();patch_row(self.events,30146,'param1',4294967296)
  self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
 def test_growth_state_can_be_reconciled_and_bounds_are_checked(self):
  patch_row(self.events,30146,'type',42);patch_row(self.events,30146,'param1',5)
  self.ok(self.run_export());p=self.run_native();self.assertEqual(p.returncode,0,p.stdout+p.stderr)
  before=self.outputs();patch_row(self.events,30146,'param1',65536)
  self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
  patch_row(self.events,30146,'type',20);patch_row(self.events,30146,'param1',256)
  self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
  patch_row(self.events,30146,'type',25);patch_row(self.events,30146,'param1',4294967295)
  self.ok(self.run_export());p=self.run_native();self.assertEqual(p.returncode,0,p.stdout+p.stderr)
  before=self.outputs();patch_row(self.events,30146,'param1',4294967296)
  self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
 def test_native_loader_rejects_invalid_task_dependency(self):
  path=self.case/'unityserver/config/json/event.json';rows=json.loads(path.read_text(encoding='utf-8-sig'))
  event=next(row for row in rows if row['id']==30115);event['param1']=65535
  path.write_text(json.dumps(rows,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
  invalid=self.run_native();self.assertNotEqual(invalid.returncode,0);self.assertIn('Unknown completed-task target',invalid.stderr)
  event['param1']=10;path.write_text(json.dumps(rows,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
  daily_path=self.case/'unityserver/config/json/daily.json';daily=json.loads(daily_path.read_text(encoding='utf-8-sig'))
  task=next(row for row in daily if row['id']==10);task['event_id']=30115;task['daily']=0
  daily_path.write_text(json.dumps(daily,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
  cyclic=self.run_native();self.assertNotEqual(cyclic.returncode,0);self.assertIn('Cyclic task completion condition',cyclic.stderr)
 def test_unsupported_period_and_duplicate_id_are_rejected(self):
  before=self.outputs();patch_row(self.events,1001,'cycle',2);self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
  patch_row(self.events,1001,'cycle',0);patch_row(self.events,1001,'id',1002);self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
 def test_formula_cannot_hide_a_condition_value(self):
  before=self.outputs();patch_row(self.events,1001,'num',formula='2+2');self.assertNotEqual(self.run_export().returncode,0);self.assertEqual(before,self.outputs())
 def test_client_and_server_entrypoints_respect_mode(self):
  patch_row(self.events,1001,'num',4);before=self.outputs();self.ok(self.run_export(entry='Export-UnityClientData.ps1'))
  for p in OUTPUTS[:4]:self.assertEqual(before[p],self.outputs()[p])
  self.assertEqual(self.rows('event','unityclient/Assets/Resources/ProjectXData/Configs')[1001]['num'],4)
  self.ok(self.run_export('-ApplyGeneratedJson',entry='Export-UnityServerData.ps1'));self.assertEqual(self.rows('event')[1001]['num'],4)

if __name__=='__main__':unittest.main(verbosity=2)
