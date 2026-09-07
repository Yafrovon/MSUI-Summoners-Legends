"""Install the local debug game and its external content without replacing player saves."""
import argparse, hashlib, io, json, subprocess, tarfile
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
PACKAGE = 'com.yafrovon.scrollsslots.vanillaspike'
p = argparse.ArgumentParser()
p.add_argument('--adb', required=True)
p.add_argument('--serial')
p.add_argument('--apk', type=Path, default=ROOT/'builds/android/superui-summoners-legends-debug.apk')
p.add_argument('--prepare-only', action='store_true')
p.add_argument('--prepared', action='store_true')
args = p.parse_args()
archive = ROOT/'builds/android/game-assets.tar.gz'
info = ROOT/'builds/android/game-assets.json'
if not args.prepared:
    files = []
    for local, remote in [(ROOT/'content', 'content'), (ROOT/'_work/packs', 'packs')]:
        for f in sorted(local.rglob('*')):
            if f.is_symlink():
                raise RuntimeError('Asset symlinks are not supported: '+str(f))
            if f.is_file():
                files.append((f, remote+'/'+f.relative_to(local).as_posix()))
    if not files or not (ROOT/'_work/packs/vanilla-spell-visuals/manifest.json').is_file():
        raise RuntimeError('Build the current game packs before deploying.')
    checks = []
    archive.parent.mkdir(parents=True, exist_ok=True)
    staging = archive.with_suffix('.tmp')
    with tarfile.open(staging, 'w:gz', compresslevel=1) as tar:
        for f, name in files:
            checks.append(hashlib.sha256(f.read_bytes()).hexdigest()+'  files/'+name)
            tar.add(f, arcname=name, recursive=False)
        raw = ('\n'.join(checks)+'\n').encode()
        entry = tarfile.TarInfo('deployment-assets.sha256'); entry.size = len(raw); entry.mode = 0o600
        tar.addfile(entry, io.BytesIO(raw))
    staging.replace(archive)
    info.write_text(json.dumps(dict(files=len(files), bytes=archive.stat().st_size,
        sha256=hashlib.sha256(archive.read_bytes()).hexdigest()), indent=2)+'\n', encoding='utf-8')
    print('Prepared',len(files),'files;',round(archive.stat().st_size/1048576,1),'MiB compressed.',flush=True)
if args.prepare_only:
    raise SystemExit(0)
if not args.serial:
    raise RuntimeError('Pass the exact ADB serial; automatic device selection is intentionally disabled.')
metadata = json.loads(info.read_text(encoding='utf-8'))
if hashlib.sha256(archive.read_bytes()).hexdigest() != metadata['sha256']:
    raise RuntimeError('Prepared transfer archive failed its checksum.')
adb = [args.adb, '-s', args.serial]
def run(*command, **kwargs):
    return subprocess.run(adb+list(command), check=True, **kwargs)
print('Device:',run('shell','getprop','ro.product.model',capture_output=True,text=True).stdout.strip(),flush=True)
run('install','-r',str(args.apk.resolve(strict=True)))
# Stop only this game while updating its static assets. No pm clear/uninstall,
# profile overwrite, or deletion of an existing save is performed.
run('shell','am','force-stop',PACKAGE)
run('shell','run-as',PACKAGE,'mkdir','-p','files')
print('Transferring the complete content and asset packs...',flush=True)
remote = '/data/local/tmp/superui-war-assets-'+metadata['sha256'][:16]+'.tar.gz'
run('push',str(archive),remote)
received = run('shell','sha256sum',remote,capture_output=True,text=True).stdout.split()[0]
if received != metadata['sha256']:
    raise RuntimeError('Wireless archive checksum mismatch.')
run('shell','run-as',PACKAGE,'tar','-xzof',remote,'-C','files')
print('Verifying every transferred file...',flush=True)
verified = subprocess.run(adb+['shell','run-as',PACKAGE,'sha256sum','-c','files/deployment-assets.sha256'],capture_output=True,text=True)
verification = ROOT/'builds/android/device-assets-verification.txt'
verification.write_text(verified.stdout+'\n'+verified.stderr,encoding='utf-8')
if verified.returncode:
    raise RuntimeError('Device file verification failed; see '+str(verification))
if len([line for line in verified.stdout.splitlines() if line.endswith(': OK')]) != metadata['files']:
    raise RuntimeError('Device verification did not acknowledge every expected file.')
print('Verified',metadata['files'],'files.',flush=True)
run('shell','rm',remote)
run('shell','monkey','-p',PACKAGE,'-c','android.intent.category.LAUNCHER','1')
print('Installed and launched SuperUI Summoner\'s Legends.',flush=True)
