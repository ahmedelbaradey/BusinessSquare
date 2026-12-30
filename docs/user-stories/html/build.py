"""Checks the user stories against the kit and writes index.html and the counts in README.md.

Run from anywhere: python -X utf8 docs/user-stories/html/build.py
It stops with an error, and writes nothing, when a screen, rule, test or client's change has no story or a reference is wrong.
"""
import base64, csv, html, re, sys
from functools import lru_cache
from pathlib import Path

HERE = Path(__file__).resolve().parent
STORIES = HERE.parent
KIT = STORIES.parent / 'business-square-claude-code-kit' / 'business-square-platform'
PLATFORMS = [('1-website.md', 'Website'), ('2-admin.md', 'Admin'), ('3-owner-portal.md', 'Owner Portal'),
             ('4-tenant-portal.md', 'Tenant Portal'), ('5-shared.md', 'Shared')]
STATUSES = ['Built', 'Partly built', 'Started', 'Not built']
BADGE = {'Built': 'ok', 'Partly built': 'wait', 'Started': 'wait', 'Not built': 'off'}
STORY_ID = r'\b(?:WEB|ADM|OWN|TEN|SYS)-\d+\b'
RTL = ' dir="rtl" lang="ar"'
CLIENT_CODE = r'\b[WOAT]\d{1,2}\b'
VIEWS = [('stories', 'Stories'), ('client', "Client's changes"), ('added', 'Added pages'), ('screens', 'Screens'), ('rules', 'Rules'),
         ('tests', 'Tests'), ('questions', 'Questions'), ('roles', 'Roles')]

read = lambda path: path.read_text(encoding='utf-8-sig')
rows = lambda name: list(csv.DictReader(read(KIT / 'spec' / name).splitlines(keepends=True)))
esc = html.escape
slug = lambda text: re.sub(r'\W+', '-', text.lower()).strip('-')


# ---------- reading ----------

@lru_cache
def open_questions():
    return frozenset(re.findall(r'\*\*(Q\d+)\.', read(STORIES / 'changes-and-questions.md')))


def read_stories():
    found = []
    for file, platform in PLATFORMS:
        group = ''
        for part in re.split(r'\n(?=###? )', read(STORIES / file)):
            if part.startswith('## '):
                group = part[3:].split('\n')[0]
            if not part.startswith('### '):
                continue
            key, title = re.match(r'### (\S+) (.*)', part).groups()
            meta = re.search(r'^Phase \d · .*$', part, re.M)[0]
            facts = dict([('Phase', meta[6])] + [f.split(': ', 1) for f in meta.split(' · ')[1:]])
            wish, criteria = part.split('\n', 1)[1].split(meta)
            assert facts['Status'] in STATUSES, (key, facts['Status'])
            assert re.search(r', I want .*, so that ', wish), (key, 'no wish')
            assert re.search(r'^- ', criteria, re.M), (key, 'no criteria')
            assert facts['Status'] != 'Partly built' or 'Missing' in facts, (key, 'says not what is missing')
            found.append(dict(id=key, title=title, platform=platform, group=group, wish=wish.strip(), criteria=criteria.strip(),
                              facts=facts, phase=facts['Phase'], status=facts['Status'], screens=facts['Screen'].split(', '),
                              rules=facts['Rules'].split(), tests=re.findall(r'\*([^*]+)\*', ' '.join(
                                  line for line in criteria.split('\n') if 'Kit test' in line))))
    return found


def read_client_changes():
    """The client's numbered changes, as (code, change, details)."""
    found = [[c.strip() for c in line.strip('|').split('|')] for line in read(STORIES / 'client-changes.md').split('\n')
             if re.match(r'\| [WOAT]\d+ \|', line)]
    assert len(found) == len({c[0] for c in found}) > 0, 'a client code is used twice, or none was found'
    return found


def client_codes(story):
    return set(re.findall(CLIENT_CODE, story['facts'].get('Client', '')))


