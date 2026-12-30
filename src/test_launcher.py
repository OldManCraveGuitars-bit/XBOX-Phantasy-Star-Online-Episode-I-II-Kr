"""Exercise the packaged launch code without a console, disk, save or game.
Requires Python 3 with Unicorn 2. The kernel ABI is simulated in memory.
"""
from pathlib import Path
import struct
import gzip
import sys
from unicorn import Uc, UC_ARCH_X86, UC_MODE_32, UC_HOOK_CODE
from unicorn.x86_const import UC_X86_REG_ESP

data = gzip.decompress(Path(__file__).with_name("layout.gz").read_bytes())[-20480:]
if len(sys.argv) == 2:
    # Optionally exercise the final launcher rather than just the template.
    root = Path(sys.argv[1])
    def title_image(xbe):
        def u(offset):
            return struct.unpack_from("<I", xbe, offset)[0]
        base = u(0x104)
        table = u(0x120) - base
        assert table + u(0x11c)*56 <= u(0x108) <= 0x1000
        for i in range(u(0x11c)):
            s = table + i*56
            key = u(s+20) - base
            assert 0 <= key < u(0x108)
            if xbe[key:key+10] != b"$$XTIMAGE\0":
                continue
            assert key+10 <= u(0x108)
            offset, size = u(s+12), u(s+16)
            assert offset+size <= len(xbe)
            assert u(s+4)-base+u(s+8) <= u(0x10c)
            assert xbe[offset:offset+4] == b"XPR0" and u(offset+4) == size
            return xbe[offset:offset+size]
        raise AssertionError("missing title image")
    launch = (root/"default.xbe").read_bytes()
    game = (root/"pso_kr.xbe").read_bytes()
    assert len(launch) == 0x8000
    assert launch[0x1000:0x5000] == data[0x1000:]
    assert launch[0x178:0x348] == data[0x178:0x348]
    assert title_image(launch) == title_image(game)
    data = launch
    print("PASS dashboard title image, unchanged code and certificate")
elif len(sys.argv) != 1:
    raise SystemExit("usage: test_launcher.py [game folder]")
assert data[:4] == b"XBEH"
assert struct.unpack_from("<6I", data, 0x3040) == tuple(0x80000000+n for n in (49,164,165,178,326)) + (0,)
dvd = b"\\Device\\CdRom0;pso_kr.xbe"
def u32(n):
    return struct.pack("<I", n)

def boot(path, expected, reuse):
    uc = Uc(UC_ARCH_X86, UC_MODE_32)
    uc.mem_map(0x10000, len(data))
    uc.mem_write(0x10000, data)
    uc.mem_map(0x20000, 0x4000)
    uc.mem_map(0x30000, 4096)
    uc.mem_write(0x30000, b"\xff"*4096)
    uc.reg_write(UC_X86_REG_ESP, 0x23ff0)
    uc.mem_write(0x13040, struct.pack("<5I", 0x20000, 0x20100, 0x20020, 0x20040, 0x20110))
    uc.mem_write(0x20100, u32(0x30000 if reuse else 0))
    if path is not None:
        uc.mem_write(0x20110, struct.pack("<HHI", len(path),len(path),0x22000-len(path)))
        uc.mem_write(0x22000-len(path), path)
        uc.mem_write(0x22000, b"\\not_part_of_length")
    uc.mem_write(0x20020, b"\xb8"+u32(0x30000)+b"\xc2\x04\x00")
    uc.mem_write(0x20040, b"\xc2\x0c\x00")
    calls = []
    def kernel(mu, address, size, _):
        if address == 0x20000:
            assert mu.mem_read(mu.reg_read(UC_X86_REG_ESP)+4, 4) == u32(2)
            mu.emu_stop()
        if address in (0x20000, 0x20020, 0x20040):
            calls.append(address)
    uc.hook_add(UC_HOOK_CODE, kernel, begin=0x20000, end=0x20040)
    uc.emu_start(0x11000, 0, count=20000)
    assert calls == ([] if reuse else [0x20020])+[0x20040,0x20000], calls
    assert uc.mem_read(0x20100,4) == u32(0x30000)
    page = u32(0)+u32(0x4d53004a)+expected+b"\0"
    assert uc.mem_read(0x30000,4096) == page.ljust(4096,b"\0"), path

cases = [(i,dvd) for i in (None,b"",b"default.xbe",b"\\default.xbe",b"D:\\default.xbe",b"\\Device\\CdRom0\\default.xbe",b"\\Device\\CdRom0;default.xbe",b"\\Device\\"+b"x"*512+b"\\default.xbe")]
for folder in (b"\\Device\\Harddisk0\\Partition1\\Games\\PSO_KR_D2",
               b"\\Device\\Harddisk0\\Partition6\\Xbox Games\\PSO",
               b"\\DEVICE\\HARDDISK0\\PARTITION7\\PSO",
               b"\\Device\\"+b"x"*500):
    for sep in (b";",b"\\"):
        cases.append((folder+sep+b"default.xbe", folder+b";pso_kr.xbe"))
for path,expected in cases:
    boot(path,expected,True)
    boot(path,expected,False)
print("PASS",len(cases)*2,"launch path / launch page checks")
