"""Check the local selector against all DVD filenames with Python and Unicorn.
Usage: python test_priority.py path/to/PSO_KR094
No files are changed. The actual game file loader is not called.
"""
from pathlib import Path
import gzip, io, struct, hashlib, sys
src=Path(__file__).resolve().parent

def changed():
 f=io.BytesIO(gzip.decompress((src/'patch.gz').read_bytes()))
 f.seek(72)
 def n():return struct.unpack('<i',f.read(4))[0]
 def blob():return f.read(n())
 blob();D={}
 for i in range(n()):
  k=blob().decode();x=n();f.read(32);z=blob()
  if z and k.startswith('dvd/'):D[k]=x
 assert len(D)==93
 f=io.BytesIO(gzip.decompress((src/'npc.gz').read_bytes()))
 count=n()
 assert count==32
 for _ in range(count):
  key=f.read(f.read(1)[0]).decode('ascii')
  f.read(64);blob()
  D.setdefault(key,0)
 assert not f.read() and len(D)==106
 return D
import unicorn as uc
from unicorn.x86_const import *
from struct import pack
def test(file):
 b=file.read_bytes()
 u=lambda i:struct.unpack_from('<I',b,i)[0]
 m=uc.Uc(uc.UC_ARCH_X86,uc.UC_MODE_32)
 m.mem_map(0x10000,0xb00000)
 for s in range(u(0x120)-65536,u(0x120)-65536+56*u(0x11c),56):
  start,size=u(s+12),u(s+16)
  data=b[start:start+size]
  assert b[s+36:s+56]==hashlib.sha1(pack('<I',size)+data).digest()
  m.mem_write(u(s+4),data)
 # Use actual path builder + selector, stop on the two normal paths BEFORE reading any file.
 end={}
 def branch(mu,address,size,user):
  end['pc']=address;mu.emu_stop()
 for pc in (0x16de4f,0x16df71,0x16e070,0x16e150):
  m.hook_add(uc.UC_HOOK_CODE,branch,begin=pc,end=pc)
 def run(path,selected,sites=(0x16de4a,0x16e06b)):
  m.mem_write(0xa00000,path.encode('ascii')+b'\0')
  for site in sites:
   end.clear()
   m.reg_write(UC_X86_REG_EDX,0xa00000)
   m.reg_write(UC_X86_REG_ESP,0xaf0000)
   m.reg_write(UC_X86_REG_ESI,0xa50000)
   m.reg_write(UC_X86_REG_EDI,0)
   m.reg_write(UC_X86_REG_EBX,0)
   m.reg_write(UC_X86_REG_EBP,0x12345)
   m.emu_start(site,0xa10000,count=25000)
   assert m.reg_read(UC_X86_REG_ESP)==0xaf0000
   assert m.reg_read(UC_X86_REG_ESI)==0xa50000 and m.reg_read(UC_X86_REG_EDI)==0
   assert m.reg_read(UC_X86_REG_EBP)==0x12345 and m.reg_read(UC_X86_REG_EBX)==0
   assert m.reg_read(UC_X86_REG_EAX)==0x636350
   dest=bytes(m.mem_read(0x636350,160)).split(b'\0')[0].decode()
   assert dest=='T:\\$u\\'+path[3:]
   actual=end.get('pc')
   assert actual==({0x16de4a:0x16df71,0x16e06b:0x16e150}[site] if selected else site+5),(path,dest,selected,hex(actual or 0))
 names=set(changed())
 directory=file.parent
 assets=[f.relative_to(directory).as_posix() for f in (directory/'dvd').rglob('*') if f.is_file()]
 assert len(assets)==2240 and names.issubset(assets)
 for key in assets: run('D:\\'+key.replace('/','\\'),key in names)
 for k in names:
  path='D:\\'+k.replace('/','\\')
  run(path.upper(),True)
  run(path.lower(),True)
  run(path+'.bak',False)
  run('D:\\alt\\'+path[7:],False)
 for k in ('T:\\$c\\4D53004A20000048\\quest72_e.dat','T:\\$u\\default.xbe','T:\\$u\\ContentMeta.xbx',
           'D:\\dvd\\quest\\quest01_e.bin','D:\\dvd\\TextJapanese.pr3','D:\\dvd\\TextEnglish.pr2','D:\\dvd\\quest\\quest930_j.dat',
           'D:\\dvd\\quest\\quest72_e.dat','D:\\dvd\\ItemPT.gsl','D:\\dvd\\gsl_city.gslx','D:\\dvd\\gsl_city','D:\\dvd\\gsl_.gsl'):
  run(k,False)
 print('checked both routes with',len(assets),'DVD assets,',len(names),'selected,',len(assets)-len(names),'unaffected, mixed-case and negative controls passed',flush=True)
if __name__=='__main__':test(Path(sys.argv[1])/'pso_kr.xbe')