def read_added_pages():
    found = []
    for part in re.split(r'\n(?=###? )', read(STORIES / '6-added-pages.md')):
        if part.startswith('### '):
            key, title = re.match(r'### (\S+) · (.*)', part).groups()
            platform, phase, story = re.search(r'^(.*?) · Phase (\d) · Story: (.*)$', part, re.M).groups()
            found.append(dict(id=key, title=title, platform=platform, phase=phase, story=story, text=part[part.index('\n- '):].strip()))
    return found


def check(stories, added, screens, rules, tests, changes):
    problems = []
    ids = [s['id'] for s in stories]
    known = {s['id'] for s in screens} | {p['id'] for p in added}
    say = lambda label, items: items and problems.append(f'{label}: {", ".join(sorted(items))}')
    used = lambda key: {v for s in stories for v in s[key]}
    say('Story id used twice', {i for i in ids if ids.count(i) > 1})
    say('Page id used twice', {p['id'] for p in added} & {s['id'] for s in screens})
    say('Screen without a story', known - used('screens'))
    say('Unknown screen', used('screens') - known - {'none'})
    say('Rule without a story', {r['id'] for r in rules} - used('rules'))
    say('Unknown rule', used('rules') - {r['id'] for r in rules})
    say('Test without a story', {t['test'] for t in tests} - used('tests'))
    say('Unknown test', used('tests') - {t['test'] for t in tests})
    asked_by_client, answered = {c[0] for c in changes}, {c for s in stories for c in client_codes(s)}
    say("Client's change without a story", asked_by_client - answered)
    say("Unknown client's change", answered - asked_by_client)
    for screen in screens:
        own = [s for s in stories if screen['id'] in s['screens']]
        say(f'Rules of screen {screen["id"]} missing in its stories',
            set(re.findall(r'R\d\d', screen['rules'])) - {r for s in own for r in s['rules']})
    for page in added:
        own = [s for s in stories if s['id'] == page['story']]
        if not own or page['id'] not in own[0]['screens'] or page['phase'] != own[0]['phase']:
            problems.append(f'Added page {page["id"]} does not match its story')
    drawn = set(re.findall(r'<template id="(\w+)"', read(HERE / 'drawings.html')))
    say('Added page without a drawing, or the other way round', drawn ^ {p['id'] for p in added})
    texts = {f.name: read(f) for f in STORIES.glob('*.md')}
    asked = open_questions()
    for name, text in texts.items():
        say(f'Unknown story in {name}', set(re.findall(STORY_ID, text)) - set(ids))
        if name != 'changes-and-questions.md':
            say(f'Unknown question in {name}', set(re.findall(r'\bQ\d+\b', text)) - asked)
    return problems, asked


# ---------- text to HTML ----------

def inline(text, links=True):
    text = esc(text, quote=False)
    text = re.sub(r'\*\*(.+?)\*\*', r'<b>\1</b>', text)
    text = re.sub(r'(?<![\w*])\*([^*\n]+?)\*(?!\w)', r'<em>\1</em>', text)
    text = re.sub(r'\[([^]]+)\]\(([^)]+)\)', lambda m: link(m[1], m[2]), text)
    if links:
        # A decided question has no text of its own any more, so it is not a link.
        go = lambda m: m[1] if m[1][0] == 'Q' and m[1] not in open_questions() else f'<a class="ref" href="#{m[1]}">{m[1]}</a>'
        text = re.sub(rf'({STORY_ID}|\bR\d\d\b|\bQ\d+\b)(?![^<]*</a>)', go, text)
    return text


def link(label, target):
    views = {'roles.md': 'roles', 'changes-and-questions.md': 'questions', 'client-changes.md': 'client', '6-added-pages.md': 'added', 'index.html': 'added'}
    return f'<a href="#{views[target]}">{label}</a>' if target in views else label


