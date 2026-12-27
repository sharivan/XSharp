"""Read the public identity of a trilogy BK2 without loading the emulator or its state."""
import hashlib
import io
import zipfile


# USA 1.0 and Rev 1 are distinct X1 revisions. A filename cannot select a WRAM map.
GAMES_BY_SHA1 = {
    '449A00631208FBCC8D58209E66D0D488674B7FB1': 'x1',
    'C65216760BA99178100A10D98457CF11496C2097': 'x1',
    '637079014421563283CDED6AEAA0604597B2E33C': 'x2',
    'B226F7EC59283B05C1E276E2F433893F45027CAC': 'x3',
}


def read_header(archive):
    # Match the managed Bk2MovieFile.Entries and ReadHeaders checks.
    names = archive.namelist()
    if len(names) != len(set(names)):
        raise ValueError('Duplicate BK2 archive members')
    sizes = [member.file_size for member in archive.infolist()]
    if len(sizes) > 256 or sum(sizes) > 512 * 1024**2 or any(size > 256 * 1024**2 for size in sizes):
        raise ValueError('The BK2 exceeds the managed archive size limit')
    if 'Header.txt' not in names:
        raise ValueError('Missing BK2 header')
    fields = {}
    with io.TextIOWrapper(archive.open('Header.txt'), encoding='utf-8-sig') as stream:
        for line in stream:
            line = line.strip()
            if not line:
                continue
            key, _, value = line.partition(' ')
            if key in fields or not value:
                raise ValueError('Malformed or duplicate BK2 header')
            fields[key] = value
    sha1 = fields.get('SHA1', '').upper()
    if fields.get('Platform') != 'SNES' or sha1 not in GAMES_BY_SHA1:
        raise ValueError('Unsupported BK2 platform or ROM revision')
    if not fields.get('Core') or not fields.get('emuVersion'):
        raise ValueError('Missing BK2 core or emulator version')
    start = fields.get('StartsFromSavestate', 'False').lower()
    if start not in ('true', 'false'):
        raise ValueError('Invalid BK2 savestate flag')
    return dict(game=GAMES_BY_SHA1[sha1], romSha1=sha1, platform=fields['Platform'],
                core=fields['Core'], emuVersion=fields['emuVersion'], startsFromSavestate=start == 'true')


def count_inputs(archive):
    # Bk2MovieFile.ReadInput trims each line. Count CR, LF and CRLF records
    # independently of any adapter, without retaining the controller sequence.
    if 'Input Log.txt' not in archive.namelist():
        raise ValueError('Missing BK2 input log')
    with io.TextIOWrapper(archive.open('Input Log.txt'), encoding='utf-8-sig') as log:
        return sum(line.lstrip().startswith('|') for line in log)


def inspect_movie(path):
    # Pin the same bytes whose metadata we parse, even if the file is replaced.
    raw = path.read_bytes()
    with zipfile.ZipFile(io.BytesIO(raw)) as archive:
        header = read_header(archive)
        inputs = count_inputs(archive)
    if inputs == 0:
        raise ValueError(f'No BK2 inputs in {path.name}')
    return dict(movie=path.name, movieSha256=hashlib.sha256(raw).hexdigest(), inputs=inputs, **header)
