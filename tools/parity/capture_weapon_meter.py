"""Capture native gameplay weapon-meter graphics through ordinary shoulder input.

Pass capture_pause_menu.py arguments. X1 uses Snes9x, X2/X3 use BSNES.
The initialized stage is preserved. Inventory flags are controlled before the
menu; weapon graphics/palettes are loaded by the original selection code.
"""
import importlib.util
from pathlib import Path
import sys


def probe(game):
    count = {'X1': 8, 'X2': 10, 'X3': 9}[game]
    return r'''
 for i=1,100 do step("meter-close",i<=2 and {Start=true} or nil)end
 for trial=1,@COUNT@ do
  step("meter-next",{R=true})
  for i=1,16 do step("meter-settle")end
  dump(string.format("meter-%02d",trial))
 end
 assert(savestate.load(ROOT.."/opened.State",true))
'''.replace('@COUNT@',str(count))


def main():
    spec=importlib.util.spec_from_file_location("meter_host",Path(__file__).with_name("capture_pause_menu.py"))
    host=importlib.util.module_from_spec(spec);spec.loader.exec_module(host)
    host.armor_dash_probe=probe
    for option in ("--probe-armor-dash","--full-inventory"):
        if option not in sys.argv:sys.argv.append(option)
    host.main()


if __name__=="__main__":main()