def markdown(text, level=0):
    out, lines, i = [], text.strip().split('\n'), 0
    while i < len(lines):
        line = lines[i]
        if not line.strip():
            i += 1
        elif line.startswith('#'):
            depth, title = re.match(r'(#+) (.*)', line).groups()
            depth = min(6, len(depth) + level)
            out.append(f'<h{depth} id="{slug(title)}">{inline(title)}</h{depth}>'); i += 1
        elif line.startswith('|'):
            table = []
            while i < len(lines) and lines[i].startswith('|'):
                table.append([c.strip() for c in lines[i].strip().strip('|').split('|')]); i += 1
            out.append(grid(table[0], [[inline(c) for c in r] for r in table[2:]]))
        elif line.startswith('- '):
            items = []
            while i < len(lines) and lines[i].startswith('- '):
                items.append(f'<li>{inline(lines[i][2:])}</li>'); i += 1
            out.append(f'<ul>{"".join(items)}</ul>')
        else:
            block = []
            while i < len(lines) and lines[i].strip() and not re.match(r'[#|]|- ', lines[i]):
                block.append(inline(lines[i])); i += 1
            question = re.match(r'<b><a class="ref" href="#(Q\d+)">Q\d+</a>\.', block[0])
            anchor = f' id="{question[1]}" class="question"' if question else ''
            if question:
                block[0] = block[0].replace(f'<a class="ref" href="#{question[1]}">{question[1]}</a>', question[1], 1)
            out.append(f'<p{anchor}>{"<br>".join(block)}</p>')
    return '\n'.join(out)


def grid(head, body, ids=None):
    head = ''.join(f'<th scope="col">{inline(h)}</th>' for h in head)
    body = ''.join(f'<tr{f" id={chr(34)}{ids[n]}{chr(34)}" if ids else ""}>' + ''.join(f'<td{RTL if re.match("[\u0600-\u06ff]", c) else ""}>{c}</td>' for c in r) + '</tr>' for n, r in enumerate(body))
    return f'<div class="wide" tabindex="0" role="region" aria-label="Table"><table><thead><tr>{head}</tr></thead><tbody>{body}</tbody></table></div>'


def badge(status):
    return f'<span class="bs-badge {BADGE[status]}">{status}</span>'


# ---------- parts of the page ----------

def story_html(story, names):
    facts = story['facts']
    value = lambda k: re.sub(CLIENT_CODE, r'<a class="ref" href="#client-\g<0>">\g<0></a>', inline(facts[k])) if k == 'Client' else inline(facts[k])
    seen = ''.join(f'<div><dt>{k}</dt><dd>{value(k)}</dd></div>' for k in ('Client', 'Missing', 'Waits for') if k in facts)
    screens = ', '.join(f'<a href="#screen-{s}">{esc(names[s])}</a>' for s in story['screens'] if s != 'none') or 'No page of its own'
    return (f'<details class="story" id="{story["id"]}" data-platform="{story["platform"]}" data-phase="{story["phase"]}" data-status="{story["status"]}">'
            f'<summary><span class="code">{story["id"]}</span><span class="name">{esc(story["title"])}</span><span class="phase">Phase {story["phase"]}</span>{badge(story["status"])}</summary>'
            f'<div class="body"><p class="wish">{inline(story["wish"])}</p>{markdown(story["criteria"])}'
            f'<dl><div><dt>Page</dt><dd>{screens}</dd></div><div><dt>Rules</dt><dd>{inline(" ".join(story["rules"]))}</dd></div>{seen}</dl></div></details>')


def stories_html(stories, names):
    out, last = [], None
    for story in stories:
        here = (story['platform'], story['group'])
        if here != last:
            out.append(('</section>' if last else '') + f'<section class="group"><h3>{esc(" · ".join(filter(None, here)))}</h3>')
            last = here
        out.append(story_html(story, names))
    return ''.join(out) + '</section>'


def icon(name):
    svg = read(KIT / 'design/assets/icons' / f'{name}.svg')
    return re.sub(r'<svg[^>]*>', '<svg class="i" viewBox="0 0 24 24" aria-hidden="true">', svg, count=1)


def logo(name, label):
    svg = read(KIT / 'design/assets/logos' / f'{name}.svg')
    return re.sub(r'<svg', f'<svg class="logo" role="img" aria-label="{label}"', svg[svg.index('<svg'):], count=1)


