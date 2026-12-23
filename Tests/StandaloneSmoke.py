#!/usr/bin/env python3
"""Run actual Mac player smoke scenarios serially; preserve every attempt."""
import argparse, datetime, os, hashlib, json, pathlib, re, shutil, subprocess, sys, time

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


def run_player(command, stream, log_path, timeout, startup_budget=40):
    """Bound pre-Unity launch stalls independently of gameplay timeouts.

    A macOS window restoration dialog can block NSApplicationMain before
    Unity writes any log. The child is disposable; never kill another player.
    """
    start=time.monotonic()
    with subprocess.Popen(command, stdout=stream, stderr=subprocess.STDOUT, cwd=ROOT) as proc:
        while proc.poll() is None:
            elapsed=time.monotonic()-start
            if elapsed>=startup_budget and (not log_path.exists() or log_path.stat().st_size==0):
                proc.kill();proc.wait()
                return -1, True, True
            if elapsed>=timeout:
                proc.kill();proc.wait()
                return -1, True, False
            time.sleep(min(.25,max(.01,timeout-elapsed)))
        return proc.returncode, False, False


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--app', type=pathlib.Path, default=ROOT / 'Builds/Greywood Silent County.app')
    p.add_argument('--report', type=pathlib.Path, required=False)
    p.add_argument('--case', action='append', choices=scenarios())
    p.add_argument('--list', action='store_true')
    p.add_argument('--timeout', type=int, default=None, help='Hard per-process limit in seconds, including native shutdown')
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
    # A suspended Mac can strand the drawable and turn active frame waits into
    # timeouts. Keep this runner awake only for its lifetime, without changing
    # any system settings. Explicit sleep and closing the lid remain possible.
    if sys.platform == 'darwin':
        subprocess.Popen(['/usr/bin/caffeinate','-di','-w',str(os.getpid())])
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
    consecutive_startup_stalls=0
    stop_for_startup=False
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
            start = time.monotonic()
            # Ignore AppKit window restoration for this test process only.
            # Do not write global preferences or change the user's save root.
            command=[str(exe), '-ApplePersistenceIgnoreState', 'YES', '-' + name, '-screen-fullscreen', '0', '-screen-width', '1280', '-screen-height', '800', '-logFile', str(log_path)]
            with console.open('wb') as stream:
                # The hiker escort walks several hundred frames. Preserve a bounded
                # Metal teardown window even on slow machines and require a true exit.
                limit=a.timeout if a.timeout is not None else (180 if name=='hikerSmoke' else 100)
                code,timed_out,startup_stall=run_player(command,stream,log_path,limit)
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
            item = dict(scenario=name, attempt=attempt, status='PASS' if passed else 'FAIL', exit_code=code, timed_out=timed_out, startup_stall=startup_stall, elapsed_s=round(time.monotonic()-start, 2), log=log_path.name, captures=captures)
            report.append(item); flush(); print(f"{item['status']} {name} ({item['elapsed_s']}s) attempt {attempt}", flush=True)
            consecutive_startup_stalls=consecutive_startup_stalls+1 if startup_stall else 0
            if consecutive_startup_stalls>=2:
                print('STOP: two consecutive pre-Unity startup stalls; inspect macOS window restoration, preserve results and resume only missing cases.',flush=True)
                stop_for_startup=True
                break
            if passed: break
        if stop_for_startup: break
    successful = {r['scenario'] for r in report if r['status'] == 'PASS' and r['scenario'] in cases}
    print(f'{len(successful)}/{len(cases)} distinct scenarios passed; all attempts preserved at {out}', flush=True)
    return 0 if successful == set(cases) else 1


if __name__ == '__main__':
    sys.exit(main())
