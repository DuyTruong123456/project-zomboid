#!/usr/bin/env python3
"""Run actual Mac player smoke scenarios serially; preserve every attempt."""
import argparse, datetime, hashlib, json, pathlib, re, shutil, subprocess, sys, time

ROOT = pathlib.Path(__file__).resolve().parent.parent
SOURCE = ROOT / 'Assets/_Project/Scripts/FieldSmoke.cs'
FINAL = {'fieldSmoke': 'Field check WaterDuty', 'motorSmoke': 'Field check LowBeam'}


def scenarios():
    names = list(dict.fromkeys(re.findall(r'"-([A-Za-z]+Smoke)"', SOURCE.read_text())))
    # End with the broad general smoke, not with an accidental unrecognized flag.
    return [n for n in names if n not in FINAL] + [n for n in FINAL if n in names]


def verified(name, log, code):
    if code != 0 or re.search(r'\bsmoke failed\b|Unhandled Exception|NullReferenceException|IndexOutOfRangeException|InvalidOperationException', log, re.I):
        return False
    if name in FINAL:
        return FINAL[name] in log
    return bool(re.search(r'\bsmoke PASS\b', log, re.I))


def player_executable(app):
    """Discover the actual signed macOS binary from its bundle, not branding."""
    info=app/'Contents/Info.plist'
    name=subprocess.check_output(['/usr/libexec/PlistBuddy','-c','Print CFBundleExecutable',str(info)],text=True).strip()
    if pathlib.Path(name).name!=name or not name:
        raise ValueError('Invalid CFBundleExecutable')
    return app/'Contents/MacOS'/name


def player_fingerprint(app):
    """Bind a resumable report to the tested executable and actual game code."""
    h=hashlib.sha256()
    paths=[player_executable(app)]+sorted((app/'Contents/Resources/Data').rglob('*'))
    for path in paths:
        if path.is_file():
            h.update(str(path.relative_to(app)).encode())
            with path.open('rb') as stream:
                for chunk in iter(lambda:stream.read(1024*1024),b''):h.update(chunk)
    return h.hexdigest()


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--app', type=pathlib.Path, default=ROOT / 'Builds/Greywood Silent County.app')
    p.add_argument('--report', type=pathlib.Path, required=False)
    p.add_argument('--case', action='append', choices=scenarios())
    p.add_argument('--list', action='store_true')
    p.add_argument('--timeout', type=int, default=100)
    p.add_argument('--attempts', type=int, default=1, choices=[1, 2])
    p.add_argument('--capture-mode', choices=['all','fail','none'], default='all', help='Keep all, only failed-attempt, or no copied screenshots.')
    p.add_argument('--resume', action='store_true', help='Resume only a report with the same player code fingerprint; skip verified cases.')
    a = p.parse_args()
    cases = a.case or scenarios()
    if a.list:
        print('\n'.join(cases)); return 0
    app = a.app.resolve()
    exe = player_executable(app)
    if not exe.is_file(): p.error(f'Player not found: {exe}')
    out = (a.report or ROOT / 'Builds/Reports' / datetime.datetime.now().strftime('Smoke-%Y%m%d-%H%M%S')).resolve()
    fingerprint=player_fingerprint(app)
    out.mkdir(parents=True, exist_ok=a.resume)
    identity=out/'player.json'; results_file=out/'results.json'
    if a.resume and results_file.exists():
        if not identity.exists() or json.loads(identity.read_text()).get('sha256')!=fingerprint:
            p.error('Cannot resume: player fingerprint differs or was not recorded. Use a fresh report directory.')
        report=json.loads(results_file.read_text())
    else:
        if a.resume and identity.exists() and json.loads(identity.read_text()).get('sha256')!=fingerprint:
            p.error('Cannot resume: player fingerprint differs. Use a fresh report directory.')
        identity.write_text(json.dumps({'app':str(app),'sha256':fingerprint},indent=2)+'\n')
        report=[]
    def flush():
        (out / 'results.json').write_text(json.dumps(report, indent=2) + '\n')
        (out / 'results.txt').write_text(''.join(f"{r['status']} {r['scenario']} attempt={r['attempt']} ({r['elapsed_s']}s)\n" for r in report))
    for name in cases:
        if any(r['scenario']==name and r['status']=='PASS' for r in report):
            print(f'SKIP already verified {name}',flush=True);continue
        recorded=[r['attempt'] for r in report if r['scenario']==name]
        # An interrupted process may have produced a log before results.json was
        # flushed. Never overwrite that unclassified attempt on resumption.
        for old in out.glob(f'{name}.attempt-*.log'):
            m=re.fullmatch(re.escape(name)+r'\.attempt-(\d+)\.log',old.name)
            if m:recorded.append(int(m.group(1)))
        start_attempt=1+max(recorded,default=0)
        for attempt in range(start_attempt,start_attempt+a.attempts):
            log_path = out / f'{name}.attempt-{attempt}.log'
            console = out / f'{name}.attempt-{attempt}.console.txt'
            start = time.monotonic(); code = -1; timed_out = False
            with console.open('wb') as stream:
                try:
                    proc = subprocess.run([str(exe), '-' + name, '-screen-fullscreen', '0', '-screen-width', '1280', '-screen-height', '800', '-logFile', str(log_path)], stdout=stream, stderr=subprocess.STDOUT, timeout=a.timeout, cwd=ROOT)
                    code = proc.returncode
                except subprocess.TimeoutExpired:
                    timed_out = True
            log = log_path.read_text(errors='replace') if log_path.exists() else ''
            passed = verified(name, log, code)
            # Capture only screenshots explicitly produced by this run; don't copy
            # unrelated contents of the player's cache or any save data.
            captures = []
            cache_match = re.search(r'^Field captures (.+)$', log, re.M)
            if cache_match and (a.capture_mode=='all' or a.capture_mode=='fail' and not passed):
                cache = pathlib.Path(cache_match.group(1).strip())
                for tag in re.findall(r'^Field check ([A-Za-z0-9_-]+) ', log, re.M):
                    src = cache / (tag + '.png')
                    if src.is_file():
                        dest = out / f'{name}.attempt-{attempt}.{tag}.png'
                        shutil.copy2(src, dest); captures.append(dest.name)
            item = dict(scenario=name, attempt=attempt, status='PASS' if passed else 'FAIL', exit_code=code, timed_out=timed_out, elapsed_s=round(time.monotonic()-start, 2), log=log_path.name, captures=captures)
            report.append(item); flush(); print(f"{item['status']} {name} ({item['elapsed_s']}s) attempt {attempt}", flush=True)
            if passed: break
    successful = {r['scenario'] for r in report if r['status'] == 'PASS' and r['scenario'] in cases}
    print(f'{len(successful)}/{len(cases)} distinct scenarios passed; all attempts preserved at {out}', flush=True)
    return 0 if successful == set(cases) else 1


if __name__ == '__main__':
    sys.exit(main())