def drawings():
    found, menu = {}, []
    source = re.findall(r'<template id="(\w+)" ([^>]*)>(.*?)</template>', read(HERE / 'drawings.html'), re.S)
    parts = {key: (dict(re.findall(r'data-(\w+)="([^"]*)"', attrs)), body) for key, attrs, body in source}
    menu = [(a['nav'], a['icon']) for a, _ in parts.values() if 'nav' in a]
    for key, (attrs, body) in parts.items():
        body = re.sub(r'<a>', '<a role="link">', body)
        if attrs.get('shell') == 'phone':
            shell = f'<div class="phone"><div class="bar">{logo("logo-horizontal-red", "Business Square")}</div><div class="content">{body}</div></div>'
        elif attrs.get('shell') == 'site':
            shell = f'<div class="site"><div class="bar">{logo("logo-horizontal-red", "Business Square")}</div><div class="content">{body}</div></div>'
        else:
            at = [m[0] for m in menu].index(attrs['nav'])
            near = menu[max(0, min(at - 2, len(menu) - 6)):][:6]
            links = ''.join(f'<a role="link"{" aria-current=page" if n == attrs["nav"] else ""}>{{i:{i}}}{esc(n)}</a>' for n, i in near)
            shell = f'<div class="admin"><div class="bs-side">{logo("logo-horizontal-white", "Business Square")}{links}</div><div class="content">{body}</div></div>'
        found[key] = re.sub(r'\{i:(\w+)\}', lambda m: icon(m[1]), shell)
    return found


def added_html(added):
    pictures = drawings()
    out = ['<nav class="jump" aria-label="Added pages">' + ''.join(f'<a href="#screen-{p["id"]}">{esc(p["title"])}</a>' for p in added) + '</nav>']
    for page in added:
        out.append(f'<article class="added" id="screen-{page["id"]}"><h3>{esc(page["title"])}</h3><p class="muted">{esc(page["platform"])} · Phase {page["phase"]} · Story {inline(page["story"])}</p>'
                   f'<figure class="bs" inert aria-label="Drawing of the page {esc(page["title"])}">{pictures[page["id"]]}</figure>{markdown(page["text"])}</article>')
    return ''.join(out)


def client_html(stories, changes):
    """The client's document as received, with a column of stories in the tables of changes."""
    own = {c[0]: ' '.join(f'<a class="ref" href="#{s["id"]}">{s["id"]}</a>' for s in stories if c[0] in client_codes(s)) for c in changes}
    text = markdown(read(STORIES / 'client-changes.md').split('\n', 1)[1], 1)
    text = re.sub(r'<th scope="col">Details</th></tr>', '<th scope="col">Details</th><th scope="col">Stories</th></tr>', text)
    text = re.sub(r'<tr><td>([WOAT]\d+)</td>(.*?)</tr>', lambda m: f'<tr id="client-{m[1]}"><td><b>{m[1]}</b></td>{m[2]}<td>{own[m[1]]}</td></tr>', text)
    return re.sub(r'<h(\d) id="[^"]*"', r'<h\1', text)  # Headings repeat, and nothing links to them.


def counts(stories):
    line = lambda name, some: [name, len(some)] + [sum(s['phase'] == p for s in some) for p in '123'] + [sum(s['status'] == x for s in some) for x in STATUSES]
    return [line(platform, [s for s in stories if s['platform'] == platform]) for _, platform in PLATFORMS] + [line('Total', stories)]


def readme_table(table):
    files = {platform: file for file, platform in PLATFORMS}
    name = lambda n: f'[{n}]({files[n]})' if n in files else f'**{n}**'
    head = ['Platform', 'Stories', 'Phase 1', 'Phase 2', 'Phase 3', *STATUSES]
    return '\n'.join(['| ' + ' | '.join(head) + ' |', '|' + '---|' * len(head)] + ['| ' + ' | '.join([name(r[0]), *map(str, r[1:])]) + ' |' for r in table])


def fonts():
    face = "@font-face{{font-family:{0};font-weight:{1};font-display:swap;src:url(data:font/woff2;base64,{2}) format('woff2')}}"
    files = [('Jost', 700, 'jost-latin-700'), ('Montserrat', 400, 'montserrat-latin-400'), ('Montserrat', 500, 'montserrat-latin-500'), ('Alexandria', '400 700', 'alexandria-arabic-400')]
    return ''.join(face.format(n, w, base64.b64encode((HERE / 'fonts' / f'{f}-normal.woff2').read_bytes()).decode()) for n, w, f in files)


