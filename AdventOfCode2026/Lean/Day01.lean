-- lake build && lake env lean --run Day01.lean
import AoC

open AoC

def solvePart1 (filename:String) : IO Nat := do
  let contents ← AoC.readLines "Day01" filename
  pure contents.size

 
def solvePart2 (filename:String) : IO Unit := do
  let contents ← AoC.readTextFile "Day01" filename
  IO.println contents 


def main : IO Unit := do
  AoC.solve solvePart1 "Day01-Part1" "Part1_Sample.txt" 2
  AoC.solve solvePart1 "Day01-Part1" "Part1.txt" 40

  
  
  
  