def main():
    stories, added, changes = read_stories(), read_added_pages(), read_client_changes()
    screens, rules, tests = rows('screens.csv'), rows('rules.csv'), rows('acceptance-tests.csv')
    problems, asked = check(stories, added, screens, rules, tests, changes)
    if problems:
        sys.exit('\n'.join(problems))

    names = {s['id']: s['screen'] for s in screens} | {p['id']: p['title'] for p in added}
    by = lambda key, value: ' '.join(f'<a class="ref" href="#{s["id"]}">{s["id"]}</a>' for s in stories if value in s[key])
    guide = read(STORIES / 'README.md')
    table = counts(stories)
    guide = re.sub(r'(?m)^\| Platform \|.*\n(?:\|.*\n)+', lambda _: readme_table(table) + '\n', guide, count=1)
    section = lambda title: guide.split(f'## {title}\n')[1].split('\n## ')[0]
    every = section('What every story must also meet')

    parts = {
        'stories': stories_html(stories, names),
        'every': markdown(every),
        'notincluded': markdown(section('Not included')),
        'counts': grid(['Platform', 'Stories', 'Phase 1', 'Phase 2', 'Phase 3', *STATUSES], [[str(c) for c in r] for r in table]),
        'added': added_html(added),
        'client': client_html(stories, changes),
        'screens': grid(['Page', 'Platform', 'Phase', 'Who', 'Shows', 'Stories'],
                        [[f'<b>{esc(s["screen"])}</b>', s['product'], s['phase'], esc(s['who']), esc(s['shows']), by('screens', s['id'])] for s in screens],
                        [f'screen-{s["id"]}' for s in screens]),
        'rules': grid(['Rule', 'Area', 'What it says', 'Stories'], [[f'<b>{r["id"]}</b>', esc(r['area']), esc(r['rule']), by('rules', r['id'])] for r in rules], [r['id'] for r in rules]),
        'tests': grid(['Test', 'When', 'Then', 'Rules', 'Stories'], [[f'<b>{esc(t["test"])}</b>', esc(t['when']), esc(t['then']), inline(t['rules']), by('tests', t['test'])] for t in tests]),
        'questions': markdown(read(STORIES / 'changes-and-questions.md').split('\n', 1)[1], 1),
        'roles': markdown(read(STORIES / 'roles.md').split('\n', 1)[1], 1),
        'fonts': fonts(), 'kitcss': read(KIT / 'design/tokens.css') + read(KIT / 'design/components.css'),
        'css': read(HERE / 'page.css'), 'js': read(HERE / 'page.js'), 'logo': logo('logo-horizontal-white', 'Business Square'),
        'tabs': ''.join(f'<a href="#{key}">{label}</a>' for key, label in VIEWS),
        'platforms': ''.join(f'<option>{p}</option>' for _, p in PLATFORMS), 'statuses': ''.join(f'<option>{s}</option>' for s in STATUSES),
        'nstories': len(stories), 'nadded': len(added), 'nscreens': len(screens), 'nrules': len(rules), 'ntests': len(tests), 'nquestions': len(asked), 'nchanges': len(changes),
    }
    page = re.sub(r'\{\{(\w+)\}\}', lambda m: str(parts[m[1]]), read(HERE / 'page.html'))
    targets, ids = set(re.findall(r'href="#([^"]+)"', page)), re.findall(r'\bid="([^"]+)"', page)
    broken = targets - set(ids)
    if broken or len(ids) != len(set(ids)):
        sys.exit(f'Links that lead nowhere: {sorted(broken)}. Ids used twice: {sorted({i for i in ids if ids.count(i) > 1})}')
    (STORIES / 'README.md').write_text(guide, encoding='utf-8', newline='\n')
    (STORIES / 'index.html').write_text(page, encoding='utf-8', newline='\n')
    print(f'{len(stories)} stories, {len(screens)} screens, {len(added)} added pages, {len(rules)} rules, {len(tests)} tests, {len(changes)} client changes, {len(asked)} questions. index.html {len(page) // 1024} KB')


if __name__ == '__main__':
    main()
